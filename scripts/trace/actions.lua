-- Plays actions.txt, one per line, on the game BizHawk opened, then closes BizHawk. For live.ps1 it then plays what comes in
-- live.txt, each time something comes, with the game standing still in between.
-- See docs/implementation/trace-kit.md for each action. All the lines are read before the first one is played;
-- one that is wrong, or that fails later, ends the run with a line starting with FAILED, which run.ps1 turns into an error.
local dir = os.getenv("AP_TRACE")
local withTool = os.getenv("AP_TRACE_TOOL") == "1"
-- For live.ps1: the minutes with nothing asked after which the game is closed, and the seconds a command can take.
local idleMinutes, seconds = (os.getenv("AP_TRACE_LIVE") or ""):match("^(%d+) (%d+)$")
local live = idleMinutes and { idle = tonumber(idleMinutes) * 60000, seconds = tonumber(seconds), began = os.time(), signed = 0, resting = false }
-- Appends, because the traced tool writes what it says into the same file.
local log = io.open(dir .. "/out/log.txt", "a")

local function write(text)
  log:write(text .. "\n")
  -- At once, or the tool's own lines would come before this one.
  log:flush()
end

-- Ends the run: the text is what the person who wrote the actions reads.
local function fail(text) error({ reason = text }, 0) end

---------------------------------------------------------------- Main RAM

local RAM, RAM_END = 0x02000000, 0x02400000
local function inRam(address, size) return address ~= nil and address >= RAM and address + (size or 1) <= RAM_END end
local function u8(address) return memory.read_u8(address - RAM, "Main RAM") end
local function u16(address) return memory.read_u16_le(address - RAM, "Main RAM") end
local function u32(address) return memory.read_u32_le(address - RAM, "Main RAM") end
local function s32(address) return memory.read_s32_le(address - RAM, "Main RAM") end

local function signed(read, size)
  local top = 1 << (8 * size - 1)
  return function(address)
    local value = read(address)
    return value >= top and value - 2 * top or value
  end
end

local TYPES = {
  u8 = { size = 1, read = u8 }, u16 = { size = 2, read = u16 }, u32 = { size = 4, read = u32 },
  s8 = { size = 1, read = signed(u8, 1), signed = true }, s16 = { size = 2, read = signed(u16, 2), signed = true },
  s32 = { size = 4, read = s32, signed = true },
  x8 = { size = 1, read = u8, hex = true }, x16 = { size = 2, read = u16, hex = true }, x32 = { size = 4, read = u32, hex = true },
}

local function poke(address, size, value)
  for i = 0, size - 1 do memory.write_u8(address + i - RAM, (value >> (8 * i)) & 0xFF, "Main RAM") end
end

-- What a pointer in main RAM points to, or nil when either is outside it.
local function follow(address)
  if not inRam(address, 4) then return nil end
  local target = u32(address)
  return inRam(target) and target or nil
end
local function plus(address, offset) return address and address + offset end

---------------------------------------------------------------- The overworld

-- The running screen's data: in the overworld, its FieldSystem. The other one stays while the Bag or another screen is open.
local SCREEN_DATA = 0x021BF880
local FIELD_SYSTEM_POINTER = 0x021C09DC
local PLAYER = 255

-- The player's map object (local id 255) and the location, as the core reads them (docs/implementation/map-objects.md).
local function playerTile()
  local manager = u32(u32(SCREEN_DATA) + 0x38)
  local array = u32(manager + 0x124)
  for i = 0, u32(manager + 0x04) - 1 do
    local record = array + i * 0x128
    if u32(record) & 1 == 1 and u32(record + 0x08) == PLAYER then return s32(record + 0x64), s32(record + 0x6C) end
  end
end

local function locationTile()
  local location = u32(u32(SCREEN_DATA) + 0x1C)
  return s32(location + 0x08), s32(location + 0x0C)
end

-- The same as above for what is read in any frame, also with another screen open or none: nil instead of an error.
local function field() return follow(FIELD_SYSTEM_POINTER) end

-- The map objects in use, as the addresses of their records.
local MAX_OBJECTS = 256
local function mapObjects()
  local records = {}
  local manager = follow(plus(field(), 0x38))
  local array = follow(plus(manager, 0x124))
  local count = array and u32(manager + 0x04) or 0
  if count > MAX_OBJECTS or not inRam(array, count * 0x128) then return nil end
  for i = 0, count - 1 do
    local record = array + i * 0x128
    if u32(record) & 1 == 1 then records[#records + 1] = record end
  end
  return records
end

local function mapObject(id)
  for _, record in ipairs(mapObjects() or {}) do
    if u32(record + 0x08) == id then return record end
  end
end

-- A page of the saved game, as the core's SavedGame finds it: the table gives each its id and its place.
local function page(number)
  local save = follow(plus(field(), 0x0C))
  local info = plus(save, 0x20024 + 0x10 * number)
  if not inRam(info, 0x10) or u32(info) ~= number then return nil end
  local found = save + 0x14 + u32(info + 0x08)
  return inRam(found) and found or nil
end

-- The application the overworld opened over itself, as the Bag: its ApplicationManager.
local function application() return follow(plus(follow(field()), 0x04)) end

-- Where the player is, to tell one save state from another. In a battle or another screen the same
-- addresses hold something else, which reads as a map number no map has.
local MAPS = 593
local function probe()
  local read, place = pcall(function()
    local location = u32(u32(SCREEN_DATA) + 0x1C)
    local x, z = playerTile()
    return u32(location) < MAPS and x and string.format("map %d tile %d,%d", u32(location), x, z)
  end)
  return read and place or "not on a map"
end

---------------------------------------------------------------- Fields

local function number(text) return text and math.tointeger(tonumber(text)) end

local BASES = {
  ["@field"] = field,
  ["@player"] = function() return mapObject(PLAYER) end,
  ["@avatar"] = function() return follow(plus(field(), 0x3C)) end,
  ["@location"] = function() return follow(plus(field(), 0x1C)) end,
  ["@app"] = application,
}

-- An address, then +offset to add to it or ->offset to follow the pointer there and add to that, then the type.
local function place(spec)
  local base, rest = spec:match("^(0x%x+)(.*)$")
  local start
  if base then
    local address = number(base)
    start = function() return address end
  else
    base, rest = spec:match("^(@%l+%d*)(.*)$")
    local id = base and number(base:match("^@object(%d+)$"))
    local pageNumber = base and number(base:match("^@page(%d+)$"))
    if id then start = function() return mapObject(id) end
    elseif pageNumber then start = function() return page(pageNumber) end
    else start = BASES[base] end
  end
  if not start then fail("no such field or address: " .. spec) end
  local steps = {}
  local path, kind = rest:match("^(.-):(%w+)$")
  if not TYPES[kind] then fail("a field ends with its type, as :u8, :s16 or :x32: " .. spec) end
  while path ~= "" do
    local sign, offset, left = path:match("^(%-?[+>])(%w+)(.*)$")
    offset = number(offset)
    if not offset or (sign ~= "+" and sign ~= "->") then fail("not +offset nor ->offset: " .. path .. " in " .. spec) end
    steps[#steps + 1] = { jump = sign == "->", offset = offset }
    path = left
  end
  local size = TYPES[kind].size
  return function()
    local address = start()
    for _, step in ipairs(steps) do
      if step.jump then address = follow(address) end
      address = plus(address, step.offset)
    end
    return inRam(address, size) and address or nil
  end, TYPES[kind]
end

-- A field of one number. `words` are the names of its values.
local function simple(spec, words)
  local address, kind = place(spec)
  local made = { address = address, kind = kind }
  function made.show(value) return words and words[value] or string.format(kind.hex and "%X" or "%d", value) end
  function made.read()
    local found = address()
    return found and made.show(kind.read(found))
  end
  function made.parse(text)
    for value, word in pairs(words or {}) do
      if word == text then return value end
    end
    local value = number(text)
    local bits = 8 * kind.size
    local low, high = kind.signed and -(1 << (bits - 1)) or 0, kind.signed and (1 << (bits - 1)) - 1 or (1 << bits) - 1
    if not value or value < low or value > high then fail("not a value of " .. spec .. ": " .. tostring(text)) end
    return value
  end
  -- What read() gives when it holds that value.
  function made.wanted(text) return made.show(made.parse(text)) end
  return made
end

-- A field that is worked out: `pattern` is what its values look like.
local function computed(read, ...)
  local patterns = { ... }
  return {
    read = read,
    wanted = function(text)
      for _, pattern in ipairs(patterns) do
        if text:match("^" .. pattern .. "$") then return text end
      end
      fail("not a value this field can have: " .. text)
    end,
  }
end

local function pair(x, z)
  x, z = simple(x), simple(z)
  return computed(function()
    local a, b = x.read(), z.read()
    return a and b and a .. "," .. b
  end, "%-?%d+,%-?%d+")
end

-- The running task by the script it runs, if it is one (docs/implementation/starting-to-surf.md).
local SCRIPT_MANAGER = 0x3643F
local function task()
  local at = field()
  if not inRam(plus(at, 0x10), 4) then return nil end
  if u32(at + 0x10) == 0 then return "none" end
  local data = follow(plus(follow(at + 0x10), 0x0C))
  if inRam(data, 0x0C) and u32(data) == SCRIPT_MANAGER then return "script:" .. u16(data + 0x0A) end
  return "other"
end

local function screen()
  local data = u32(SCREEN_DATA)
  return data == field() and "overworld" or string.format("%08X", data)
end

local heightOf = place("@player+0x74:s32")
local function height()
  local address = heightOf()
  -- 12 bits of fraction.
  return address and string.format("%.1f", s32(address) / 4096)
end

local REPEL = simple("@page25+0x14F:u8")
local fields = {
  tile = pair("@player+0x64:s32", "@player+0x6C:s32"),
  location = pair("@location+0x08:s32", "@location+0x0C:s32"),
  map = simple("@location+0x00:u32"),
  facing = simple("@player+0x28:u32", { [0] = "up", "down", "left", "right" }),
  height = computed(height, "%-?%d+%.%d"),
  task = computed(task, "none", "other", "script:%d+"),
  avatar = simple("@avatar+0x1C:u32", { [0] = "walking", "cycling", "surfing" }),
  speed = simple("@avatar+0x24:u32"),
  screen = computed(screen, "overworld", "%x%x%x%x%x%x%x%x"),
  repel = REPEL,
}

-- The ones every list has, which none can name again.
local OWN_FIELDS = {}
for name in pairs(fields) do OWN_FIELDS[name] = true end

local function findField(text)
  if text == nil then fail("it needs a field") end
  if fields[text] then return fields[text] end
  -- Written in place, without a name.
  if text:match("^[0@]") then return simple(text) end
  fail("no field named " .. text .. "; the action field gives names, and only to the lines after it")
end

---------------------------------------------------------------- What goes on in every frame

-- What the tool said, read from the log it shares with this script.
local heard = { file = withTool and io.open(dir .. "/out/log.txt", "rb"), at = 0, rest = "", texts = {} }
local function listen()
  if not heard.file then return end
  heard.file:seek("set", heard.at)
  local read = heard.file:read("a") or ""
  if read == "" then return end
  heard.at = heard.at + #read
  local whole = heard.rest .. read
  heard.rest = whole:match("[^\n]*$")
  local unknown
  for line in whole:gmatch("([^\r\n]*)\r?\n") do
    local said = line:match("^%[%d+%] SAY[!+] (.*)$")
    if said then heard.texts[#heard.texts + 1] = said end
    unknown = unknown or line:match("^%[%d+%] (unknown key: .*)$")
  end
  if unknown then fail(unknown) end
end

local watched, onlyChanges, lastValues = nil, false, {}
local function look()
  if not watched then return end
  local shown = {}
  for _, one in ipairs(watched) do
    local name, value = one.name, one.field.read() or "-"
    if not onlyChanges or lastValues[name] ~= value then shown[#shown + 1] = name .. "=" .. value end
    lastValues[name] = value
  end
  if #shown > 0 then write("~" .. emu.framecount() .. " " .. table.concat(shown, " ")) end
end

-- The steps of a repel are written back to the most in each frame, so it never ends.
local REPEL_STEPS = 250
local repel = { on = false }
local function holdRepel()
  local address = repel.on and REPEL.address()
  if not address then return end
  if repel.before == nil then
    repel.before = u8(address)
    write(string.format("ALTERED repel: %d steps left, now held at %d", repel.before, REPEL_STEPS))
  end
  poke(address, 1, REPEL_STEPS)
end

-- The types of those who look for the player (GetTrainerType, src/trainer_encounter.c of pret/pokeplatinum).
local SEEING = { [1] = true, [2] = true, [4] = true, [5] = true, [6] = true, [7] = true, [8] = true }
local TRAINER_TYPE = 0x18
-- The Hearthome Gym's two rooms keep a list of their own of who sees how far, made on coming in
-- (HearthomeGym_InitTrainers, src/overlay008/gym_features.c): the types written here change nothing there.
local OWN_LIST = { [89] = true, [90] = true }
local calm = { on = false, before = {} }
local function holdCalm()
  if not calm.on then return end
  local location = BASES["@location"]()
  if location and OWN_LIST[u32(location)] then fail("calm doesn't work in the rooms of the Hearthome Gym (map " .. u32(location) .. ")") end
  for _, record in ipairs(mapObjects() or {}) do
    local id, kind = u32(record + 0x08), u32(record + TRAINER_TYPE)
    if id ~= PLAYER and SEEING[kind] then
      calm.before[record] = { id = id, kind = kind }
      write(string.format("ALTERED calm: object %d at %d,%d doesn't look for the player (trainerType %d, now 0)", id, s32(record + 0x64), s32(record + 0x6C), kind))
      poke(record + TRAINER_TYPE, 4, 0)
    end
  end
end

-- Tells run.ps1 that BizHawk still answers.
local function signIn()
  if os.time() - live.signed < 5 then return end
  local f = io.open(dir .. "/alive.txt", "w")
  -- Another program may have it for a moment: the next frame tries again.
  if not f then return end
  live.signed = os.time()
  f:write(live.signed)
  f:close()
end

-- Stops the game until the next command, past what the tool does after the last frame: it may come after this script's turn.
local function rest()
  if live.resting then return end
  client.pause()
  emu.yield()
  live.resting, live.frame = true, emu.framecount()
end

-- From a rest, a button only reaches the next frame if BizHawk takes the input once more before it runs (2.11.1,
-- MainForm.ProgramRunLoop: the scripts that yielded go on after RunControllerChain, and the frame clears what they pressed).
local function wake()
  emu.yield()
  local before, now = live.frame, emu.framecount()
  live.frame = now
  if now ~= before then fail("the game moved by itself while it waited, from frame " .. before) end
  client.unpause()
  live.resting = false
end

-- A frame: every action passes its own through here.
local function advance()
  holdRepel()
  holdCalm()
  if live then
    signIn()
    if os.time() - live.began > live.seconds then fail("it took more than " .. live.seconds .. " seconds, and was left there") end
    if live.resting then wake() end
  end
  emu.frameadvance()
  listen()
  look()
end

local function frames(n, pad)
  for _ = 1, n do
    if pad then joypad.set(pad) end
    advance()
  end
end

---------------------------------------------------------------- The actions

local function touch(x, y, n)
  for _ = 1, n do
    -- The touch's place only goes in through the mnemonic; the press itself through joypad.set, in the same frame (plan core/st-09, section 1).
    joypad.setfrommnemonicstr(string.format("|%5d,%5d,    0,    0,.............T....|", x, y))
    joypad.set({ Touch = true })
    advance()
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

-- Holds the buttons (or none) for n frames, logging each frame's player tile and location.
local function track(n, pad)
  for _ = 1, n do
    frames(1, pad)
    local px, pz = playerTile()
    local lx, lz = locationTile()
    log:write(string.format("frame %d player %s,%s location %s,%s\n", emu.framecount(), tostring(px), tostring(pz), tostring(lx), tostring(lz)))
  end
  log:flush()
end

-- Moves the player by writing its tile in its map object and in the location, as the ball and rock traces did.
local function put(x, z)
  local manager = u32(u32(SCREEN_DATA) + 0x38)
  local array = u32(manager + 0x124)
  for i = 0, u32(manager + 0x04) - 1 do
    local record = array + i * 0x128
    if u32(record) & 1 == 1 and u32(record + 0x08) == PLAYER then
      poke(record + 0x64, 4, x)
      poke(record + 0x6C, 4, z)
    end
  end
  local location = u32(u32(SCREEN_DATA) + 0x1C)
  poke(location + 0x08, 4, x)
  poke(location + 0x0C, 4, z)
end

-- Rewrites what the team screen opens for, in the frame its arguments appear (docs/implementation/party-screen.md).
local USE_ITEM = 5
local function openTeamAs(mode, item, move)
  for _ = 1, 300 do
    advance()
    local child = u32(u32(u32(FIELD_SYSTEM_POINTER)) + 0x04)
    if child > RAM and u32(child + 0x10) == 1 and u32(child + 0x18) > RAM then
      local arguments = u32(child + 0x18)
      if u8(arguments + 0x20) == USE_ITEM then
        poke(arguments + 0x20, 1, mode)
        poke(arguments + 0x24, 2, item)
        poke(arguments + 0x26, 2, move)
        return
      end
    end
  end
  fail("the team screen never opened to use an item")
end

-- One of the project's keys: the traced tool presses it in the next frame.
local function key(name)
  local f = io.open(dir .. "/key.txt", "w")
  f:write(name)
  f:close()
  frames(2)
end

-- Asks the traced tool to report the next frame. It answers within it, so one more is room enough.
local function why(name)
  local report = dir .. "/out/" .. name .. ".txt"
  -- One of the same name, from earlier in the run, would pass for this one.
  os.remove(report)
  local f = io.open(dir .. "/why.txt", "w")
  f:write(name)
  f:close()
  frames(2)
  f = io.open(report, "r")
  if not f then fail("the tool left no report: build it again with build-tool.ps1, or read WHY failed above") end
  f:close()
end

local function load(name)
  local read, loaded = pcall(savestate.load, dir .. "/" .. name)
  if not read or not loaded then fail("BizHawk didn't load " .. name) end
  -- Another game's memory: what was altered in the last one is gone.
  repel.before, calm.before = nil, {}
  if live then live.frame = emu.framecount() end
  frames(2)
end

local function set(made, text, value)
  local address = made.address()
  if not address then fail(text .. " can't be read now") end
  write(string.format("ALTERED %s: %s, now %s", text, made.show(made.kind.read(address)), made.show(value)))
  poke(address, made.kind.size, value)
end

local function setRepel(on)
  if on then
    if not REPEL.address() then fail("the saved game can't be read now: load a state first") end
  elseif repel.before and REPEL.address() then
    poke(REPEL.address(), 1, repel.before)
    write("repel: back to " .. repel.before .. " steps")
  end
  repel.on, repel.before = on, nil
  holdRepel()
end

local function setCalm(on)
  if on then
    if not mapObjects() then fail("the map's people can't be read now: load a state first") end
  else
    for record, old in pairs(calm.before) do
      if inRam(record, 0x128) and u32(record) & 1 == 1 and u32(record + 0x08) == old.id and u32(record + TRAINER_TYPE) == 0 then
        poke(record + TRAINER_TYPE, 4, old.kind)
      end
    end
    write("calm: the trainers look for the player again")
  end
  calm.on, calm.before = on, {}
  holdCalm()
end

-- Goes on when `met` says so, or fails after that many frames with what `now` tells.
local function waitFor(limit, met, what, now)
  for passed = 0, limit do
    if met() then return end
    if passed < limit then advance() end
  end
  fail(string.format("%d frames passed without %s; %s", limit, what, now()))
end

-- Between two tasks there are a few frames with none: a trainer who sees the player takes 3 after a lift's ride.
local FREE_FRAMES = 4
local function untilFree(limit)
  local free = 0
  waitFor(limit, function()
    free = screen() == "overworld" and task() == "none" and not application() and free + 1 or 0
    return free >= FREE_FRAMES
  end, "the overworld being free", function() return "screen " .. screen() .. ", task " .. (task() or "-") end)
end

-- How many texts there were when the last action that took frames began: a key's answer comes while its own frames pass.
local textsBefore = 0
local function untilSaid(limit, text)
  local from = textsBefore
  waitFor(limit, function()
    for i = from + 1, #heard.texts do
      if heard.texts[i]:find(text, 1, true) then return true end
    end
  end, "hearing \"" .. text .. "\"", function()
    return #heard.texts > from and "the last text was \"" .. heard.texts[#heard.texts] .. "\"" or "nothing was said"
  end)
end

local function untilField(limit, name, made, no, text)
  local wanted = made.wanted(text)
  waitFor(limit, function()
    local value = made.read()
    return value ~= nil and (value == wanted) ~= no
  end, name .. " being " .. (no and "not " or "") .. text, function() return "it is " .. (made.read() or "unreadable") end)
end

---------------------------------------------------------------- Reading the lines

local BUTTONS = {}
for name in ("A B X Y Up Down Left Right L R Start Select"):gmatch("%S+") do BUTTONS[name] = true end

local function buttons(text)
  local pad = {}
  for name in (text or ""):gmatch("[^+]+") do
    if not BUTTONS[name] then fail("not a button: " .. name) end
    pad[name] = true
  end
  if next(pad) == nil then fail("it needs a button") end
  return pad
end

local function count(text, what, high)
  local value = number(text)
  if not value or value < 0 or (high and value > high) then
    fail("it needs " .. what .. (high and " from 0 to " .. high or "") .. ", not " .. (text or "nothing"))
  end
  return value
end

local function word(text, what) return text or fail("it needs " .. what) end

-- A file's name, which can't lead out of the run's own folders, to the player's.
local function fileName(text, what)
  if word(text, what):find("[/\\:]") then fail("it needs a name without a folder, not " .. text) end
  return text
end

local function onOrOff(text)
  if text ~= "on" and text ~= "off" then fail("it needs on or off") end
  return text == "on"
end

local function needsTool() if not withTool then fail("only with -Tool") end end

-- Each takes the words after its name and gives back what to do, or fails; `most` is how many words it takes.
local ACTIONS = {
  load = { most = 1, read = function(name) fileName(name, "a state"); return function() load(name) end end },
  wait = { most = 1, read = function(n) n = count(n, "a number of frames"); return function() frames(n) end end },
  -- A short hold, then two frames with nothing pressed, so the next press is a new one.
  press = { most = 2, read = function(button, n)
    local pad = buttons(button)
    n = n and count(n, "a number of frames") or 4
    return function() frames(n, pad); frames(2) end
  end },
  rep = { most = 3, read = function(times, button, rest)
    times, rest = count(times, "a number of times"), count(rest, "the frames after each press")
    local pad = buttons(button)
    return function() for _ = 1, times do frames(4, pad); frames(rest) end end
  end },
  key = { most = 1, read = function(name) needsTool(); word(name, "a key's name"); return function() key(name) end end },
  why = { most = 1, read = function(name)
    needsTool()
    if not (name or ""):match("^[%w_-]+$") or name:lower() == "log" then fail("it needs a name of letters, digits, _ and -") end
    return function() why(name) end
  end },
  team = { most = 3, read = function(mode, item, move)
    mode, item, move = count(mode, "a mode", 255), count(item, "an item", 65535), count(move, "a move", 65535)
    return function() openTeamAs(mode, item, move) end
  end },
  touch = { most = 3, read = function(x, y, n)
    x, y = count(x, "x", 255), count(y, "y", 191)
    n = n and count(n, "a number of frames") or 4
    return function() touch(x, y, n); frames(2) end
  end },
  put = { most = 2, read = function(x, z)
    x, z = count(x, "x"), count(z, "z")
    return function() put(x, z); frames(2) end
  end },
  track = { most = 2, read = function(n, button)
    n = count(n, "a number of frames")
    local pad = button and buttons(button)
    return function() track(n, pad) end
  end },
  probe = { most = 1, read = function(name) return function() write("PROBE " .. (name or "") .. " " .. probe()) end end },
  shot = { most = 1, read = function(name) fileName(name, "a name"); return function() client.screenshot(dir .. "/out/" .. name .. ".png") end end },
  dump = { most = 1, read = function(name) fileName(name, "a name"); return function() dump(name) end end },
  save = { most = 1, read = function(name) fileName(name, "a name"); return function() savestate.save(dir .. "/" .. name) end end },

  field = { most = 2, read = function(name, spec)
    if not (name or ""):match("^%a[%w_]*$") or name == "stop" or name == "changes" or name == "said" or name == "free" then
      fail("it needs a name of letters, digits and _")
    end
    if OWN_FIELDS[name] then fail("there is already a field named " .. name) end
    fields[name] = simple(word(spec, "an address"))
    return function() end
  end },
  watch = { read = function(...)
    local names = { ... }
    if #names == 1 and names[1] == "stop" then return function() watched = nil end end
    local changes = names[1] == "changes"
    if changes then table.remove(names, 1) end
    if #names == 0 then fail("it needs fields, or stop") end
    local found = {}
    for i, name in ipairs(names) do found[i] = { name = name, field = findField(name) } end
    return function() watched, onlyChanges, lastValues = found, changes, {}; look() end
  end },
  ["until"] = { read = function(limit, what, ...)
    limit = count(limit, "the most frames to wait")
    if what == "free" and select("#", ...) == 0 then return function() untilFree(limit) end end
    if what == "said" then
      needsTool()
      local text = table.concat({ ... }, " ")
      if text == "" then fail("it needs the text") end
      return function() untilSaid(limit, text) end
    end
    local made = findField(what)
    local value, no = ..., false
    if value == "not" then value, no = select(2, ...), true end
    if select("#", ...) ~= (no and 2 or 1) then fail("it needs one value") end
    made.wanted(value)
    return function() untilField(limit, what, made, no, value) end
  end },
  set = { most = 2, read = function(name, value)
    local made = findField(name)
    if not made.address then fail(name .. " can't be written: it is worked out") end
    value = made.parse(word(value, "a value"))
    return function() set(made, name, value) end
  end },
  repel = { most = 1, read = function(on) on = onOrOff(on); return function() setRepel(on) end end },
  calm = { most = 1, read = function(on) on = onOrOff(on); return function() setCalm(on) end end },
}

local function readLine(line)
  local words = {}
  for text in line:gmatch("%S+") do words[#words + 1] = text end
  local action = ACTIONS[table.remove(words, 1)]
  if not action then fail("unknown action") end
  if action.most and #words > action.most then fail("too many words") end
  return action.read(table.unpack(words))
end

-- Runs it, or ends the run saying which line failed and why.
local function attempt(at, line, run, ...)
  local done, result = pcall(run, ...)
  if done then return result end
  local reason = type(result) == "table" and result.reason or tostring(result)
  write(string.format("FAILED line %d, %s: %s @%d", at, line, reason, emu.framecount()))
  return nil, true
end

-- Plays the lines, all read before the first is played, and says whether it got to their end.
-- `played` keeps what was done, to do it again in a run with nobody at it.
local function play(lines, played)
  local known = {}
  for name, made in pairs(fields) do known[name] = made end
  local program, at = {}, 0
  for line in lines do
    at = at + 1
    -- The mark some Windows editors put first in a file.
    if at == 1 then line = line:gsub("^\239\187\191", "") end
    if line:match("%S") and not line:match("^%s*#") then
      local run, failed = attempt(at, line, readLine, line)
      if failed then
        -- Nothing was played, so no name given by these lines stays either.
        fields = known
        return false
      end
      program[#program + 1] = { at = at, line = line, run = run }
    end
  end
  for _, step in ipairs(program) do
    local texts, frame = #heard.texts, emu.framecount()
    local _, failed = attempt(step.at, step.line, step.run)
    if emu.framecount() ~= frame then textsBefore = texts end
    if failed then
      if played then
        -- Waiting is all that these do; of another, its frames alone are not the same.
        local same = step.line:match("^%s*until ") or step.line:match("^%s*wait ")
        played:write("# ", same and "" or "NOT THE SAME FROM HERE ON, ", "failed: ", step.line, "\nwait ", emu.framecount() - frame, "\n")
      end
      return false
    end
    write(step.line .. " @" .. emu.framecount())
    if played then played:write(step.line, "\n") end
  end
  return true
end

-- Where the game is, in one line, without a frame passing.
local function whereabouts()
  if screen() ~= "overworld" then return "not on a map: screen " .. screen() end
  local function of(name) return fields[name].read() or "-" end
  local busy = application() and "another screen open" or task() == "none" and "free" or "task " .. of("task")
  return string.format("map %s tile %s facing %s, %s, %s", of("map"), of("tile"), of("facing"), of("avatar"), busy)
end

local POLL = 30
local function playLive()
  local request, played = dir .. "/live.txt", io.open(dir .. "/out/played.txt", "w")
  local function answer(id)
    rest()
    played:flush()
    local read, place = pcall(whereabouts)
    write("DONE " .. id .. " @" .. emu.framecount() .. " " .. (read and place or "not on a map"))
  end

  play(io.lines(dir .. "/actions.txt"), played)
  answer("start")
  -- Counted in waits and not by the clock, which goes on while the computer sleeps.
  local idle, last = 0, nil
  while idle < live.idle do
    signIn()
    local f, id, limit = io.open(request, "r"), nil, nil
    local lines = {}
    if f then
      id, limit = (f:read("l") or ""):match("^(%S+) (%d+)")
      for line in f:lines() do lines[#lines + 1] = line end
      f:close()
      os.remove(request)
      if id == "stop" then return played:close() end
    end
    -- One that Windows didn't let go yet is still there: it was played already.
    if id and id ~= last then
      last = id
      live.began, live.seconds = os.time(), tonumber(limit)
      local at = 0
      play(function() at = at + 1; return lines[at] end, played)
      answer(id)
      idle = 0
    else
      client.sleep(POLL)
      idle = idle + POLL
    end
  end
  savestate.save(dir .. "/abandoned.State")
  write("ABANDONED: nothing was asked for too long; the game is saved as abandoned.State")
  played:close()
end

if live then
  -- Whatever goes wrong, BizHawk is closed.
  local done, problem = pcall(playLive)
  if done then write("END @" .. emu.framecount())
  else write("FAILED line 0, the live game: " .. tostring(type(problem) == "table" and problem.reason or problem)) end
elseif play(io.lines(dir .. "/actions.txt")) then
  write("END @" .. emu.framecount())
end
log:close()
client.exit()
