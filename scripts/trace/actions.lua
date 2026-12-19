-- Plays actions.txt, one per line, on the game BizHawk opened, then closes BizHawk.
-- See docs/implementation/trace-kit.md for each action.
local dir = os.getenv("AP_TRACE")
local log = io.open(dir .. "/out/log.txt", "w")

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

for line in io.lines(dir .. "/actions.txt") do
  local verb, a, b, c = line:match("^(%S+)%s*(%S*)%s*(%S*)%s*(%S*)")
  if verb == nil or verb:sub(1, 1) == "#" then
    -- a blank line or a comment
  elseif verb == "load" then savestate.load(dir .. "/" .. a); frames(2)
  elseif verb == "wait" then frames(tonumber(a))
  -- A short hold, then two frames with nothing pressed, so the next press is a new one.
  elseif verb == "press" then frames(tonumber(b) or 4, { [a] = true }); frames(2)
  elseif verb == "touch" then touch(tonumber(a), tonumber(b), tonumber(c) or 4); frames(2)
  elseif verb == "put" then put(tonumber(a), tonumber(b)); frames(2)
  elseif verb == "track" then track(tonumber(a), b ~= "" and b or nil)
  elseif verb == "shot" then client.screenshot(dir .. "/out/" .. a .. ".png")
  elseif verb == "dump" then dump(a)
  elseif verb == "save" then savestate.save(dir .. "/" .. a)
  else log:write("unknown action: " .. line .. "\n")
  end
  log:write(line .. " @" .. emu.framecount() .. "\n"); log:flush()
end
log:close()
client.exit()
