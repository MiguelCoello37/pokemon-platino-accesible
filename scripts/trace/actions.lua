-- Plays actions.txt, one per line, on the game BizHawk opened, then closes BizHawk.
-- See docs/implementation/trace-kit.md for each action.
local dir = os.getenv("AP_TRACE")
-- Appends, because the traced tool writes what it says into the same file.
local log = io.open(dir .. "/out/log.txt", "a")

local function frames(n, pad)
  for _ = 1, n do
    if pad then joypad.set(pad) end
    emu.frameadvance()
  end
end

local function touch(x, y, n)
  for _ = 1, n do
    -- The touch's place only goes in through the mnemonic; the press itself through joypad.set, in the same frame (plan core/st-09, section 1).
    joypad.setfrommnemonicstr(string.format("|%5d,%5d,    0,    0,.............T....|", x, y))
    joypad.set({ Touch = true })
    emu.frameadvance()
  end
end

local function dump(name)
  local bytes = memory.read_bytes_as_array(0, 0x400000, "Main RAM")
  local f = io.open(dir .. "/out/" .. name .. ".bin", "wb")
  local chunk = {}
  for i = 1, #bytes, 4096 do
    for j = 0, 4095 do chunk[j + 1] = string.char(bytes[i + j]) end
    f:write(table.concat(chunk))
  end
  f:close()
end

-- The player's map object (local id 255) and the location, as the core reads them (docs/implementation/map-objects.md).
local FIELD_SYSTEM = 0x021BF880
local function u32(address) return memory.read_u32_le(address - 0x02000000, "Main RAM") end
local function s32(address) return memory.read_s32_le(address - 0x02000000, "Main RAM") end

local function playerTile()
  local manager = u32(u32(FIELD_SYSTEM) + 0x38)
  local array = u32(manager + 0x124)
  for i = 0, u32(manager + 0x04) - 1 do
    local record = array + i * 0x128
    if u32(record) & 1 == 1 and u32(record + 0x08) == 255 then return s32(record + 0x64), s32(record + 0x6C) end
  end
end

local function locationTile()
  local location = u32(u32(FIELD_SYSTEM) + 0x1C)
  return s32(location + 0x08), s32(location + 0x0C)
end

-- Where the player is, to tell one save state from another. In a battle or another screen the same
-- addresses hold something else, which reads as a map number no map has.
local MAPS = 593
local function probe()
  local read, place = pcall(function()
    local location = u32(u32(FIELD_SYSTEM) + 0x1C)
    local x, z = playerTile()
    return u32(location) < MAPS and x and string.format("map %d tile %d,%d", u32(location), x, z)
  end)
  return read and place or "not on a map"
end

-- Holds a button (or none) for n frames, logging each frame's player tile and location.
local function track(n, button)
  for _ = 1, n do
    if button then
      local pad = {}
      for name in button:gmatch("[^+]+") do pad[name] = true end
      joypad.set(pad)
    end
    emu.frameadvance()
    local px, pz = playerTile()
    local lx, lz = locationTile()
    log:write(string.format("frame %d player %s,%s location %s,%s\n", emu.framecount(), tostring(px), tostring(pz), tostring(lx), tostring(lz)))
  end
  log:flush()
end

-- Moves the player by writing its tile in its map object and in the location, as the ball and rock traces did.
local function put(x, z)
  local manager = u32(u32(FIELD_SYSTEM) + 0x38)
  local array = u32(manager + 0x124)
  for i = 0, u32(manager + 0x04) - 1 do
    local record = array + i * 0x128
    if u32(record) & 1 == 1 and u32(record + 0x08) == 255 then
      memory.write_s32_le(record + 0x64 - 0x02000000, x, "Main RAM")
      memory.write_s32_le(record + 0x6C - 0x02000000, z, "Main RAM")
    end
  end
  local location = u32(u32(FIELD_SYSTEM) + 0x1C)
  memory.write_s32_le(location + 0x08 - 0x02000000, x, "Main RAM")
  memory.write_s32_le(location + 0x0C - 0x02000000, z, "Main RAM")
end

-- Rewrites what the team screen opens for, in the frame its arguments appear (docs/implementation/party-screen.md).
local FIELD_SYSTEM_POINTER = 0x021C09DC
local USE_ITEM = 5
local function openTeamAs(mode, item, move)
  for _ = 1, 300 do
    emu.frameadvance()
    local child = u32(u32(u32(FIELD_SYSTEM_POINTER)) + 0x04)
    if child > 0x02000000 and u32(child + 0x10) == 1 and u32(child + 0x18) > 0x02000000 then
      local arguments = u32(child + 0x18) - 0x02000000
      if memory.read_u8(arguments + 0x20, "Main RAM") == USE_ITEM then
        memory.write_u8(arguments + 0x20, mode, "Main RAM")
        memory.write_u16_le(arguments + 0x24, item, "Main RAM")
        memory.write_u16_le(arguments + 0x26, move, "Main RAM")
        return
      end
    end
  end
  log:write("the team screen never opened to use an item\n")
end

-- One of the project's keys: the traced tool presses it in the next frame.
local function key(name)
  local f = io.open(dir .. "/key.txt", "w")
  f:write(name)
  f:close()
  frames(2)
end

for line in io.lines(dir .. "/actions.txt") do
  local verb, a, b, c = line:match("^(%S+)%s*(%S*)%s*(%S*)%s*(%S*)")
  if verb == nil or verb:sub(1, 1) == "#" then
    -- a blank line or a comment
  elseif verb == "load" then savestate.load(dir .. "/" .. a); frames(2)
  elseif verb == "wait" then frames(tonumber(a))
  -- A short hold, then two frames with nothing pressed, so the next press is a new one.
  elseif verb == "press" then frames(tonumber(b) or 4, { [a] = true }); frames(2)
  elseif verb == "rep" then for _ = 1, tonumber(a) do frames(4, { [b] = true }); frames(tonumber(c)) end
  elseif verb == "key" then key(a)
  elseif verb == "team" then openTeamAs(tonumber(a), tonumber(b), tonumber(c))
  elseif verb == "touch" then touch(tonumber(a), tonumber(b), tonumber(c) or 4); frames(2)
  elseif verb == "put" then put(tonumber(a), tonumber(b)); frames(2)
  elseif verb == "track" then track(tonumber(a), b ~= "" and b or nil)
  elseif verb == "probe" then log:write("PROBE " .. a .. " " .. probe() .. "\n")
  elseif verb == "shot" then client.screenshot(dir .. "/out/" .. a .. ".png")
  elseif verb == "dump" then dump(a)
  elseif verb == "save" then savestate.save(dir .. "/" .. a)
  else log:write("unknown action: " .. line .. "\n")
  end
  log:write(line .. " @" .. emu.framecount() .. "\n"); log:flush()
end
log:close()
client.exit()
