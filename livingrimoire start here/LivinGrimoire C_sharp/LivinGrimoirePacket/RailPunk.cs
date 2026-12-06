#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

// ╔════════════════════════════════════════════════════════════════════════╗
// ║                         DEPENDENCY CLASSES                             ║
// ╚════════════════════════════════════════════════════════════════════════╝

// small helpers that keep .NET behavior identical to the Python version
internal static class PyCompat
{
    // CultureInvariant: without it .NET case-folds by the machine's locale (Python does not)
    public const RegexOptions IgnoreCase = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

    private const string Special = "()[]{}?*+-|^$\\.&~# \t\n\r\v\f";

    // same output as Python's re.escape, so pattern text (and its specificity score) matches
    public static string Escape(string s)
    {
        var sb = new StringBuilder(s.Length * 2);
        foreach (char c in s)
        {
            if (Special.IndexOf(c) >= 0) sb.Append('\\');
            sb.Append(c);
        }
        return sb.ToString();
    }

    // Python's str.split() with no arguments
    public static string[] SplitWs(string s)
    {
        return s.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
    }
}

public class WeightedResponder
{
    private static readonly Random _rng = new();
    public List<string> Responses = new();
    public int Lim;

    public WeightedResponder(int lim)
    {
        Lim = lim;
    }

    public string GetAResponse()
    {
        int size = Responses.Count;
        if (size == 0) return "";
        int totalWeight = size * (size + 1) / 2; // weights are 1..size, newest is heaviest
        int pick = _rng.Next(totalWeight);       // 0 .. totalWeight - 1
        int cumulative = 0;
        for (int i = 0; i < size; i++)
        {
            cumulative += i + 1;
            if (pick < cumulative) return Responses[i];
        }
        return Responses[size - 1];
    }

    public void AddResponse(string s1)
    {
        if (Responses.Remove(s1))
        {
            Responses.Add(s1);
            return;
        }
        if (Responses.Count > Lim - 1) Responses.RemoveAt(0);
        Responses.Add(s1);
    }

    public string GetSavableStr() => string.Join("_", Responses);

    public string GetLastItem() => Responses.Count > 0 ? Responses[Responses.Count - 1] : "";

    public WeightedResponder CloneObj()
    {
        var cloned = new WeightedResponder(Lim);
        cloned.Responses = new List<string>(Responses);
        return cloned;
    }
}

public class AXKeyValuePair
{
    public string Key;
    public string Value;

    public AXKeyValuePair(string key = "", string value = "")
    {
        Key = key;
        Value = value;
    }

    public string GetKey() => Key;
    public void SetKey(string key) => Key = key;
    public string GetValue() => Value;
    public void SetValue(string value) => Value = value;

    public override string ToString() => Key + ";" + Value;
}

public class EventChatV2
{
    public int Lim;
    public Dictionary<string, WeightedResponder> Dic = new();
    public HashSet<string> ModifiedKeys = new();

    public EventChatV2(int lim)
    {
        Lim = lim;
    }

    public HashSet<string> GetModifiedKeys()
    {
        var replica = new HashSet<string>(ModifiedKeys);
        ModifiedKeys.Clear();
        return replica;
    }

    public bool KeyExists(string key) => ModifiedKeys.Contains(key);

    public void AddFromDb(string key, string value)
    {
        if (string.IsNullOrEmpty(value) || value == "null") return;
        string[] values = value.Split('_');
        if (!Dic.TryGetValue(key, out WeightedResponder wr))
        {
            wr = new WeightedResponder(Lim);
            Dic[key] = wr;
        }
        foreach (string item in values) wr.AddResponse(item);
    }

    public void AddKeyValue(string key, string value)
    {
        ModifiedKeys.Add(key);
        if (!Dic.TryGetValue(key, out WeightedResponder wr))
        {
            wr = new WeightedResponder(Lim);
            Dic[key] = wr;
        }
        wr.AddResponse(value);
    }

    public void AddKeyValues(List<AXKeyValuePair> pairs)
    {
        foreach (AXKeyValuePair pair in pairs) AddKeyValue(pair.GetKey(), pair.GetValue());
    }

    public string Response(string in1)
    {
        return Dic.TryGetValue(in1, out WeightedResponder wr) ? wr.GetAResponse() : "";
    }

    public string ResponseLatest(string in1)
    {
        return Dic.TryGetValue(in1, out WeightedResponder wr) ? wr.GetLastItem() : "";
    }

    public string GetSaveStr(string key)
    {
        return Dic.TryGetValue(key, out WeightedResponder wr) ? wr.GetSavableStr() : "";
    }

    public void Clear()
    {
        Dic.Clear();
        ModifiedKeys.Clear();
    }
}

public class ElizaDBWrapper
{
    public HashSet<string> ModifiedKeys = new();

    public string Respond(string in1, EventChatV2 ec, AbsDictionaryDB db)
    {
        if (ModifiedKeys.Contains(in1)) return ec.Response(in1);
        ModifiedKeys.Add(in1);
        ec.AddFromDb(in1, db.Load(in1));
        return ec.Response(in1);
    }

    public string RespondLatest(string in1, EventChatV2 ec, AbsDictionaryDB db)
    {
        if (ModifiedKeys.Contains(in1)) return ec.ResponseLatest(in1);
        ModifiedKeys.Add(in1);
        ec.AddFromDb(in1, db.Load(in1));
        return ec.ResponseLatest(in1);
    }

    public static void SleepNSave(EventChatV2 ec, AbsDictionaryDB db)
    {
        foreach (string element in ec.GetModifiedKeys())
            db.Save(element, ec.GetSaveStr(element));
    }

    public void Clear() => ModifiedKeys.Clear();
}

// ╔════════════════════════════════════════════════════════════════════════╗
// ║                           RailPunk Upgrades                            ║
// ╚════════════════════════════════════════════════════════════════════════╝

public static class Tokenizer
{
    public static readonly HashSet<string> Exclusions = new()
    {
        "i", "me", "my", "mine", "you", "your", "yours",
        "am", "are", "was", "were", "have", "has", "do",
        "did", "is", "this", "that", "those"
    };

    public static string CleanText(string text, HashSet<string> removables = null)
    {
        if (string.IsNullOrEmpty(text) || removables == null) return text;
        string pattern = @"\b(" + string.Join("|", removables.Select(r => Regex.Escape(r))) + @")\b";
        string cleaned = Regex.Replace(text, pattern, "", PyCompat.IgnoreCase);
        return string.Join(" ", PyCompat.SplitWs(cleaned));
    }

    public static string CanonicalKey(string text, HashSet<string> removables = null)
    {
        string[] words = PyCompat.SplitWs(text.ToLowerInvariant());
        // unique + sorted; Ordinal keeps the keys identical on every machine and to Python
        var ordered = new SortedSet<string>(words, StringComparer.Ordinal);
        string result = string.Join(" ", ordered);
        return CleanText(result, removables);
    }
}

public class PopulatorFunc
{
    // a sample line that makes this populator return true ("" = no example)
    public virtual string Example => "";

    // true = handled the line, stops the populator loop. false = not mine
    public virtual bool Populate(RailPunk railbot, string str1) => false;

    // forget per-conversation state (e.g. a remembered previous line); called by RailPunk.Flush()
    public virtual void Reset() { }
}

// ╔════════════════════════════════════════════════════════════════════════╗
// ║                              RAILPUNK                                  ║
// ╚════════════════════════════════════════════════════════════════════════╝

public class RailPunk
{
    public EventChatV2 Ec;              // the memory: key -> weighted replies (limit = replies kept per key)
    public string Context = "stand by"; // the last line the bot is "on"; monolog continues from here
    public AbsDictionaryDB Db;          // optional storage; null = memory only
    public ElizaDBWrapper ElizaWrapper; // exists only if a DB was given, this is what auto-picks DB or no DB
    public bool Skip = false;           // true after a Reply(), makes the next monolog take an extra step
    public HashSet<string> Removables = Tokenizer.Exclusions; // filler words dropped when building canonical keys
    // ordered: specific first, broad last. starts empty: every populator is an add-on (KeysFunnel included)
    public List<PopulatorFunc> Populators = new();

    public RailPunk(int limit = 5, AbsDictionaryDB db = null)
    {
        Ec = new EventChatV2(limit);
        Db = db;
        ElizaWrapper = db != null ? new ElizaDBWrapper() : null;
    }

    // ---------- populators ----------

    public void AddPopulator(PopulatorFunc func)
    {
        // insert func at the last position where its example doesn't trigger a populator before it
        int pos = Populators.Count;
        if (!string.IsNullOrEmpty(func.Example))
        {
            for (int i = 0; i < Populators.Count; i++)
            {
                if (Populators[i].Populate(this, func.Example))
                {
                    pos = i; // this one would eat my example, so I go before it
                    break;
                }
            }
            Flush(); // wipe whatever the test calls learned (pairs + populator state)
        }
        Populators.Insert(pos, func);
    }

    protected void Populate(string str1)
    {
        // run populators in order, stop at the first one that handled the line
        foreach (PopulatorFunc p in Populators)
        {
            if (p.Populate(this, str1)) break;
        }
    }

    public void SetContext(string context)
    {
        // manually set the current context (empty values are ignored)
        if (string.IsNullOrEmpty(context)) return;
        Context = context;
    }

    // ---------- replying ----------

    protected string Fetch(string key, bool latest)
    {
        // the ONLY place that cares about DB or no DB
        if (ElizaWrapper == null)
        {
            // no DB: read from memory only
            return latest ? Ec.ResponseLatest(key) : Ec.Response(key);
        }
        // with DB: wrapper loads the key from the DB first (once), then reads memory
        if (latest) return ElizaWrapper.RespondLatest(key, Ec, Db);
        return ElizaWrapper.Respond(key, Ec, Db);
    }

    public string Reply(string ear, bool latest = false)
    {
        // answer an input; latest=true gives the newest stored reply instead of a weighted random one
        if (string.IsNullOrEmpty(ear)) return ""; // nothing to look up, and never hit the DB with an empty key
        Skip = true;
        string result = Fetch(ear, latest); // try the exact input first
        if (!string.IsNullOrEmpty(result)) return result;
        // fallback: try the canonical key (lowercase, sorted, filler words removed)
        return Fetch(Tokenizer.CanonicalKey(ear, Removables), latest);
    }

    public string ReplyMonolog(bool latest = false)
    {
        // the bot talks to itself, following the chain from Context
        int passes = Skip ? 2 : 1; // after a Reply() take one extra step first
        Skip = false;
        string result = "";
        for (int i = 0; i < passes; i++)
        {
            if (string.IsNullOrEmpty(Context)) return "";
            result = Fetch(Context, latest);
            if (!string.IsNullOrEmpty(result)) Context = result; // move forward along the chain
        }
        return result;
    }

    // ---------- learning ----------

    public void Learn(string ear)
    {
        // full learning: deduce + link the previous line to this one
        if (string.IsNullOrEmpty(ear) || ear == Context) return; // ignore empty or repeated line
        Populate(ear);                // populators deduce extra knowledge
        Ec.AddKeyValue(Context, ear); // previous line -> this line
        Context = ear;                // this line becomes the new context
    }

    public void LearnOnlyDeduce(string ear)
    {
        // populators only: deduce knowledge but do NOT link previous line -> this line
        if (string.IsNullOrEmpty(ear)) return;
        Populate(ear);
        Context = ear; // still move context so monolog and the next Learn() continue from here
    }

    public void LearnKeyValue(string context, string value)
    {
        // teach one key -> reply pair directly
        Ec.AddKeyValue(context, value);
    }

    public void FeedKeyValuePairs(List<AXKeyValuePair> kvList)
    {
        // teach many key -> reply pairs at once
        if (kvList == null || kvList.Count == 0) return;
        foreach (AXKeyValuePair kv in kvList) LearnKeyValue(kv.GetKey(), kv.GetValue());
    }

    // ---------- saving / clearing ----------

    public void SaveLearnedData()
    {
        // write everything learned since the last save to the DB (does nothing without a DB)
        if (ElizaWrapper == null) return;
        ElizaDBWrapper.SleepNSave(Ec, Db);
    }

    public void Flush()
    {
        // wipe in-memory state, DB untouched
        Ec.Clear();           // forget all learned pairs
        Context = "stand by"; // reset context
        Skip = false;
        if (ElizaWrapper != null) ElizaWrapper.Clear(); // forget which keys were already loaded from the DB
        foreach (PopulatorFunc p in Populators)
            p.Reset(); // populators forget their per-conversation state too
    }

    public void Clear()
    {
        // wipe in-memory state, and DB-backed state if this instance has a DB
        Flush();
        if (Db != null) Db.Clear(); // wipe the DB too
    }
}

// ╔════════════════════════════════════════════════════════════════════════╗
// ║                         POPULATOR FUNCTIONS                            ║
// ╚════════════════════════════════════════════════════════════════════════╝

// INDEXING

public class KeysFunnel : PopulatorFunc
{
    // add this populator FIRST: a populator placed after one that handles a line never sees that line
    public string Context = "standby";

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        railbot.LearnKeyValue(Tokenizer.CanonicalKey(Context, Tokenizer.Exclusions), str1);
        Context = str1;
        return false; // indexer: never stops the loop
    }

    public override void Reset()
    {
        Context = "standby";
    }
}

public class CyberFunnel : PopulatorFunc
{
    // like KeysFunnel, but every stored reply is converted to cyberpunk speech,
    // and each reply is stored under two keys: the regular previous line and its cyberpunk version.
    // add this populator FIRST: a populator placed after one that handles a line never sees that line
    public static readonly Dictionary<string, string> Lingo = new()
    {
        { "friend", "choom" }, { "friends", "chooms" }, { "dude", "choom" }, { "dudes", "chooms" },
        { "buddy", "choom" }, { "pal", "choom" }, { "bro", "choom" }, { "mate", "choom" },
        { "details", "deets" }, { "info", "deets" }, { "information", "deets" },
        { "leave", "delta" }, { "let's go", "let's delta" }, { "lets go", "lets delta" },
        { "money", "eddies" }, { "cash", "eddies" }, { "dollars", "eddies" },
        { "great", "preem" }, { "awesome", "preem" }, { "excellent", "preem" }, { "amazing", "preem" },
        { "cool", "nova" },
        { "idiot", "gonk" }, { "idiots", "gonks" }, { "fool", "gonk" }, { "moron", "gonk" },
        { "kill", "flatline" }, { "killed", "flatlined" }, { "die", "flatline" }, { "died", "flatlined" }, { "dead", "flatlined" },
        { "steal", "klep" }, { "stole", "klepped" }, { "stolen", "klepped" },
        { "police", "badges" }, { "cop", "badge" }, { "cops", "badges" },
        { "doctor", "ripperdoc" }, { "surgeon", "ripperdoc" },
        { "hacker", "netrunner" }, { "hackers", "netrunners" },
        { "mercenary", "merc" }, { "mercenaries", "mercs" },
        { "job", "gig" }, { "jobs", "gigs" }, { "mission", "gig" },
        { "gun", "iron" }, { "guns", "iron" },
        { "implants", "chrome" }, { "cyberware", "chrome" },
        { "corporate", "corpo" }, { "corporation", "corp" },
        { "computer", "deck" }, { "internet", "net" },
        { "girlfriend", "input" }, { "boyfriend", "output" },
        { "newspaper", "screamsheet" }, { "cyborg", "borg" },
        { "real world", "meatspace" }, { "name", "handle" },
    };

    public string Context = "standby";
    protected Regex _pattern;

    public CyberFunnel()
    {
        var keys = Lingo.Keys.OrderByDescending(k => k.Length); // longest first, so phrases win over single words
        _pattern = new Regex(@"\b(" + string.Join("|", keys.Select(k => Regex.Escape(k))) + @")\b", PyCompat.IgnoreCase);
    }

    public string ToCyber(string text)
    {
        // swap every known word/phrase for its cyberpunk version
        return _pattern.Replace(text, m =>
            Lingo.TryGetValue(m.Groups[1].Value.ToLowerInvariant(), out string cyber) ? cyber : m.Value);
    }

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        string reply = ToCyber(str1);
        string key = Tokenizer.CanonicalKey(Context, Tokenizer.Exclusions);
        string cyberKey = Tokenizer.CanonicalKey(ToCyber(Context), Tokenizer.Exclusions);
        railbot.LearnKeyValue(key, reply); // regular input -> cyberpunk reply
        if (cyberKey != key)
            railbot.LearnKeyValue(cyberKey, reply); // cyberpunk input -> cyberpunk reply
        Context = str1;
        return false; // indexer: never stops the loop
    }

    public override void Reset()
    {
        Context = "standby";
    }
}

// CALC

public class PricePerUnit : PopulatorFunc
{
    public override string Example => "pen costs 10 for 5 units";

    // [0-9] instead of \d: .NET's \d also matches non-ASCII digits, which double.Parse rejects
    public Regex Pattern = new Regex(
        @"^(?<product>\w+)\s+costs\s+" +
        @"(?<cost>[0-9]+(?:\.[0-9]+)?)\s+for\s+" +
        @"(?<units>[0-9]+)\s+units$",
        PyCompat.IgnoreCase);

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        Match match = Pattern.Match(str1.Trim());
        if (!match.Success) return false;
        // double (not int) so a huge number cannot overflow; InvariantCulture so "." is always the decimal point
        double units = double.Parse(match.Groups["units"].Value, CultureInfo.InvariantCulture);
        if (units == 0) return false;
        double cost = double.Parse(match.Groups["cost"].Value, CultureInfo.InvariantCulture);
        string perUnit = (cost / units).ToString("F2", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.');
        if (perUnit.Length == 0) perUnit = "0";
        railbot.LearnKeyValue(match.Groups["product"].Value + " price per unit", perUnit);
        return true;
    }
}

// CATEGORIZATION

public class Nickname : PopulatorFunc
{
    public override string Example => "call me bob";
    public string RegexCode = @"call me (.+)";

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        Match match = Regex.Match(str1, RegexCode);
        if (!match.Success) return false;
        railbot.LearnKeyValue("hi", "hi " + match.Groups[1].Value);
        return true;
    }
}

// DEDUCEMENT

public class NoNos : PopulatorFunc
{
    public override string Example => "running is wrong";

    public static string RemoveIngFromString(string s)
    {
        return string.Join(" ", PyCompat.SplitWs(s).Select(
            w => w.EndsWith("ing", StringComparison.Ordinal) ? w.Substring(0, w.Length - 3) : w));
    }

    public override bool Populate(RailPunk railbot, string str1)
    {
        Match m = Regex.Match(str1, @"\A(.*)\s+is wrong\z"); // \A..\z = Python's fullmatch
        string x = m.Success ? m.Groups[1].Value : "";
        x = RemoveIngFromString(x);
        if (x.Length == 0) return false;
        railbot.LearnKeyValue("may i " + x, "no you are not allowed to " + x);
        return true;
    }
}

// LOGGING

public class EmailPopulator : PopulatorFunc
{
    public override string Example => "the email for bob smith is bob@mail.com";

    private static readonly Regex _pattern = new Regex(
        @"^the email for\s+(?<name>\w+(?:\s+\w+)?)\s+is\s+" +
        @"(?<email>[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,})$",
        PyCompat.IgnoreCase);

    public override bool Populate(RailPunk railbot, string str1)
    {
        Match match = _pattern.Match(str1.Trim());
        if (!match.Success) return false;
        railbot.LearnKeyValue("what is the mail for " + match.Groups["name"].Value.Trim(), match.Groups["email"].Value);
        return true;
    }
}

// PATTERN

public class KeyVal : PopulatorFunc
{
    public override string Example => "a;b";

    public static (string, string) SplitKeyValue(string s)
    {
        if (s.Count(c => c == ';') == 1
            && !s.StartsWith(";", StringComparison.Ordinal)
            && !s.EndsWith(";", StringComparison.Ordinal))
        {
            string[] parts = s.Split(';');
            return (parts[0], parts[1]);
        }
        return (null, null);
    }

    public static bool MatchesPattern(string s)
    {
        if (string.IsNullOrEmpty(s) || s[0] == ';' || s[s.Length - 1] == ';') return false;
        bool found = false;
        foreach (char ch in s)
        {
            if (ch == ';')
            {
                if (found) return false;
                found = true;
            }
        }
        return found;
    }

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (!MatchesPattern(str1)) return false;
        var (k, v) = SplitKeyValue(str1);
        railbot.LearnKeyValue(k, v);
        return true;
    }
}

public class GoodFor : PopulatorFunc
{
    public override string Example => "pizza is a good food";

    private static readonly Regex _pattern = new Regex(@"^(.+?)\s+is a good\s+(.+)$", PyCompat.IgnoreCase);

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        Match match = _pattern.Match(str1);
        if (!match.Success) return false;
        railbot.LearnKeyValue("recommend a " + match.Groups[2].Value.Trim(), match.Groups[1].Value.Trim());
        return true;
    }
}

// one taught pattern (the dict entries of the Python version)
public class LearnedPattern
{
    public Regex TriggerRe;
    public string KeyTmpl;
    public string ValTmpl;

    public LearnedPattern(Regex triggerRe, string keyTmpl, string valTmpl)
    {
        TriggerRe = triggerRe;
        KeyTmpl = keyTmpl;
        ValTmpl = valTmpl;
    }
}

public class XYPatternLearner : PopulatorFunc
{
    // no example: it only fires after being taught, so it lands last
    // teach examples (trigger;key;value):
    // x is a y;recommend a y;x
    // x lives in y;where does x live;x lives in y
    // then feed:
    // pizza is a food          -> "recommend a food" -> "pizza"
    // bob lives in paris       -> "where does bob live" -> "bob lives in paris"
    protected List<LearnedPattern> _patterns = new();
    protected int _maxPatterns;

    public XYPatternLearner(int maxPatterns = 3)
    {
        _maxPatterns = maxPatterns;
    }

    protected static int RegexSpecificityScore(Regex pattern)
    {
        // score the Python spelling of the named groups, so the ranking matches the Python version exactly
        string pat = pattern.ToString().Replace("(?<", "(?P<");
        int s = pat.Length * 2;
        s -= pat.Count(c => c == '.') * 10;
        s -= pat.Count(c => c == '*') * 8;
        s -= pat.Count(c => c == '+') * 8;
        s -= pat.Count(c => c == '?') * 3;
        s += Regex.Matches(pat, "[a-zA-Z0-9]").Count * 3;
        if (pat.StartsWith("^", StringComparison.Ordinal)) s += 20;
        if (pat.EndsWith("$", StringComparison.Ordinal)) s += 20;
        return s;
    }

    protected void SortPatterns()
    {
        // OrderByDescending is a stable sort like Python's; List.Sort is not
        _patterns = _patterns.OrderByDescending(p => RegexSpecificityScore(p.TriggerRe)).ToList();
    }

    protected static Regex TmplToRegex(string tmpl)
    {
        if (Regex.Matches(tmpl, @"\bx\b").Count > 1 || Regex.Matches(tmpl, @"\by\b").Count > 1) return null;
        if (!Regex.IsMatch(tmpl, @"\b[xy]\b")) return null;
        string[] parts = Regex.Split(tmpl, @"\b([xy])\b");
        var sb = new StringBuilder("^");
        foreach (string part in parts)
        {
            if (part == "x") sb.Append("(?<x>.+?)");
            else if (part == "y") sb.Append("(?<y>.+?)");
            else sb.Append(PyCompat.Escape(part));
        }
        sb.Append("$");
        return new Regex(sb.ToString(), PyCompat.IgnoreCase);
    }

    protected static string FillTmpl(string tmpl, string x, string y)
    {
        return Regex.Replace(tmpl, @"\b([xy])\b", m => m.Groups[1].Value == "x" ? x : y);
    }

    protected bool TeachPattern(string raw)
    {
        string[] parts = raw.Split(';');
        if (parts.Length != 3) return false;
        string triggerRaw = parts[0].Trim();
        string keyTmpl = parts[1].Trim();
        string valTmpl = parts[2].Trim();
        Regex regex = TmplToRegex(triggerRaw);
        if (regex == null) return false;
        _patterns.Add(new LearnedPattern(regex, keyTmpl, valTmpl));
        SortPatterns();
        if (_patterns.Count > _maxPatterns) _patterns.RemoveAt(_patterns.Count - 1);
        return true;
    }

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        if (str1.Count(c => c == ';') == 2) return TeachPattern(str1);
        string line = str1.Trim();
        foreach (LearnedPattern p in _patterns)
        {
            Match m = p.TriggerRe.Match(line);
            if (m.Success)
            {
                // a placeholder the trigger doesn't have yields "" here (the Python raises IndexError)
                string x = m.Groups["x"].Value.Trim();
                string y = m.Groups["y"].Value.Trim();
                railbot.LearnKeyValue(FillTmpl(p.KeyTmpl, x, y), FillTmpl(p.ValTmpl, x, y));
                return true;
            }
        }
        return false;
    }
}

public class XOnlyPatternLearner : PopulatorFunc
{
    // no example: it only fires after being taught, so it lands last
    // teach examples (trigger;key;value):
    // my name is x;who am i;you are x
    // i like x;what do i like;you like x
    // then feed:
    // my name is Owly          -> "who am i" -> "you are Owly"
    // i like pizza             -> "what do i like" -> "you like pizza"
    protected List<LearnedPattern> _patterns = new();
    protected int _maxPatterns;

    public XOnlyPatternLearner(int maxPatterns = 3)
    {
        _maxPatterns = maxPatterns;
    }

    protected static int RegexSpecificityScore(Regex pattern)
    {
        // score the Python spelling of the named groups, so the ranking matches the Python version exactly
        string pat = pattern.ToString().Replace("(?<", "(?P<");
        int s = pat.Length * 2;
        s -= pat.Count(c => c == '.') * 10;
        s -= pat.Count(c => c == '*') * 8;
        s -= pat.Count(c => c == '+') * 8;
        s -= pat.Count(c => c == '?') * 3;
        s += Regex.Matches(pat, "[a-zA-Z0-9]").Count * 3;
        if (pat.StartsWith("^", StringComparison.Ordinal)) s += 20;
        if (pat.EndsWith("$", StringComparison.Ordinal)) s += 20;
        return s;
    }

    protected void SortPatterns()
    {
        // OrderByDescending is a stable sort like Python's; List.Sort is not
        _patterns = _patterns.OrderByDescending(p => RegexSpecificityScore(p.TriggerRe)).ToList();
    }

    protected static Regex TmplToRegex(string tmpl)
    {
        if (Regex.Matches(tmpl, @"\bx\b").Count > 1 || Regex.Matches(tmpl, @"\by\b").Count > 1) return null;
        if (!Regex.IsMatch(tmpl, @"\b[xy]\b")) return null;
        string[] parts = Regex.Split(tmpl, @"\b([xy])\b");
        var sb = new StringBuilder("^");
        foreach (string part in parts)
        {
            if (part == "x") sb.Append("(?<x>.+?)");
            else if (part == "y") sb.Append("(?<y>.+?)");
            else sb.Append(PyCompat.Escape(part));
        }
        sb.Append("$");
        return new Regex(sb.ToString(), PyCompat.IgnoreCase);
    }

    protected static string FillTmpl(string tmpl, string x, string y)
    {
        string xVal = x ?? "";
        string yVal = y ?? "";
        return Regex.Replace(tmpl, @"\b([xy])\b", m => m.Groups[1].Value == "x" ? xVal : yVal);
    }

    protected bool TeachPattern(string raw)
    {
        string[] parts = raw.Split(';');
        if (parts.Length != 3) return false;
        string triggerRaw = parts[0].Trim();
        string keyTmpl = parts[1].Trim();
        string valTmpl = parts[2].Trim();
        Regex regex = TmplToRegex(triggerRaw);
        if (regex == null) return false;
        _patterns.Add(new LearnedPattern(regex, keyTmpl, valTmpl));
        SortPatterns();
        if (_patterns.Count > _maxPatterns) _patterns.RemoveAt(_patterns.Count - 1);
        return true;
    }

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        if (str1.Count(c => c == ';') == 2) return TeachPattern(str1);
        string line = str1.Trim();
        foreach (LearnedPattern p in _patterns)
        {
            Match m = p.TriggerRe.Match(line);
            if (m.Success)
            {
                string x = m.Groups["x"].Success ? m.Groups["x"].Value : null;
                string y = m.Groups["y"].Success ? m.Groups["y"].Value : null;
                railbot.LearnKeyValue(FillTmpl(p.KeyTmpl, x, y), FillTmpl(p.ValTmpl, x, y));
                return true;
            }
        }
        return false;
    }
}

// RECIPES

public class Snippet : PopulatorFunc
{
    public override string Example => "hello snippet world";
    public string RegexCode1 = @"^(.*?)\s+snippet";
    public string RegexCode2 = @"snippet\s+(.*?)$";

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        Match match = Regex.Match(str1, RegexCode1);
        if (!match.Success) return false;
        string param1 = match.Groups[1].Value;
        match = Regex.Match(str1, RegexCode2);
        if (!match.Success) return false;
        railbot.LearnKeyValue(param1 + " snippet", match.Groups[1].Value);
        return true;
    }
}

public class Composition : PopulatorFunc
{
    public override string Example => "pizza ingredients are dough and cheese";
    public string RegexCode1 = @"^(.*?)\s+ingredients are";
    public string RegexCode2 = @"ingredients are\s+(.*?)$";

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        Match match = Regex.Match(str1, RegexCode1);
        if (!match.Success) return false;
        string param1 = match.Groups[1].Value;
        match = Regex.Match(str1, RegexCode2);
        if (!match.Success) return false;
        railbot.LearnKeyValue(param1 + " ingredients", match.Groups[1].Value);
        return true;
    }
}

public class Walkthrough : PopulatorFunc
{
    public override string Example => "pizza walkthrough is knead then bake";
    public string RegexCode1 = @"^(.*?)\s+walkthrough is";
    public string RegexCode2 = @"walkthrough is\s+(.*?)$";

    public override bool Populate(RailPunk railbot, string str1)
    {
        if (string.IsNullOrEmpty(str1)) return false;
        Match match = Regex.Match(str1, RegexCode1);
        if (!match.Success) return false;
        string param1 = match.Groups[1].Value;
        match = Regex.Match(str1, RegexCode2);
        if (!match.Success) return false;
        railbot.LearnKeyValue(param1 + " walkthrough", match.Groups[1].Value);
        return true;
    }
}

// speech output mods:

public static class CyberSpeak
{
    // regular word/phrase -> cyberpunk word/phrase (edit freely, keep the keys lowercase)
    public static readonly Dictionary<string, string> Lingo = new()
    {
        { "friend", "choom" }, { "friends", "chooms" }, { "dude", "choom" }, { "dudes", "chooms" },
        { "buddy", "choom" }, { "pal", "choom" }, { "bro", "choom" }, { "mate", "choom" },
        { "details", "deets" }, { "info", "deets" }, { "information", "deets" },
        { "leave", "delta" }, { "let's go", "let's delta" }, { "lets go", "lets delta" },
        { "money", "eddies" }, { "cash", "eddies" }, { "dollars", "eddies" },
        { "great", "preem" }, { "awesome", "preem" }, { "excellent", "preem" }, { "amazing", "preem" },
        { "cool", "nova" },
        { "idiot", "gonk" }, { "idiots", "gonks" }, { "fool", "gonk" }, { "moron", "gonk" },
        { "kill", "flatline" }, { "killed", "flatlined" }, { "die", "flatline" }, { "died", "flatlined" }, { "dead", "flatlined" },
        { "steal", "klep" }, { "stole", "klepped" }, { "stolen", "klepped" },
        { "police", "badges" }, { "cop", "badge" }, { "cops", "badges" },
        { "doctor", "ripperdoc" }, { "surgeon", "ripperdoc" },
        { "hacker", "netrunner" }, { "hackers", "netrunners" },
        { "mercenary", "merc" }, { "mercenaries", "mercs" },
        { "job", "gig" }, { "jobs", "gigs" }, { "mission", "gig" },
        { "gun", "iron" }, { "guns", "iron" },
        { "implants", "chrome" }, { "cyberware", "chrome" },
        { "corporate", "corpo" }, { "corporation", "corp" },
        { "computer", "deck" }, { "internet", "net" },
        { "newspaper", "screamsheet" }, { "cyborg", "borg" },
        { "real world", "meatspace" }, { "name", "handle" },
    };

    public static string Convert(string text)
    {
        // swap every known word/phrase for its cyberpunk version
        if (string.IsNullOrEmpty(text)) return text;
        var keys = Lingo.Keys.OrderByDescending(k => k.Length); // longest first, so phrases win over single words
        string pattern = @"\b(" + string.Join("|", keys.Select(k => Regex.Escape(k))) + @")\b";
        return Regex.Replace(text, pattern, m =>
        {
            string word = m.Groups[1].Value;
            if (!Lingo.TryGetValue(word.ToLowerInvariant(), out string cyber)) return word;
            if (cyber.Length > 0 && char.IsUpper(word[0]))
                return char.ToUpperInvariant(cyber[0]) + cyber.Substring(1).ToLowerInvariant(); // keep a leading capital
            return cyber;
        }, PyCompat.IgnoreCase);
    }
}