using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Answers the action "why" of a traced run: which screens the core recognises in a frame, what each of the project's
/// keys would do, and where the search of each of the other screens gave up. It knows no screen by name nor repeats any
/// of their checks, which would then go out of date: it listens to what the core's own code reads from the memory.
/// Only build-tool.ps1 compiles it, into its own copy of the core (docs/implementation/trace-kit.md).
/// </summary>
public static class Why
{
    private const BindingFlags Own = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    // What every search goes through: the line that says something is that of whoever calls them.
    private static readonly Type[] Helpers = { typeof(Why), typeof(WatchedMemory), typeof(MainRam), typeof(LittleEndian) };

    // Who asks the screens, not one of them.
    private static readonly Type[] Askers = { typeof(Why), typeof(WatchedMemory), typeof(GameSession), typeof(GameSpeech), typeof(ScreensInOrder) };

    // Walks a list for whoever looks for something in it: that the list ended is nobody's reason.
    private static readonly Type Walker = typeof(MainTasks);

    private static readonly Dictionary<string, string[]> Sources = new();
    private static List<Reading>? _readings;
    private static List<Asked>? _asked;

    /// <summary>Looks at the game as the session does after each frame; when why.txt asks for it, reports that frame.</summary>
    public static void AfterFrame(GameSession session, string work, Action<string> log)
    {
        var request = work + "/why.txt";
        if (!File.Exists(request))
        {
            session.AfterFrame();
            return;
        }

        var name = File.ReadAllText(request).Trim();
        File.Delete(request);
        try
        {
            Report(session, name, work + "/out/" + name + ".txt", log);
        }
        catch (Exception problem)
        {
            // The action fails with it: a report that is half done would be taken for the whole.
            log("WHY failed: " + problem);
        }
    }

    /// <summary>What a screen answered to a key; build-tool.ps1 puts the call in the copy of <see cref="ScreensInOrder"/>.</summary>
    internal static bool? Answered(IScreenSpeech screen, bool? answer)
    {
        _asked?.Add(new Asked(screen.GetType().Name, answer));
        return answer;
    }

    internal static void Note(uint address, byte[]? bytes) =>
        _readings?.Add(new Reading(address, bytes?.ToArray(), new StackTrace(fNeedFileInfo: true)));

    private static List<Reading> Listen(Action look)
    {
        var readings = _readings = new List<Reading>();
        try
        {
            look();
        }
        finally
        {
            _readings = null;
        }

        return readings;
    }

    private static void Report(GameSession session, string name, string file, Action<string> log)
    {
        var whole = new StringBuilder();
        void Say(string line)
        {
            log("WHY " + line);
            whole.AppendLine(line);
        }

        void Detail(IEnumerable<string> lines)
        {
            foreach (var line in lines)
            {
                whole.AppendLine("      " + line);
            }
        }

        // The session's own look at the frame, not one more: what it remembers of the frame before is part of the reason.
        var readings = Listen(session.AfterFrame);
        if (Value(session, "_speech") is not GameSpeech speech)
        {
            Say(name + ": the game isn't a supported one, so nothing is ever said");
            File.WriteAllText(file, whole.ToString());
            return;
        }

        Say(name + ": the screens, in the order the keys ask them");
        var reported = new HashSet<string>();
        var inOrder = (IHeardAfterFrame[])Value(Value(speech, "_screens")!, "_inOrder")!;
        var screens = inOrder.OfType<IScreenSpeech>().ToList();
        foreach (var each in inOrder)
        {
            var who = each.GetType().Name;
            reported.Add(who);
            var own = readings.Where(reading => reading.Of(Askers) == who).ToList();
            var onScreen = (each as IScreenSpeech)?.OnScreen;
            // One that found something and isn't on screen is between two of its moments: what it found says which.
            var found = Fields(each.GetType()).Any(field => !field.IsInitOnly && field.FieldType.Name.EndsWith("View") && field.GetValue(each) is not null);
            Say((onScreen switch { true => "  ON SCREEN ", false => "  no        ", null => "  no keys   " }) + who
                + (onScreen == true || found ? State(each) : "") + (onScreen == true ? "" : Reason(own, isNoSearch: onScreen is null || found)));
            Detail(new[] { "remembers" + State(each) }.Concat(Steps(own)));
        }

        Say(name + ": what T says after them, and the overworld, which the other keys go to");
        reported.Add(nameof(TextBoxSpeech));
        var boxes = (TextBoxSpeech)Value(speech, "_textBoxes")!;
        var boxReadings = readings.Where(reading => reading.Of(Askers) == nameof(TextBoxSpeech)).ToList();
        var page = ((PageOnScreen)Value(boxes, "_pageOnScreen")!).Text;
        // A printer can be there with no page to say: it waits for A, and its page began before the tool was listening.
        Say(page is null ? "  no        page of a text box" + State(boxes) + Reason(boxReadings, isNoSearch: true) : "  ON SCREEN page of a text box " + Quoted(page));
        Detail(Steps(boxReadings));

        reported.Add(nameof(ListSpeech));
        foreach (var list in (ListSpeech[])Value(speech, "_optionLists")!)
        {
            // Nothing but its search tells one list from another.
            var find = (Func<ListView?>)Value(list, "_find")!;
            ListView? found = null;
            var own = Listen(() => found = find());
            // Some lists are looked for in several places, one after another: each has its own reason.
            var searches = own.GroupBy(reading => reading.Of(Askers)).ToList();
            foreach (var search in searches)
            {
                var isIt = found is not null && search == searches[searches.Count - 1];
                Say((isIt ? "  ON SCREEN " : "  no        ") + "list of " + search.Key + (isIt ? " " + Shown(found) : Reason(search.ToList())));
                Detail(Steps(search.ToList()));
            }
        }

        OverworldView? overworld = null;
        var memory = (IMemory)Value(speech, "_memory")!;
        var addresses = (AddressTable)Value(speech, "_addresses")!;
        var ground = Listen(() => Overworld.TryRead(memory, addresses, out overworld));
        reported.Add(nameof(Overworld));
        Say(overworld is null ? "  no        Overworld" + Reason(ground) : $"  ON SCREEN Overworld, map {overworld.Map}, tile {overworld.Player.X},{overworld.Player.Z}, task {Shown(Value(overworld, "_task"))}");
        Detail(Steps(ground));

        Say(name + ": the keys, each pressed on a copy of the tool");
        var shown = screens.Where(screen => screen.OnScreen).Select(screen => screen.GetType().Name).ToList();
        var results = new List<(Shortcut Key, string Result)>();
        foreach (Shortcut key in Enum.GetValues(typeof(Shortcut)))
        {
            var (result, steps) = Press(session, shown, key);
            results.Add((key, result));
            whole.AppendLine("  " + key + ": " + result);
            Detail(steps);
        }

        // Most keys have the same to say on a screen that takes none of them.
        foreach (var same in results.GroupBy(each => each.Result))
        {
            log("WHY   " + string.Join(", ", same.Select(each => each.Key)) + ": " + same.Key);
        }

        whole.AppendLine("What else was read in the frame");
        foreach (var rest in readings.GroupBy(reading => reading.Of(Askers)).Where(rest => rest.Key is not null && !reported.Contains(rest.Key)))
        {
            whole.AppendLine("  " + rest.Key);
            Detail(Steps(rest.ToList()));
        }

        File.WriteAllText(file, whole.ToString());
        log("WHY done: each check, with its code, in " + name + ".txt");
    }

    // On a copy, because a key moves the data cursor, starts a walk or touches the screen: the run must go on as if nobody had asked.
    private static (string Result, IEnumerable<string> Steps) Press(GameSession session, List<string> onScreen, Shortcut key)
    {
        var heard = new Listener();
        var copy = (GameSession)new SessionCopies(heard).Of(session)!;
        var asked = _asked = new List<Asked>();
        List<Reading> readings;
        try
        {
            readings = Listen(() => copy.Press(key, held: false));
        }
        finally
        {
            _asked = null;
        }

        var answered = asked.LastOrDefault(each => each.Answer is not null);
        var line = new StringBuilder(answered is null ? "no screen answers" : answered.Who + " answers");
        var passed = onScreen.TakeWhile(each => each != answered?.Who)
            .Select(each => each + (asked.Any(one => one.Who == each) ? " has nothing for it now" : " doesn't take it")).ToList();
        if (passed.Count > 0)
        {
            line.Append(" (on screen, " + string.Join(", ", passed) + ")");
        }

        line.Append(heard.Done.Count == 0 ? "; nothing is said" : "; " + string.Join("; ", heard.Done));
        return (line.ToString(), Steps(readings));
    }

    ////////////////////////////////////////////////////////////// Why a search gave up

    // The statement furthest on in the search that read something: a search in a loop ends with its last candidate, which
    // is seldom the one that came closest. A method called more than once is furthest on the first time, so what was read
    // last is said too. And when a list had nobody to look at, its end is the reason.
    private static string Reason(List<Reading> readings, bool isNoSearch = false)
    {
        if (readings.Count == 0)
        {
            return ": it read nothing in this frame";
        }

        var statements = Statements(readings);
        var last = statements.Single(each => each.Place == readings[readings.Count - 1].Place);
        if (isNoSearch)
        {
            return ": last read " + last.Summary();
        }

        var furthest = statements[statements.Count - 1];
        if (last.IsWalk && furthest.IsWalk)
        {
            return ": gave up because the list it walks ended with nothing to look at, in " + last.Summary();
        }

        furthest = statements.Last(each => !each.IsWalk);
        return ": gave up after " + furthest.Summary() + (last.IsWalk || last == furthest ? "" : "; the last check was " + last.Summary());
    }

    private static IEnumerable<string> Steps(List<Reading> readings)
    {
        foreach (var statement in Statements(readings))
        {
            yield return statement.Summary();
            foreach (var line in statement.Code())
            {
                yield return "    | " + line;
            }
        }
    }

    // The statements that read something, in the order they were first reached. A statement with several reads, such as an
    // `if` with &&, goes on to the next one only when the one before was good: how many it made is how far it got.
    private static List<Statement> Statements(List<Reading> readings)
    {
        var found = new List<Statement>();
        foreach (var reading in readings)
        {
            var place = reading.Place;
            var statement = found.FirstOrDefault(each => each.Place == place);
            if (statement is null)
            {
                statement = new Statement(place, reading);
                found.Add(statement);
            }

            statement.Add(reading);
        }

        return found;
    }

    private static string Bytes(byte[]? bytes)
    {
        if (bytes is null)
        {
            return "unreadable";
        }

        if (bytes.Length is 1 or 2 or 4)
        {
            // As a number, which is how the code compares it.
            return "0x" + string.Concat(bytes.Reverse().Select(each => each.ToString("X2")));
        }

        const int Most = 64;
        return BitConverter.ToString(bytes, 0, Math.Min(bytes.Length, Most)).Replace('-', ' ') + (bytes.Length > Most ? $" ... ({bytes.Length} bytes)" : "");
    }

    ////////////////////////////////////////////////////////////// What a screen remembers

    private static string Quoted(string text) => "\"" + text.Replace("\r", "").Replace("\n", " ") + "\"";

    // Its services are readonly; what changes from frame to frame isn't.
    private static string State(object screen)
    {
        var fields = Fields(screen.GetType()).Where(field => !field.IsInitOnly)
            .Select(field => Name(field) + "=" + Shown(field.GetValue(screen)));
        return " {" + string.Join(", ", fields) + "}";
    }

    private static string Shown(object? value, int depth = 0)
    {
        switch (value)
        {
            case null:
                return "null";
            case string text:
                return Quoted(text);
            case ushort[] characters when GameText.Speech(characters, 0, characters.Length) is { Length: > 0 } text:
                return Quoted(text);
            case ICollection many:
                return many.Count + " of them";
            case uint pointer when MainRam.Contains(pointer):
                return "0x" + pointer.ToString("X8");
        }

        var type = value.GetType();
        if (type.IsPrimitive || type.IsEnum || type.Assembly != typeof(Why).Assembly)
        {
            return value.ToString();
        }

        const int Deepest = 2;
        return depth == Deepest ? type.Name : type.Name + " {" + string.Join(", ", Fields(type).Where(field => !typeof(IMemory).IsAssignableFrom(field.FieldType))
            .Select(field => Name(field) + "=" + Shown(field.GetValue(value), depth + 1))) + "}";
    }

    // The field of an automatic property is called <Name>k__BackingField.
    private static string Name(FieldInfo field) => field.Name.StartsWith("<") ? field.Name.Substring(1, field.Name.IndexOf('>') - 1) : field.Name;

    internal static IEnumerable<FieldInfo> Fields(Type type)
    {
        for (var each = type; each is not null && each != typeof(object); each = each.BaseType)
        {
            foreach (var field in each.GetFields(Own))
            {
                yield return field;
            }
        }
    }

    private static object? Value(object holder, string field) =>
        (holder.GetType().GetField(field, Own) ?? throw new MissingFieldException(holder.GetType().Name, field)).GetValue(holder);

    private static Type Outermost(Type type)
    {
        while (type.DeclaringType is { } outer)
        {
            type = outer;
        }

        return type;
    }

    private sealed class Asked
    {
        public Asked(string who, bool? answer)
        {
            Who = who;
            Answer = answer;
        }

        public string Who { get; }

        public bool? Answer { get; }
    }

    /// <summary>One read of the memory, and the core's code that asked for it.</summary>
    private sealed class Reading
    {
        private readonly StackFrame[] _frames;

        public Reading(uint address, byte[]? bytes, StackTrace trace)
        {
            Address = address;
            Value = bytes;
            _frames = trace.GetFrames()!.Where(frame => frame.GetMethod()?.DeclaringType?.Assembly == typeof(Why).Assembly).ToArray();
            var own = _frames.Where(frame => !Helpers.Contains(Outer(frame)) && !Askers.Contains(Outer(frame))).ToArray();
            Inner = own.FirstOrDefault() ?? _frames[0];
            Offset = Inner.GetILOffset();
            IsWalk = own.Length > 0 && Outer(own[0]) == Walker;
            // Who walks a list is who wants something in it.
            Place = string.Join(" < ", own.Take(IsWalk ? 2 : 1).Select(Spot));
        }

        public uint Address { get; }

        public byte[]? Value { get; }

        public StackFrame Inner { get; }

        public int Offset { get; }

        public bool IsWalk { get; }

        public string Place { get; }

        /// <summary>The class that the askers called, whatever it called in turn.</summary>
        public string? Of(Type[] askers) =>
            _frames.Reverse().Select(Outer).FirstOrDefault(type => !askers.Contains(type) && type != typeof(ListSpeech))?.Name;

        private static Type Outer(StackFrame frame) => Outermost(frame.GetMethod()!.DeclaringType!);

        private static string Spot(StackFrame frame)
        {
            var method = frame.GetMethod()!;
            // Lambdas, local functions and iterators are <Method>something, or in a class called so.
            var name = method.Name.Contains("<") ? method.Name : method.DeclaringType!.Name.StartsWith("<") ? method.DeclaringType.Name : method.Name;
            var end = name.IndexOf('>');
            name = name.StartsWith("<") && end > 1 ? name.Substring(1, end - 1) : name;
            return Outer(frame).Name + "." + name + ":" + frame.GetFileLineNumber();
        }
    }

    /// <summary>A statement of the core that reads the memory, with each time it ran.</summary>
    private sealed class Statement
    {
        private readonly List<List<Reading>> _times = new();
        private readonly Reading _first;

        public Statement(string place, Reading first)
        {
            Place = place;
            _first = first;
        }

        public string Place { get; }

        public bool IsWalk => _first.IsWalk;

        // Another time begins when the code goes back: with its own reads only, as a check may call others between two of them.
        public void Add(Reading reading)
        {
            if (_times.Count == 0 || _times[_times.Count - 1].Last().Offset >= reading.Offset)
            {
                _times.Add(new List<Reading>());
            }

            _times[_times.Count - 1].Add(reading);
        }

        public string Summary()
        {
            var most = _times.Max(time => time.Count);
            // The last of those that got as far: in a search, the one it stayed with.
            var furthest = _times.Last(time => time.Count == most);
            var reads = string.Join(", ", furthest.Select(read => read.Address.ToString("X8") + "=" + Bytes(read.Value)));
            if (_times.Count == 1)
            {
                return $"{Place}, {Reads(most)}: {reads}";
            }

            var got = _times.GroupBy(time => time.Count).OrderByDescending(group => group.Key).Select(group => $"{group.Count()} got to {Reads(group.Key)}");
            return $"{Place}, {_times.Count} times ({string.Join(", ", got)}); the furthest: {reads}";
        }

        /// <summary>
        /// The statement and what follows it up to the first way out of the method, because a check that reads nothing comes
        /// after the read; never past the end of the block, or of a method that is one expression.
        /// </summary>
        public IEnumerable<string> Code()
        {
            const int Most = 16;
            var file = _first.Inner.GetFileName();
            var line = _first.Inner.GetFileLineNumber();
            if (file is null || line == 0 || !File.Exists(file))
            {
                yield break;
            }

            if (!Sources.TryGetValue(file, out var source))
            {
                Sources[file] = source = File.ReadAllLines(file);
            }

            var indent = source[line - 1].Length - source[line - 1].TrimStart().Length;
            var leaves = false;
            foreach (var text in source.Skip(line - 1).Take(Most).Where(text => text.Trim().Length > 0))
            {
                var words = text.TrimStart();
                if (text.Length - words.Length < indent)
                {
                    yield break;
                }

                yield return text.Substring(indent);
                leaves |= words.StartsWith("return") || words.StartsWith("yield") || words.StartsWith("continue");
                if (leaves && words.EndsWith(";"))
                {
                    yield break;
                }
            }
        }

        private static string Reads(int count) => count == 1 ? "1 read" : count + " reads";
    }

    /// <summary>Takes the place of the speech, the touch screen and the pad in a copy: nothing that the copy does is done.</summary>
    private sealed class Listener : ISpeech, ITouchScreen, IPad
    {
        public List<string> Done { get; } = new();

        // As in the rest of the trace (TraceSpeech.cs).
        public bool IsSpeaking => false;

        public bool PlayerHoldsDirection => false;

        public bool Speak(string text, bool interrupt)
        {
            var who = new StackTrace().GetFrames()!
                .Where(frame => frame.GetMethod()?.DeclaringType?.Assembly == typeof(Why).Assembly)
                .Select(frame => Outermost(frame.GetMethod()!.DeclaringType!))
                .Last(type => !Askers.Contains(type));
            Done.Add(who.Name + " says " + Quoted(text));
            return true;
        }

        public void Silence() => Done.Add("the speech stops");

        public void Touch(byte x, byte y) => Done.Add($"{x},{y} is touched");

        public void Hold(Heading? direction, bool run = false) => Done.Add("the pad holds " + (direction?.ToString() ?? "no direction"));

        public void HoldA() => Done.Add("the pad holds A");

        public void Release()
        {
        }
    }
}
