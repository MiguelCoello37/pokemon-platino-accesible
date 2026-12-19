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

for line in io.lines(dir .. "/actions.txt") do
  local verb, a, b, c = line:match("^(%S+)%s*(%S*)%s*(%S*)%s*(%S*)")
  if verb == nil or verb:sub(1, 1) == "#" then
    -- a blank line or a comment
  elseif verb == "load" then savestate.load(dir .. "/" .. a); frames(2)
  elseif verb == "wait" then frames(tonumber(a))
  -- A short hold, then two frames with nothing pressed, so the next press is a new one.
  elseif verb == "press" then frames(tonumber(b) or 4, { [a] = true }); frames(2)
  elseif verb == "touch" then touch(tonumber(a), tonumber(b), tonumber(c) or 4); frames(2)
  elseif verb == "shot" then client.screenshot(dir .. "/out/" .. a .. ".png")
  elseif verb == "dump" then dump(a)
  elseif verb == "save" then savestate.save(dir .. "/" .. a)
  else log:write("unknown action: " .. line .. "\n")
  end
  log:write(line .. " @" .. emu.framecount() .. "\n"); log:flush()
end
log:close()
client.exit()
