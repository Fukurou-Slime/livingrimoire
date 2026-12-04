using System; // for TimeGate
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Text;
using System.Linq;

// ╔════════════════════════════════════════════════════════════════════════╗
// ║ TABLE OF CONTENTS                                                      ║
// ╠════════════════════════════════════════════════════════════════════════╣
// ║ 1. STRING CONVERTERS                                                   ║
// ║ 2. UTILITY                                                             ║
// ║ 3. TRIGGERS                                                            ║
// ║ 4. SPECIAL SKILLS DEPENDENCIES                                         ║
// ║ 5. OUTPUT MANAGEMENT                                                   ║
// ║ 6. STATE MANAGEMENT                                                    ║
// ║ 7. LEARNABILITY                                                        ║
// ║ 8. MISCELLANEOUS                                                       ║
// ║ 9. UNDER USE                                                           ║
// ╚════════════════════════════════════════════════════════════════════════╝

// ╔══════════════════════════════════════════════════════════════════════╗
// ║     📜 TABLE OF CONTENTS — CLASS INDEX                               ║
// ╚══════════════════════════════════════════════════════════════════════╝

// ┌────────────────────────────┐
// │ 🧵 STRING CONVERTERS       │
// └────────────────────────────┘
// - AXFunnel
// - AXLMorseCode
// - AXNeuroSama
// - AXLHousing
// - AXLNeuroSama
// - AXStringSplit
// - PhraseInflector

// ┌────────────────────────────┐
// │ 🛠️ UTILITY                 │
// └────────────────────────────┘
// - TimeUtils
// - LGPointInt
// - distance (function)
// - LGPointFloat
// - enumRegexGrimoire
// - RegexUtil
// - CityMap
// - CityMapWithPublicTransport
// - StopWatch

// ┌────────────────────────────┐
// │ 🎯 TRIGGERS                │
// └────────────────────────────┘
// - MonthlyTrigger
// - CodeParser
// - TimeGate
// - LGFIFO
// - UniqueItemsPriorityQue
// - UniqueItemSizeLimitedPriorityQueue
// - RefreshQ
// - AnnoyedQ
// - TrgTolerance
// - AXCmdBreaker
// - AXContextCmd
// - AXInputWaiter
// - LGTypeConverter
// - DrawRnd
// - DrawRndDigits
// - AXPassword
// - TrgTime
// - Cron
// - AXStandBy
// - Cycler
// - TimeAccumulator
// - KeyWords
// - QuestionChecker
// - TrgMinute
// - TrgEveryNMinutes
// - OncePerDayGateV0
// - EveningGate
// - SimilarityScorer
// - TrueSprinkler
// - DailyEngager

// ┌──────────────────────────────────────────────┐
// │ 🧪 SPECIAL SKILLS DEPENDENCIES               │
// └──────────────────────────────────────────────┘
// - TimedMessages
// - AXLearnability
// - AlgorithmV2
// - SkillHubAlgDispenser
// - UniqueRandomGenerator
// - UniqueResponder
// - AXSkillBundle
// - AXGamification
// - Responder

// ┌────────────────────────────┐
// │ 🎛️ OUTPUT MANAGEMENT       │
// └────────────────────────────┘
// - LimUniqueResponder
// - WeightedResponder
// - PercentDripper
// - AXTimeContextResponder
// - Magic8Ball
// - Responder1Word

// ┌────────────────────────────┐
// │ 🧩 STATE MANAGEMENT        │
// └────────────────────────────┘
// - ButtonEngager
// - Differ

// ┌────────────────────────────┐
// │ 🧠 LEARNABILITY            │
// └────────────────────────────┘
// - SpiderSense
// - Strategy
// - Notes
// - Catche

// ┌────────────────────────────┐
// │ 🧿 MISCELLANEOUS           │
// └────────────────────────────┘
// - AXKeyValuePair
// - CombinatoricalUtils
// - AXNightRider

// ┌────────────────────────────┐
// │ 🚧 UNDER USE               │
// └────────────────────────────┘
// - DeepCopier
// - enumTimes
// - EmoDetectorCurious
// - EmoDetectorHappy
// - EmoDetectorStressed
// - Map
// - OutputDripper
// - getOrDefault (function)
// - DBAntiGlitch
// - Sarcophagus


// ╔════════════════════════════════════════════════════════════════════════╗
// ║                            STRING CONVERTERS                           ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region STRING CONVERTERS

public class AXFunnel
{
    // Funnel all sorts of strings to fewer or other strings
    private Dictionary<string, string> _dic;
    private string _defaultValue;

    public AXFunnel(string defaultValue = "default")
    {
        _dic = new Dictionary<string, string>();
        _defaultValue = defaultValue;
    }

    public void SetDefault(string defaultValue)
    {
        _defaultValue = defaultValue;
    }

    public AXFunnel AddKeyValue(string key, string value)
    {
        _dic[key] = value;
        return this;
    }

    public AXFunnel AddKey(string key)
    {
        _dic[key] = _defaultValue;
        return this;
    }

    public string Funnel(string key)
    {
        return _dic.ContainsKey(key) ? _dic[key] : key;
    }

    public string FunnelOrEmpty(string key)
    {
        return _dic.ContainsKey(key) ? _dic[key] : string.Empty;
    }
}
public class AXLMorseCode
{
    // A happy little Morse Code converter~! (◕‿◕✿)
    private readonly Dictionary<char, string> _morseDict = new Dictionary<char, string>
    {
        {'A', ".-"}, {'B', "-..."}, {'C', "-.-."}, {'D', "-.."},
        {'E', "."}, {'F', "..-."}, {'G', "--."}, {'H', "...."},
        {'I', ".."}, {'J', ".---"}, {'K', "-.-"}, {'L', ".-.."},
        {'M', "--"}, {'N', "-."}, {'O', "---"}, {'P', ".--."},
        {'Q', "--.-"}, {'R', ".-."}, {'S', "..."}, {'T', "-"},
        {'U', "..-"}, {'V', "...-"}, {'W', ".--"}, {'X', "-..-"},
        {'Y', "-.--"}, {'Z', "--.."},
        {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"},
        {'4', "....-"}, {'5', "....."}, {'6', "-...."}, {'7', "--..."},
        {'8', "---.."}, {'9', "----."},
        {' ', "/"}
    };

    private readonly Dictionary<string, string> _reverseMorse;

    public AXLMorseCode()
    {
        _reverseMorse = new Dictionary<string, string>();
        foreach (var kvp in _morseDict)
        {
            _reverseMorse[kvp.Value] = kvp.Key.ToString();
        }
    }

    public string ConvertToMorse(string text)
    {
        // Converts text to Morse code! (◠‿◠)
        var result = new List<string>();
        foreach (char c in text.ToUpper())
        {
            if (_morseDict.ContainsKey(c))
            {
                result.Add(_morseDict[c]);
            }
        }
        return string.Join(" ", result);
    }

    public string ConvertFromMorse(string morseCode)
    {
        // Converts Morse code back to text! (ﾉ◕ヮ◕)ﾉ*:･ﾟ✧
        string[] codes = morseCode.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var result = new List<string>();
        foreach (string code in codes)
        {
            if (_reverseMorse.ContainsKey(code))
            {
                result.Add(_reverseMorse[code]);
            }
        }
        return string.Join("", result);
    }
}
public class AXNeuroSama
{
    private int _rate;
    private Responder _nyaa;
    private DrawRnd _rnd;

    public AXNeuroSama(int rate)
    {
        _rate = rate;
        _nyaa = new Responder(" heart", " heart", " wink", " heart heart heart");
        _rnd = new DrawRnd();
    }

    public string Decorate(string output)
    {
        if (string.IsNullOrEmpty(output)) return output;

        if (DrawRnd.GetSimpleRndNum(_rate) == 0)
        {
            return output + _nyaa.GetAResponse();
        }

        return output;
    }
}
public class AXLHousing
{
    public virtual string Decorate(string str1)
    {
        // override me
        return string.Empty;
    }
}
public class AXLNeuroSama : AXLHousing
{
    private AXNeuroSama _nyaa;

    public AXLNeuroSama()
    {
        _nyaa = new AXNeuroSama(3);
    }

    public override string Decorate(string str1)
    {
        return _nyaa.Decorate(str1);
    }
}
public class AXStringSplit
{
    // May be used to prepare data before saving or after loading
    // The advantage is less data fields. Example: {skills: s1_s2_s3}
    private string _separator;

    public AXStringSplit()
    {
        _separator = "_";
    }

    public void SetSeparator(string separator)
    {
        _separator = separator;
    }

    public string[] Split(string str)
    {
        return str.Split(new[] { _separator }, StringSplitOptions.None);
    }

    public string StringBuilder(string[] list)
    {
        return string.Join(_separator, list);
    }
}
public class PhraseInflector
{
    public static Dictionary<string, string> InflectionMap = new Dictionary<string, string>
    {
        {"i", "you"},
        {"me", "you"},
        {"my", "your"},
        {"mine", "yours"},
        {"you", "i"},
        {"your", "my"},
        {"yours", "mine"},
        {"am", "are"},
        {"are", "am"},
        {"was", "were"},
        {"were", "was"},
        {"i'd", "you would"},
        {"i've", "you have"},
        {"you've", "I have"},
        {"you'll", "I will"}
    };

    public static HashSet<string> Verbs = new HashSet<string>
    {
        "am", "are", "was", "were", "have", "has", "had", "do", "does", "did"
    };

    public static bool IsVerb(string word)
    {
        return Verbs.Contains(word);
    }

    public static string InflectPhrase(string phrase)
    {
        string[] words = phrase.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var result = new List<string>();

        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];
            string lowerWord = word.ToLower();
            string inflectedWord = word;

            if (InflectionMap.ContainsKey(lowerWord))
            {
                inflectedWord = InflectionMap[lowerWord];

                if (lowerWord == "you")
                {
                    if (i == words.Length - 1 || (i > 0 && IsVerb(words[i - 1].ToLower())))
                    {
                        inflectedWord = "me";
                    }
                    else
                    {
                        inflectedWord = "I";
                    }
                }
            }

            // Preserve capitalization
            if (word.Length > 0 && char.IsUpper(word[0]))
            {
                inflectedWord = char.ToUpper(inflectedWord[0]) + inflectedWord.Substring(1);
            }

            result.Add(inflectedWord);
        }

        return string.Join(" ", result);
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                               UTILITY                                  ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region UTILITY

public class TimeUtils
{
    public static string GetCurrentTimeStamp()
    {
        // Get the current time
        DateTime currentTime = DateTime.Now;

        // Format the time as "HH:mm"
        string formattedTime = currentTime.ToString("HH:mm");

        // Return the formatted time
        return formattedTime;
    }
    public static int GetMonthAsInt()
    {
        // Get the current date
        DateTime currentDate = DateTime.Now;

        // Extract the month part
        int currentMonth = currentDate.Month;

        // Return the month as an integer
        return currentMonth;
    }

    public static int GetDayOfTheMonthAsInt()
    {
        // Get the current date
        DateTime currentDate = DateTime.Now;

        // Extract the day of the month
        int dayOfMonth = currentDate.Day;

        // Return the day as an integer
        return dayOfMonth;
    }

    public static int GetCurrentYear()
    {
        int currentYear = DateTime.Now.Year;
        return currentYear;
    }

    public static string GetMinutes()
    {
        // Get the current time
        DateTime currentTime = DateTime.Now;

        // Extract the minutes part
        string minutes = currentTime.ToString("mm");

        // Return the minutes as a string
        return minutes;
    }
    public static string GetSeconds()
    {
        // Get the current time
        DateTime currentTime = DateTime.Now;

        // Extract the seconds part
        string seconds = currentTime.ToString("ss");

        // Return the seconds as a string
        return seconds;
    }

    public static int GetCurrentDayOfWeekAsInt()
    {
        // Get the current culture
        System.Globalization.CultureInfo myCulture = System.Globalization.CultureInfo.CurrentCulture;

        // Get the day of the week for today
        DayOfWeek dayOfWeek = myCulture.Calendar.GetDayOfWeek(DateTime.Today);

        // Convert to an integer (1 to 7)
        int dayNumber = (int)dayOfWeek + 1;

        // Handle Sunday (7) as a special case
        if (dayNumber == 8)
        {
            dayNumber = 1;
        }

        return dayNumber;
    }

    public static string GetDayOfDWeek()
    {
        int n = GetCurrentDayOfWeekAsInt();
        switch (n)
        {
            case 1:
                return "sunday";
            case 2:
                return "monday";
            case 3:
                return "tuesday";
            case 4:
                return "wednesday";
            case 5:
                return "thursday";
            case 6:
                return "friday";
            case 7:
                return "saturday";
            default:
                return "Invalid day number";
        }
    }
    public static int GetSecondsAsInt()
    {
        return DateTime.Now.Second;
    }

    public static int GetMinutesAsInt()
    {
        return DateTime.Now.Minute;
    }

    public static int GetHoursAsInt()
    {
        return DateTime.Now.Hour;
    }

    public static string GetFutureInXMin(int minutes)
    {
        // Get the current time
        DateTime currentTime = DateTime.Now;

        // Format the time as "HH:mm"
        string formattedTime = currentTime.AddMinutes(minutes).ToString("HH:mm");

        // Return the formatted time
        return formattedTime;
    }

    public static string GetPastInXMin(int minutes)
    {
        // Get the current time
        DateTime currentTime = DateTime.Now;

        // Format the time as "HH:mm"
        string formattedTime = currentTime.AddMinutes(-minutes).ToString("HH:mm");

        // Return the formatted time
        return formattedTime;
    }
    public static string TranslateMonth(int month1)
    {
        string dMonth = "";

        switch (month1)
        {
            case 1:
                dMonth = "January";
                break;
            case 2:
                dMonth = "February";
                break;
            case 3:
                dMonth = "March";
                break;
            case 4:
                dMonth = "April";
                break;
            case 5:
                dMonth = "May";
                break;
            case 6:
                dMonth = "June";
                break;
            case 7:
                dMonth = "July";
                break;
            case 8:
                dMonth = "August";
                break;
            case 9:
                dMonth = "September";
                break;
            case 10:
                dMonth = "October";
                break;
            case 11:
                dMonth = "November";
                break;
            case 12:
                dMonth = "December";
                break;
            default:
                // Handle invalid month values (optional)
                dMonth = "Invalid Month";
                break;
        }

        return dMonth;
    }
    public static string TranslateMonthDay(int day1)
    {
        string dday = "";
        switch (day1)
        {
            case 1:
                dday = "first_of";
                break;
            case 2:
                dday = "second_of";
                break;
            case 3:
                dday = "third_of";
                break;
            case 4:
                dday = "fourth_of";
                break;
            case 5:
                dday = "fifth_of";
                break;
            case 6:
                dday = "six_of";
                break;
            case 7:
                dday = "seventh_of";
                break;
            case 8:
                dday = "eighth_of";
                break;
            case 9:
                dday = "nineth_of";
                break;
            case 10:
                dday = "tenth_of";
                break;
            case 11:
                dday = "eleventh_of";
                break;
            case 12:
                dday = "twelveth_of";
                break;
            case 13:
                dday = "thirteenth_of";
                break;
            case 14:
                dday = "fourteenth_of";
                break;
            case 15:
                dday = "fifteenth_of";
                break;
            case 16:
                dday = "sixteenth_of";
                break;
            case 17:
                dday = "seventeenth_of";
                break;
            case 18:
                dday = "eighteenth_of";
                break;
            case 19:
                dday = "nineteenth_of";
                break;
            case 20:
                dday = "twentyth_of";
                break;
            case 21:
                dday = "twentyfirst_of";
                break;
            case 22:
                dday = "twentysecond_of";
                break;
            case 23:
                dday = "twentythird_of";
                break;
            case 24:
                dday = "twentyfourth_of";
                break;
            case 25:
                dday = "twentyfifth_of";
                break;
            case 26:
                dday = "twentysixth_of";
                break;
            case 27:
                dday = "twentyseventh_of";
                break;
            case 28:
                dday = "twentyeighth_of";
                break;
            case 29:
                dday = "twentynineth_of";
                break;
            case 30:
                dday = "thirtyth_of";
                break;
            case 31:
                dday = "thirtyfirst_of";
                break;
            default:
                dday = "Invalid_day";
                break;
        }
        return dday;
    }
    public static bool SmallToBig(params int[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            if (!(a[i] < a[i + 1]))
            {
                return false;
            }
        }
        return true;
    }

    public static bool IsDayTime()
    {
        int hour = GetHoursAsInt();
        return hour > 5 && hour < 19;
    }

    public static string PartOfDay()
    {
        int hour = GetHoursAsInt();

        if (SmallToBig(5, hour, 12))
        {
            return "morning";
        }
        else if (SmallToBig(11, hour, 17))
        {
            return "afternoon";
        }
        else if (SmallToBig(16, hour, 21))
        {
            return "evening";
        }
        else
        {
            return "night";
        }
    }

    public static bool IsNight()
    {
        int hour = GetHoursAsInt();
        return hour > 20 || hour < 6;
    }
    public static string GetYesterday()
    {
        int n = GetCurrentDayOfWeekAsInt();
        switch (n)
        {
            case 2:
                return "sunday";
            case 3:
                return "monday";
            case 4:
                return "tuesday";
            case 5:
                return "wednesday";
            case 6:
                return "thursday";
            case 7:
                return "friday";
            case 1:
                return "saturday";
            default:
                return "Invalid day number";
        }
    }

    public static string GetTomorrow()
    {
        int n = GetCurrentDayOfWeekAsInt();
        switch (n)
        {
            case 7:
                return "sunday";
            case 1:
                return "monday";
            case 2:
                return "tuesday";
            case 3:
                return "wednesday";
            case 4:
                return "thursday";
            case 5:
                return "friday";
            case 6:
                return "saturday";
            default:
                return "Invalid day number";
        }
    }
    public static string GetLocalTimeZone()
    {
        TimeZoneInfo localTimeZone = TimeZoneInfo.Local;
        return localTimeZone.Id;
    }
    public static bool IsLeapYear(int year)
    {
        // Divisible by 4.
        bool b1 = (year % 4 == 0);

        // Divisible by 4, not by 100, or divisible by 400.
        return b1 && (year % 100 != 0 || year % 400 == 0);
    }

    public static string GetCurrentMonthName()
    {
        return TranslateMonth(GetMonthAsInt());
    }

    public static string GetCurrentMonthDay()
    {
        return TranslateMonthDay(GetDayOfTheMonthAsInt());
    }


    public static string FindDay(int month, int day, int year)
    {
        // Validate input: Ensure day is within a valid range (1 to 31).
        if (day > 31)
        {
            return "";
        }

        // Check specific months with 30 days.
        if (day > 30 && (month == 4 || month == 6 || month == 9 || month == 11))
        {
            return "";
        }

        // Check February for leap year.
        if (month == 2)
        {
            if (IsLeapYear(year))
            {
                if (day > 29)
                {
                    return "";
                }
            }
            else if (day > 28)
            {
                return "";
            }
        }

        DateTime localDate = new DateTime(year, month, day);
        DayOfWeek dayOfWeek = localDate.DayOfWeek;
        return dayOfWeek.ToString().ToLower();
    }

    public static string NextDayOnDate(int dayOfMonth)
    {
        // Get the weekday on the next dayOfMonth.
        int today = DateTime.Now.Day;
        int nextMonth = DateTime.Now.Month;
        int nextYear = DateTime.Now.Year;

        if (today <= dayOfMonth)
        {
            return FindDay(nextMonth, dayOfMonth, nextYear);
        }
        else if (nextMonth != 12) // December?
        {
            return FindDay(nextMonth + 1, dayOfMonth, nextYear);
        }

        return FindDay(1, dayOfMonth, nextYear + 1);
    }

}
public class LGPointInt
{
    public int X;
    public int Y;

    public LGPointInt(int xInit, int yInit)
    {
        X = xInit;
        Y = yInit;
    }

    public void Shift(int xOffset, int yOffset)
    {
        X += xOffset;
        Y += yOffset;
    }

    public void SetPosition(int newX, int newY)
    {
        X = newX;
        Y = newY;
    }

    public void Reset()
    {
        X = 0;
        Y = 0;
    }

    public override string ToString()
    {
        return $"Point({X},{Y})";
    }

    // distance (function): C# has no free functions, so the python
    // module level distance(a, b) lives here as CalculateDistance
    public double CalculateDistance(LGPointInt pointA, LGPointInt pointB)
    {
        double dx = pointA.X - pointB.X;
        double dy = pointA.Y - pointB.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
public class LGPointFloat
{
    public double X;
    public double Y;

    public LGPointFloat(double xInit, double yInit)
    {
        X = xInit;
        Y = yInit;
    }

    public void Shift(double xOffset, double yOffset)
    {
        X += xOffset;
        Y += yOffset;
    }

    public override string ToString()
    {
        return $"Point({X},{Y})";
    }

    public static double CalculateDistance(LGPointFloat pointA, LGPointFloat pointB)
    {
        double dx = pointA.X - pointB.X;
        double dy = pointA.Y - pointB.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}

public enum EnumRegexGrimoire
{
    email,
    timeStamp,
    int_type,
    double_num,
    repeatedWord,
    phone,
    trackingID,
    IPV4,
    domain,
    number,
    secondlessTimeStamp,
    date_stamp,
    fullDate,
    simpleTimeStamp,
    duplicatWord,
    firstWord,
    lastWord,
    surname,
    realNumber,
    numberStripper
}
// returns expression of type theRegex from the string str2Check
public class RegexUtil
{
    public static Dictionary<EnumRegexGrimoire, string> regexDictionary = new Dictionary<EnumRegexGrimoire, string>
    {
        { EnumRegexGrimoire.email, "[A-Z0-9a-z._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,6}" },
        { EnumRegexGrimoire.timeStamp, "[0-9]{1,2}:[0-9]{1,2}:[0-9]{1,2}" },
        { EnumRegexGrimoire.simpleTimeStamp, "[0-9]{1,2}:[0-9]{1,2}" },
        { EnumRegexGrimoire.int_type, "[-+]?[0-9]{1,13}" },
        { EnumRegexGrimoire.double_num, "[-+]?[0-9]*[.,][0-9]*" },
        { EnumRegexGrimoire.repeatedWord, "\\b([\\w\\s']+) \\1\\b" },
        { EnumRegexGrimoire.phone, "[0]\\d{9}" },
        { EnumRegexGrimoire.trackingID, "[A-Z]{2}[0-9]{9}[A-Z]{2}" },
        { EnumRegexGrimoire.IPV4, "([0-9]{1,3}\\.){3}[0-9]{1,3}" },
        { EnumRegexGrimoire.domain, "[A-Za-z0-9.-]+\\.[A-Za-z]{2,6}" },
        { EnumRegexGrimoire.number, "\\d+(\\.\\d+)?" },
        { EnumRegexGrimoire.secondlessTimeStamp, "[0-9]{1,2}:[0-9]{1,2}" },
        { EnumRegexGrimoire.date_stamp, "[0-9]{1,4}/[0-9]{1,2}/[0-9]{1,2}" },
        { EnumRegexGrimoire.fullDate, "[0-9]{1,4}/[0-9]{1,2}/[0-9]{1,2} [0-9]{1,2}:[0-9]{1,2}:[0-9]{1,2}" },
        { EnumRegexGrimoire.duplicatWord, "\\b(\\w+)\\b(?=.*\\b\\1\\b)" },
        { EnumRegexGrimoire.firstWord, "^\\w+" },
        { EnumRegexGrimoire.lastWord, "\\w+$" },
        { EnumRegexGrimoire.surname, "\\s+[^\\s]+" },
        { EnumRegexGrimoire.realNumber, "[-+]?[0-9]*[.,][0-9]*" }, // -30.77 / 40.05
        { EnumRegexGrimoire.numberStripper, "[^\\d]+" }
    };

    public RegexUtil()
    {
        // kept so existing "new RegexUtil()" calls still compile; nothing to set up
    }

    public static string ExtractRegex(string theRegex, string str2Check)
    {
        Match match = Regex.Match(str2Check, theRegex);
        if (match.Success)
        {
            return match.Value.Trim();
        }
        return string.Empty;
    }

    public static string ExtractRegex(EnumRegexGrimoire theRegex, string str2Check)
    {
        // overload kept for existing C# code
        return ExtractEnumRegex(theRegex, str2Check);
    }

    public static string ExtractEnumRegex(EnumRegexGrimoire theRegex, string str2Check)
    {
        // example usage:
        // RegexUtil.ExtractEnumRegex(EnumRegexGrimoire.domain, "the site is creamedcorn.com ok?")
        return ExtractRegex(regexDictionary[theRegex], str2Check);
    }

    public static List<string> ExtractAllRegexes(string theRegex, string str2Check)
    {
        // return a list of all matches
        var results = new List<string>();
        if (string.IsNullOrEmpty(str2Check) || string.IsNullOrEmpty(theRegex))
        {
            return results;
        }
        foreach (Match match in Regex.Matches(str2Check, theRegex))
        {
            results.Add(match.Value);
        }
        return results;
    }

    public static List<string> ExtractAllEnumRegexes(EnumRegexGrimoire theRegex, string str2Check)
    {
        // return a list of all matches
        return ExtractAllRegexes(regexDictionary[theRegex], str2Check);
    }

    public static LGPointInt PointRegex(string str2Check)
    {
        // "Point(3,5)" -> LGPointInt(3, 5)
        // 1st number found is X, 2nd number found is Y (0 if missing)
        MatchCollection matches = Regex.Matches(str2Check, "[-+]?[0-9]{1,13}");
        int x = 0;
        int y = 0;
        if (matches.Count > 0)
        {
            int.TryParse(matches[0].Value, out x);
        }
        if (matches.Count > 1)
        {
            int.TryParse(matches[1].Value, out y);
        }
        return new LGPointInt(x, y);
    }

    public static string AfterWord(string word, string str2Check)
    {
        // returns the text that comes after word
        Match match = Regex.Match(str2Check, "(?<=" + word + ")(.*)");
        if (match.Success)
        {
            return match.Value.Trim();
        }
        return string.Empty;
    }
}
public class CityMap
{
    private Dictionary<string, List<string>> _streets;
    private int _n;
    private string _lastInput;

    public CityMap(int n)
    {
        _streets = new Dictionary<string, List<string>>();
        _n = n;
        _lastInput = "standby";
    }

    public void AddStreet(string currentStreet, string newStreet)
    {
        if (!_streets.ContainsKey(currentStreet))
        {
            _streets[currentStreet] = new List<string>();
        }
        if (string.IsNullOrEmpty(newStreet))
        {
            return;
        }
        if (!_streets.ContainsKey(newStreet))
        {
            _streets[newStreet] = new List<string>();
        }

        if (!_streets[currentStreet].Contains(newStreet))
        {
            _streets[currentStreet].Add(newStreet);
            if (_streets[currentStreet].Count > _n)
            {
                _streets[currentStreet].RemoveAt(0);
            }
        }

        if (!_streets[newStreet].Contains(currentStreet))
        {
            _streets[newStreet].Add(currentStreet);
            if (_streets[newStreet].Count > _n)
            {
                _streets[newStreet].RemoveAt(0);
            }
        }
    }

    public void AddStreetsFromString(string currentStreet, string streetsString)
    {
        foreach (var street in streetsString.Split('_'))
        {
            AddStreet(currentStreet, street);
        }
    }

    public void Learn(string input)
    {
        if (input == _lastInput)
        {
            return;
        }
        AddStreet(_lastInput, input);
        _lastInput = input;
    }

    public List<string> FindPath(string start, string goal, string avoid, int maxLength = 4)
    {
        if (!_streets.ContainsKey(start))
        {
            return new List<string>();
        }

        var queue = new Queue<(string, List<string>)>();
        queue.Enqueue((start, new List<string> { start }));
        var visited = new HashSet<string> { start };

        while (queue.Count > 0)
        {
            var currentTuple = queue.Dequeue();
            var current = currentTuple.Item1;
            var path = currentTuple.Item2;

            if (path.Count > maxLength)
            {
                return new List<string>();
            }
            if (current == goal)
            {
                return path;
            }

            foreach (var neighbor in _streets[current])
            {
                if (!visited.Contains(neighbor) && neighbor != avoid)
                {
                    var newPath = new List<string>(path);
                    newPath.Add(neighbor);
                    queue.Enqueue((neighbor, newPath));
                    visited.Add(neighbor);
                }
            }
        }

        return new List<string>();
    }

    public string GetRandomStreet(string current)
    {
        if (!_streets.ContainsKey(current) || _streets[current].Count == 0)
        {
            return string.Empty;
        }
        var random = new Random();
        return _streets[current][random.Next(_streets[current].Count)];
    }

    public string GetStreetsString(string street)
    {
        if (!_streets.ContainsKey(street) || _streets[street].Count == 0)
        {
            return string.Empty;
        }
        return string.Join("_", _streets[street]);
    }

    public string GetFirstStreet(string current)
    {
        if (!_streets.ContainsKey(current) || _streets[current].Count == 0)
        {
            return string.Empty;
        }
        return _streets[current][0];
    }

    public static CityMap CreateCityMapFromPath(List<string> path)
    {
        var newMap = new CityMap(1);
        for (int i = 0; i < path.Count - 1; i++)
        {
            newMap.AddStreet(path[i], path[i + 1]);
        }
        return newMap;
    }

    public List<string> FindPathWithMust(string start, string goal, string must, int maxLength = 4)
    {
        if (!_streets.ContainsKey(start) || !_streets.ContainsKey(must) || !_streets.ContainsKey(goal))
        {
            return new List<string>();
        }

        var toMust = FindPath(start, must, "", maxLength);
        if (toMust.Count == 0)
        {
            return new List<string>();
        }

        var fromMust = FindPath(must, goal, "", maxLength);
        if (fromMust.Count == 0)
        {
            return new List<string>();
        }

        var result = new List<string>(toMust);
        result.AddRange(fromMust.GetRange(1, fromMust.Count - 1));
        return result;
    }
}
public class CityMapWithPublicTransport
{
    private Dictionary<string, List<string>> _streets;
    private Dictionary<string, List<string>> _transportLines;
    private int _n;
    private string _lastInput;

    public CityMapWithPublicTransport(int n)
    {
        _streets = new Dictionary<string, List<string>>();
        _transportLines = new Dictionary<string, List<string>>();
        _n = n;
        _lastInput = "standby";
    }

    public void AddStreet(string current, string @new)
    {
        if (!_streets.ContainsKey(current))
        {
            _streets[current] = new List<string>();
        }
        if (!_streets.ContainsKey(@new))
        {
            _streets[@new] = new List<string>();
        }

        if (!_streets[current].Contains(@new))
        {
            _streets[current].Add(@new);
            if (_streets[current].Count > _n)
            {
                _streets[current].RemoveAt(0);
            }
        }

        if (!_streets[@new].Contains(current))
        {
            _streets[@new].Add(current);
            if (_streets[@new].Count > _n)
            {
                _streets[@new].RemoveAt(0);
            }
        }
    }

    public void AddTransportLine(string line, List<string> stops)
    {
        _transportLines[line] = stops;
        for (int i = 0; i < stops.Count - 1; i++)
        {
            AddStreet(stops[i], stops[i + 1]);
        }
    }

    public void Learn(string input)
    {
        if (input == _lastInput)
        {
            return;
        }
        AddStreet(_lastInput, input);
        _lastInput = input;
    }

    public List<string> FindPath(string start, string goal, string avoid = "", int maxLength = 4, bool useTransport = true)
    {
        if (!_streets.ContainsKey(start))
        {
            return new List<string>();
        }

        var queue = new Queue<(string, List<string>, string)>();
        queue.Enqueue((start, new List<string> { start }, "walk"));
        var visited = new HashSet<string> { start + "_walk" };

        while (queue.Count > 0)
        {
            var currentTuple = queue.Dequeue();
            var current = currentTuple.Item1;
            var path = currentTuple.Item2;
            var mode = currentTuple.Item3;

            if (path.Count > maxLength)
            {
                continue;
            }
            if (current == goal)
            {
                return path;
            }

            foreach (var neighbor in _streets[current])
            {
                if (neighbor != avoid && !visited.Contains(neighbor + "_walk"))
                {
                    visited.Add(neighbor + "_walk");
                    var newPath = new List<string>(path);
                    newPath.Add(neighbor);
                    queue.Enqueue((neighbor, newPath, "walk"));
                }
            }

            if (useTransport)
            {
                foreach (var line in _transportLines.Keys)
                {
                    var stops = _transportLines[line];
                    var idx = stops.IndexOf(current);
                    if (idx == -1)
                    {
                        continue;
                    }

                    if (idx + 1 < stops.Count)
                    {
                        var next = stops[idx + 1];
                        if (!visited.Contains(next + "_" + line))
                        {
                            visited.Add(next + "_" + line);
                            var newPath = new List<string>(path);
                            newPath.Add(next);
                            queue.Enqueue((next, newPath, line));
                        }
                    }

                    if (idx > 0)
                    {
                        var prev = stops[idx - 1];
                        if (!visited.Contains(prev + "_" + line))
                        {
                            visited.Add(prev + "_" + line);
                            var newPath = new List<string>(path);
                            newPath.Add(prev);
                            queue.Enqueue((prev, newPath, line));
                        }
                    }
                }
            }
        }

        return new List<string>();
    }
}
public class StopWatch
{
    // stop watch class with proper encapsulation
    private double _startTime = 0.0;
    private double _pausedElapsed = 0.0;
    private bool _isPaused = false;
    private bool _isRunning = false;

    public StopWatch()
    {
    }

    private static double PerfCounter()
    {
        // high resolution clock in seconds
        return (double)System.Diagnostics.Stopwatch.GetTimestamp() / System.Diagnostics.Stopwatch.Frequency;
    }

    public void StartTimer()
    {
        _startTime = PerfCounter();
        _pausedElapsed = 0.0;
        _isPaused = false;
        _isRunning = true;
    }

    public void PauseTimer()
    {
        if (_isRunning && !_isPaused)
        {
            _pausedElapsed += PerfCounter() - _startTime;
            _isPaused = true;
        }
    }

    public void ResumeTimer()
    {
        if (_isRunning && _isPaused)
        {
            _startTime = PerfCounter();
            _isPaused = false;
        }
    }

    public void ResetTimer()
    {
        _isRunning = false;
        _isPaused = false;
        _pausedElapsed = 0.0;
        _startTime = 0.0;
    }

    public bool IsRunning()
    {
        // Return True if timer is running (not paused and not stopped).
        return _isRunning;
    }

    public bool IsPaused()
    {
        // Return True if timer is paused.
        return _isPaused;
    }

    public double GetCurrentSeconds()
    {
        // Get raw total seconds elapsed.
        if (!_isRunning)
        {
            return 0;
        }

        if (_isPaused)
        {
            return _pausedElapsed;
        }

        return _pausedElapsed + (PerfCounter() - _startTime);
    }

    public string GetTimeElapsed()
    {
        // Get formatted elapsed time as string.
        double totalSeconds = GetCurrentSeconds();

        int hours = (int)(totalSeconds / 3600);
        int minutes = (int)((totalSeconds % 3600) / 60);
        int seconds = (int)(totalSeconds % 60);

        var parts = new List<string>();
        if (hours > 0)
        {
            parts.Add(hours + " hour" + (hours != 1 ? "s" : ""));
        }
        if (minutes > 0)
        {
            parts.Add(minutes + " minute" + (minutes != 1 ? "s" : ""));
        }
        if (seconds > 0 || parts.Count == 0)
        {
            parts.Add(seconds + " second" + (seconds != 1 ? "s" : ""));
        }

        return string.Join(" ", parts);
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                               TRIGGERS                                 ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region TRIGGERS

public class MonthlyTrigger
{
    private int _lastRunMonth = -1;
    private int _day;
    private int _hour;
    private int _minute;

    public MonthlyTrigger(int day = 1, int hour = 22, int minute = 35)
    {
        _day = day;
        _hour = hour;
        _minute = minute;
    }

    public bool Tick()
    {
        DateTime now = DateTime.Now;

        // Check date + time
        if (now.Day == _day && now.Hour == _hour && now.Minute == _minute)
        {
            // Ensure it runs only once per month
            if (_lastRunMonth != now.Month)
            {
                _lastRunMonth = now.Month;
                return true;
            }
        }
        return false;
    }
}
public class CodeParser
{
    public static int ExtractCodeNumber(string s)
    {
        string pattern = "^code (\\d+)$";
        var regex = new Regex(pattern, RegexOptions.None);
        var match = regex.Match(s);

        if (match.Success && match.Groups.Count > 1)
        {
            string numberString = match.Groups[1].Value;
            int number;
            if (int.TryParse(numberString, out number))
            {
                return number;
            }
        }

        return -1;
    }
}
public class TimeGate
{
    private int pause = 5; // minutes to keep gate closed
    private DateTime openedGate = DateTime.Now;

    public TimeGate(int minutes)
    {
        System.Threading.Thread.Sleep(100);
        this.pause = minutes;
    }

    public TimeGate()
    {
        System.Threading.Thread.Sleep(100);
    }

    public void SetPause(int pause)
    {
        if (pause < 60 && pause > 0)
        {
            this.pause = pause;
        }
    }

    public void OpenGate()
    {
        // The gate will stay open for pause minutes.
        this.openedGate = this.openedGate.AddMinutes(pause);
    }

    public void Close()
    {
        openedGate = new DateTime();
    }

    public bool IsClosed()
    {
        return DateTime.Compare(openedGate, DateTime.Now) < 0;
    }

    public bool IsOpen()
    {
        return !IsClosed();
    }

    public void OpenGate(int minutes)
    {
        this.openedGate = this.openedGate.AddMinutes(minutes);
    }
    public void openGateforNSeconds(int n)
    {
        this.openedGate = this.openedGate.AddSeconds(n);
    }
}
public class LGFIFO

{
    private List<object> _queue = new List<object>();

    public string Description
    {
        get
        {
            return string.Join(" ", _queue.Select(x => x.ToString()));
        }
    }

    public bool IsEmpty()
    {
        return _queue.Count == 0;
    }

    public object? Peek()
    {
        return IsEmpty() ? null : _queue[0];
    }

    public void Insert(object data)
    {
        _queue.Add(data);
    }

    public object? Poll()
    {
        if (IsEmpty()) return null;
        var item = _queue[0];
        _queue.RemoveAt(0);
        return item;
    }

    public int Size()
    {
        return _queue.Count;
    }

    public void Clear()
    {
        _queue.Clear();
    }

    public void RemoveItem(object item)
    {
        int index = _queue.FindIndex(x => x.ToString() == item.ToString());
        if (index >= 0)
        {
            _queue.RemoveAt(index);
        }
    }

    public object? GetRandomElement()
    {
        if (IsEmpty()) return null;
        var random = new Random();
        int index = random.Next(0, _queue.Count);
        return _queue[index];
    }

    public bool Contains(object item)
    {
        return _queue.Any(x => x.ToString() == item.ToString());
    }
}
public class UniqueItemsPriorityQue
{
    protected List<string> _queue = new List<string>();

    public string Description
    {
        get
        {
            return string.Join(" ", _queue);
        }
    }

    public bool IsEmpty()
    {
        return _queue.Count == 0;
    }

    public string Peek()
    {
        if (IsEmpty()) return string.Empty;
        return _queue[0];
    }

    public virtual void Insert(string data)
    {
        if (!_queue.Any(x => x == data))
        {
            _queue.Add(data);
        }
    }

    public string Poll()
    {
        if (IsEmpty()) return string.Empty;
        var item = _queue[0];
        _queue.RemoveAt(0);
        return item;
    }

    public int Size()
    {
        return _queue.Count;
    }

    public void Clear()
    {
        _queue.Clear();
    }

    public virtual void RemoveItem(string item)
    {
        int index = _queue.IndexOf(item);
        if (index >= 0)
        {
            _queue.RemoveAt(index);
        }
    }

    public string GetRandomElement()
    {
        if (IsEmpty()) return string.Empty;
        var random = new Random();
        int index = random.Next(0, _queue.Count);
        return _queue[index];
    }

    public bool Contains(string item)
    {
        return _queue.Contains(item);
    }

    public bool StringContainsResponse(string item)
    {
        foreach (var response in _queue)
        {
            if (string.IsNullOrEmpty(response))
            {
                continue;
            }
            if (item.Contains(response))
            {
                return true;
            }
        }
        return false;
    }
}
public class UniqueItemSizeLimitedPriorityQueue : UniqueItemsPriorityQue
{
    private int _limit;

    public UniqueItemSizeLimitedPriorityQueue(int limit)
    {
        _limit = limit;
    }

    public int GetLimit()
    {
        return _limit;
    }

    public void SetLimit(int limit)
    {
        _limit = limit;
    }

    public override void Insert(string data)
    {
        if (Size() == _limit)
        {
            Poll();
        }
        base.Insert(data);
    }

    public List<string> GetAsList()
    {
        return _queue;
    }
}
public class RefreshQ : UniqueItemSizeLimitedPriorityQueue
{
    public RefreshQ(int limit) : base(limit)
    {
    }

    public override void RemoveItem(string item)
    {
        int index = _queue.IndexOf(item);
        if (index >= 0)
        {
            _queue.RemoveAt(index);
        }
    }

    public override void Insert(string data)
    {
        // FILO (First In Last Out) behavior
        if (Contains(data))
        {
            RemoveItem(data);
        }
        base.Insert(data);
    }

    public void Stuff(string data)
    {
        // FILO behavior with direct queue access
        if (Size() == GetLimit())
        {
            Poll();
        }
        _queue.Add(data);
    }
}
public class AnnoyedQ
{
    private RefreshQ _q1;
    private RefreshQ _q2;
    private RefreshQ _stuffedQueue;

    public AnnoyedQ(int queLim)
    {
        _q1 = new RefreshQ(queLim);
        _q2 = new RefreshQ(queLim);
        _stuffedQueue = new RefreshQ(queLim);
    }

    public void Learn(string ear)
    {
        if (_q1.Contains(ear))
        {
            _q2.Insert(ear);
            _stuffedQueue.Stuff(ear);
            return;
        }
        _q1.Insert(ear);
    }

    public bool IsAnnoyed(string ear)
    {
        return _q2.StringContainsResponse(ear);
    }

    public void Reset()
    {
        for (int i = 0; i < _q1.GetLimit(); i++)
        {
            Learn("throwaway_string_" + i);
        }
    }

    public bool AnnoyedLevel(string ear, int level)
    {
        return _stuffedQueue.GetAsList().Count(x => x == ear) > level;
    }
}
public class TrgTolerance
{
    private int _maxRepeats;
    private int _repeats;

    public TrgTolerance(int maxRepeats)
    {
        _maxRepeats = maxRepeats;
        _repeats = maxRepeats;
    }

    public void SetMaxRepeats(int maxRepeats)
    {
        _maxRepeats = maxRepeats;
        Reset();
    }

    public void Reset()
    {
        _repeats = _maxRepeats;
    }

    public bool Trigger()
    {
        _repeats -= 1;
        return _repeats > 0;
    }

    public void Disable()
    {
        _repeats = 0;
    }
}
public class AXCmdBreaker
{
    private readonly string _conjuration;

    public AXCmdBreaker(string conjuration)
    {
        _conjuration = conjuration;
    }

    public string ExtractCmdParam(string s1)
    {
        if (s1.Contains(_conjuration))
        {
            return s1.Replace(_conjuration, "").Trim();
        }
        return string.Empty;
    }
}
public class AXContextCmd
{
    // engage on commands
    // when commands are engaged, context commands can also engage
    public UniqueItemSizeLimitedPriorityQueue Commands;
    public UniqueItemSizeLimitedPriorityQueue ContextCommands;
    private bool _trgTolerance = false;

    public AXContextCmd()
    {
        Commands = new UniqueItemSizeLimitedPriorityQueue(5);
        ContextCommands = new UniqueItemSizeLimitedPriorityQueue(5);
    }

    public bool EngageCommand(string s1)
    {
        if (string.IsNullOrEmpty(s1))
        {
            return false;
        }
        // active context
        if (ContextCommands.Contains(s1))
        {
            _trgTolerance = true;
            return true;
        }
        // exit context:
        if (_trgTolerance && !Commands.Contains(s1))
        {
            _trgTolerance = false;
            return false;
        }
        return _trgTolerance;
    }

    public int EngageCommandRetInt(string s1)
    {
        if (string.IsNullOrEmpty(s1))
        {
            return 0;
        }
        // active context
        if (ContextCommands.Contains(s1))
        {
            _trgTolerance = true;
            return 1;
        }
        // exit context:
        if (_trgTolerance && !Commands.Contains(s1))
        {
            _trgTolerance = false;
            return 0;
        }
        if (_trgTolerance)
        {
            return 2;
        }
        return 0;
    }

    public void Disable()
    {
        // context commands are disabled till next engagement with a command
        _trgTolerance = false;
    }
}
public class AXInputWaiter
{
    private TrgTolerance _trgTolerance;

    public AXInputWaiter(int tolerance)
    {
        _trgTolerance = new TrgTolerance(tolerance);
        _trgTolerance.Reset();
    }

    public void Reset()
    {
        _trgTolerance.Reset();
    }

    public bool Wait(string s1)
    {
        if (!string.IsNullOrEmpty(s1))
        {
            _trgTolerance.Disable();
            return false;
        }
        return _trgTolerance.Trigger();
    }

    public void SetWait(int timesToWait)
    {
        _trgTolerance.SetMaxRepeats(timesToWait);
    }
}
public class LGTypeConverter
{
    public static int ConvertToInt(string v1)
    {
        string temp = RegexUtil.ExtractRegex("[-+]?[0-9]{1,13}", v1);
        if (string.IsNullOrEmpty(temp))
        {
            return 0;
        }
        int result;
        if (int.TryParse(temp, out result))
        {
            return result;
        }
        return 0;
    }

    public static double ConvertToDouble(string v1)
    {
        string temp = RegexUtil.ExtractRegex("[-+]?[0-9]*[.,][0-9]*", v1);
        if (string.IsNullOrEmpty(temp))
        {
            return 0.0;
        }
        double result;
        if (double.TryParse(temp, out result))
        {
            return result;
        }
        return 0.0;
    }

    public static float ConvertToFloat(string v1)
    {
        string temp = RegexUtil.ExtractRegex("[-+]?[0-9]*[.,][0-9]*", v1);
        if (string.IsNullOrEmpty(temp))
        {
            return 0.0f;
        }
        float result;
        if (float.TryParse(temp, out result))
        {
            return result;
        }
        return 0.0f;
    }

    public static float ConvertToFloatV2(string v1, int precision)
    {
        string temp = RegexUtil.ExtractRegex("[-+]?[0-9]*[.,][0-9]*", v1);
        if (string.IsNullOrEmpty(temp))
        {
            return 0.0f;
        }
        double value;
        if (double.TryParse(temp, out value))
        {
            double multiplier = Math.Pow(10.0, precision);
            return (float)(Math.Round(value * multiplier) / multiplier);
        }
        return 0.0f;
    }
}
public class DrawRnd
{
    private System.Collections.Generic.List<string> _currentItems = new System.Collections.Generic.List<string>();
    private System.Collections.Generic.List<string> _originalItems = new System.Collections.Generic.List<string>();
    private static readonly System.Random _rnd = new System.Random();

    public DrawRnd(params string[] values)
    {
        foreach (string value in values)
        {
            _currentItems.Add(value);
            _originalItems.Add(value);
        }
    }

    public void AddElement(string element)
    {
        _currentItems.Add(element);
        _originalItems.Add(element);
    }

    public string DrawAndRemove()
    {
        if (_currentItems.Count == 0) return string.Empty;
        int index = _rnd.Next(_currentItems.Count);
        string item = _currentItems[index];
        _currentItems.RemoveAt(index);
        return item;
    }

    public int DrawAsIntegerAndRemove()
    {
        if (_currentItems.Count == 0) return 0;
        int index = _rnd.Next(_currentItems.Count);
        string item = _currentItems[index];
        _currentItems.RemoveAt(index);
        int result;
        return System.Int32.TryParse(item, out result) ? result : 0;
    }

    public static int GetSimpleRndNum(int lim)
    {
        return _rnd.Next(0, lim + 1);
    }

    public void Reset()
    {
        _currentItems.Clear();
        _currentItems.AddRange(_originalItems);
    }

    public bool IsEmptied()
    {
        return _currentItems.Count == 0;
    }

    public string RenewableDraw()
    {
        if (IsEmptied()) Reset();
        return DrawAndRemove();
    }
}
public class DrawRndDigits
{
    private List<int> _currentItems = new List<int>();
    private List<int> _originalItems = new List<int>();
    private static readonly Random _rnd = new Random();

    public DrawRndDigits(params int[] values)
    {
        foreach (int value in values)
        {
            _currentItems.Add(value);
            _originalItems.Add(value);
        }
    }

    public void AddElement(int element)
    {
        _currentItems.Add(element);
        _originalItems.Add(element);
    }

    public int DrawAndRemove()
    {
        if (_currentItems.Count == 0) return 0;
        int index = _rnd.Next(_currentItems.Count);
        int item = _currentItems[index];
        _currentItems.RemoveAt(index);
        return item;
    }

    public static int GetSimpleRndNum(int lim)
    {
        return _rnd.Next(0, lim + 1);
    }

    public void Reset()
    {
        _currentItems.Clear();
        _currentItems.AddRange(_originalItems);
    }

    public bool IsEmptied()
    {
        return _currentItems.Count == 0;
    }

    public void ResetIfEmpty()
    {
        if (IsEmptied()) Reset();
    }

    public bool ContainsElement(int element)
    {
        return _originalItems.Contains(element);
    }

    public bool CurrentlyContainsElement(int element)
    {
        return _currentItems.Contains(element);
    }

    public void RemoveItem(int element)
    {
        _currentItems.Remove(element);
    }
}
public class AXPassword
{
    private bool _isOpen = false;
    private int _maxAttempts = 3;
    private int _loginAttempts;
    private int _code = 0;

    public AXPassword()
    {
        _loginAttempts = _maxAttempts;
    }

    public bool CodeUpdate(string ear)
    {
        if (!_isOpen)
        {
            return false;
        }
        if (ear.Contains("code"))
        {
            string temp = RegexUtil.ExtractRegex("[-+]?[0-9]{1,13}", ear);
            if (!string.IsNullOrEmpty(temp))
            {
                int codeValue;
                if (int.TryParse(temp, out codeValue))
                {
                    _code = codeValue;
                    return true;
                }
            }
        }
        return false;
    }

    public void OpenGate(string ear)
    {
        if (ear.Contains("code") && _loginAttempts > 0)
        {
            string tempCode = RegexUtil.ExtractRegex("[-+]?[0-9]{1,13}", ear);
            if (!string.IsNullOrEmpty(tempCode))
            {
                int codeX;
                if (int.TryParse(tempCode, out codeX))
                {
                    if (codeX == _code)
                    {
                        _loginAttempts = _maxAttempts;
                        _isOpen = true;
                    }
                    else
                    {
                        _loginAttempts--;
                    }
                }
            }
        }
    }

    public bool IsOpen()
    {
        return _isOpen;
    }

    public void ResetAttempts()
    {
        _loginAttempts = _maxAttempts;
    }

    public int GetLoginAttempts()
    {
        return _loginAttempts;
    }

    public void CloseGate()
    {
        _isOpen = false;
    }

    public void CloseGateV2(string ear)
    {
        if (ear.Contains("close"))
        {
            _isOpen = false;
        }
    }

    public void SetMaxAttempts(int maximum)
    {
        _maxAttempts = maximum;
    }

    public int GetCode()
    {
        return _isOpen ? _code : -1;
    }

    public void RandomizeCode(int lim, int minimumLim)
    {
        _code = DrawRnd.GetSimpleRndNum(lim) + minimumLim;
    }

    public int GetCodeEvent()
    {
        return _code;
    }
}
public class TrgTime
{
    private string _time = "null";
    private bool _alarm = true;

    public TrgTime()
    {
    }

    public void SetTime(string v1)
    {
        string processedV1 = v1;
        if (processedV1.StartsWith("0"))
        {
            processedV1 = processedV1.Substring(1);
        }
        _time = RegexUtil.ExtractRegex("[0-9]{1,2}:[0-9]{1,2}", processedV1);
    }

    public bool Alarm()
    {
        string now = TimeUtils.GetCurrentTimeStamp();
        if (_alarm)
        {
            if (now == _time)
            {
                _alarm = false;
                return true;
            }
        }
        if (now != _time)
        {
            _alarm = true;
        }
        return false;
    }
}
public class Cron
{
    private int _minutes;
    private string _timeStamp;
    private string _initialTimeStamp;
    private TrgTime _trgTime;
    private int _counter = 0;
    private int _limit;

    public Cron(string startTime, int minutes, int limit)
    {
        _minutes = minutes;
        _timeStamp = startTime;
        _initialTimeStamp = startTime;
        _trgTime = new TrgTime();
        _trgTime.SetTime(startTime);
        _limit = limit < 1 ? 1 : limit;
    }

    public void SetMinutes(int minutes)
    {
        if (minutes > -1)
        {
            _minutes = minutes;
        }
    }

    public int GetLimit()
    {
        return _limit;
    }

    public void SetLimit(int limit)
    {
        if (limit > 0)
        {
            _limit = limit;
        }
    }

    public int GetCounter()
    {
        return _counter;
    }

    public bool Trigger()
    {
        if (_counter == _limit)
        {
            _trgTime.SetTime(_initialTimeStamp);
            _counter = 0;
            return false;
        }
        if (_trgTime.Alarm())
        {
            _timeStamp = TimeUtils.GetFutureInXMin(_minutes);
            _trgTime.SetTime(_timeStamp);
            _counter++;
            return true;
        }
        return false;
    }

    public bool TriggerWithoutRenewal()
    {
        if (_counter == _limit)
        {
            _trgTime.SetTime(_initialTimeStamp);
            return false;
        }
        if (_trgTime.Alarm())
        {
            _timeStamp = TimeUtils.GetFutureInXMin(_minutes);
            _trgTime.SetTime(_timeStamp);
            _counter++;
            return true;
        }
        return false;
    }

    public void Reset()
    {
        _counter = 0;
    }

    public void SetStartTime(string t1)
    {
        _initialTimeStamp = t1;
        _timeStamp = t1;
        _trgTime.SetTime(t1);
        _counter = 0;
    }

    public void TurnOff()
    {
        _counter = _limit;
    }
}
public class AXStandBy
{
    private TimeGate _timeGate;

    public AXStandBy(int pause)
    {
        _timeGate = new TimeGate(pause);
        _timeGate.OpenGate();
    }

    public bool StandBy(string ear)
    {
        if (!string.IsNullOrEmpty(ear))
        {
            _timeGate.OpenGate();
            return false;
        }
        if (_timeGate.IsClosed())
        {
            _timeGate.OpenGate();
            return true;
        }
        return false;
    }
}
public class Cycler
{
    public int Limit;
    private int _cycler;

    public Cycler(int limit)
    {
        Limit = limit;
        _cycler = limit;
    }

    public int CycleCount()
    {
        _cycler--;
        if (_cycler < 0)
        {
            _cycler = Limit;
        }
        return _cycler;
    }

    public void Reset()
    {
        _cycler = Limit;
    }

    public void SetToZero()
    {
        _cycler = 0;
    }

    public void Sync(int n)
    {
        if (n < -1 || n > Limit)
        {
            return;
        }
        _cycler = n;
    }

    public int GetMode()
    {
        return _cycler;
    }
}
public class TimeAccumulator
{
    private TimeGate _timeGate;
    private int _accumulator = 0;

    public TimeAccumulator(int tick)
    {
        _timeGate = new TimeGate(tick);
        _timeGate.OpenGate();
    }

    public void SetTick(int tick)
    {
        _timeGate.SetPause(tick);
    }

    public int GetAccumulator()
    {
        return _accumulator;
    }

    public void Reset()
    {
        _accumulator = 0;
    }

    public void Tick()
    {
        if (_timeGate.IsClosed())
        {
            _timeGate.OpenGate();
            _accumulator++;
        }
    }

    public void DecAccumulator()
    {
        if (_accumulator > 0)
        {
            _accumulator--;
        }
    }
}
public class KeyWords
{
    private HashSet<string> _hashSet;

    public KeyWords(params string[] keywords)
    {
        _hashSet = new HashSet<string>(keywords);
    }

    public void AddKeyword(string keyword)
    {
        _hashSet.Add(keyword);
    }

    public string Extractor(string str1)
    {
        foreach (var keyword in _hashSet)
        {
            if (str1.Contains(keyword))
            {
                return keyword;
            }
        }
        return string.Empty;
    }

    public bool Excluder(string str1)
    {
        foreach (var keyword in _hashSet)
        {
            if (str1.Contains(keyword))
            {
                return true;
            }
        }
        return false;
    }

    public bool ContainsKeywords(string param)
    {
        return _hashSet.Contains(param);
    }
}
public class QuestionChecker
{
    private static readonly HashSet<string> QuestionWords = new HashSet<string> {
        "what", "who", "where", "when", "why", "how",
        "is", "are", "was", "were", "do", "does", "did",
        "can", "could", "would", "will", "shall", "should",
        "have", "has", "am", "may", "might"
    };

    public static bool IsQuestion(string inputText)
    {
        if (string.IsNullOrWhiteSpace(inputText))
        {
            return false;
        }

        string trimmed = inputText.ToLower().Trim();

        // Check for question mark
        if (trimmed.EndsWith("?"))
        {
            return true;
        }

        // Extract the first word
        int firstSpaceIndex = trimmed.IndexOf(' ');
        string firstWord;
        if (firstSpaceIndex == -1)
        {
            firstWord = trimmed;
        }
        else
        {
            firstWord = trimmed.Substring(0, firstSpaceIndex);
        }

        // Check for contractions like "who's"
        int apostropheIndex = firstWord.IndexOf('\'');
        if (apostropheIndex != -1)
        {
            firstWord = firstWord.Substring(0, apostropheIndex);
        }

        // Check if the first word is a question word
        return QuestionWords.Contains(firstWord);
    }
}
public class TrgMinute
{
    private int _hour = -1;
    private int _minute;

    public TrgMinute()
    {
        var random = new Random();
        _minute = random.Next(0, 61);
    }

    public void SetMinute(int minute)
    {
        if (minute > -1 && minute < 61)
        {
            _minute = minute;
        }
    }

    public bool Trigger()
    {
        int tempHour = TimeUtils.GetHoursAsInt();
        if (tempHour != _hour)
        {
            if (TimeUtils.GetMinutesAsInt() == _minute)
            {
                _hour = tempHour;
                return true;
            }
        }
        return false;
    }

    public void Reset()
    {
        _hour = -1;
    }
}
public class TrgEveryNMinutes
{
    private int _minutes;
    private string _timeStamp;
    private TrgTime _trgTime;

    public TrgEveryNMinutes(string startTime, int minutes)
    {
        _minutes = minutes;
        _timeStamp = startTime;
        _trgTime = new TrgTime();
        _trgTime.SetTime(startTime);
    }

    public void SetMinutes(int minutes)
    {
        if (minutes > -1)
        {
            _minutes = minutes;
        }
    }

    public bool Trigger()
    {
        if (_trgTime.Alarm())
        {
            _timeStamp = TimeUtils.GetFutureInXMin(_minutes);
            _trgTime.SetTime(_timeStamp);
            return true;
        }
        return false;
    }

    public void Reset()
    {
        _timeStamp = TimeUtils.GetCurrentTimeStamp();
    }
}
public class OncePerDayGateV0
{
    private int _lastYday = -1;
    private bool _triggeredToday = false;

    public OncePerDayGateV0()
    {
    }

    public bool Check(bool eventHappened)
    {
        // Fast integer day-of-year check
        int yday = DateTime.Now.DayOfYear;

        // New day → reset
        if (yday != _lastYday)
        {
            _lastYday = yday;
            _triggeredToday = false;
        }

        // If event happened and we haven't triggered today
        if (eventHappened && !_triggeredToday)
        {
            _triggeredToday = true;
            return true;
        }

        return false;
    }
}
public class EveningGate
{
    // ret true once at hour per each 24 hours
    public int Hour;
    private bool _triggeredToday = false;
    private DateTime? _currentDay = null;

    public EveningGate(int hour = 19)
    {
        Hour = hour;
    }

    public bool Trigger()
    {
        DateTime now = DateTime.Now;
        DateTime today = now.Date;

        if (_currentDay != today)
        {
            _currentDay = today;
            _triggeredToday = false;
        }

        if (now.Hour == Hour && !_triggeredToday)
        {
            _triggeredToday = true;
            return true;
        }

        return false;
    }
}
public class SimilarityScorer
{
    // Utility class for intent similarity scoring.

    public static int Similarity(string a, string b)
    {
        // Intent similarity scoring.
        // Returns integer between 0 and 100.
        // 0 = completely different. 100 = identical.

        // Calculate the similarity ratio (port of python's difflib SequenceMatcher.ratio())
        double weakRatio = Ratio(a, b);

        // Multiply by 100 and convert to integer
        int result = (int)(weakRatio * 100);

        // Clamp the value to the range 0-100
        return Math.Max(0, Math.Min(100, result));
    }

    private static double Ratio(string a, string b)
    {
        // ratio = 2 * matching characters / total characters
        int total = a.Length + b.Length;
        if (total == 0)
        {
            return 1.0;
        }
        int matches = CountMatches(a, 0, a.Length, b, 0, b.Length);
        return 2.0 * matches / total;
    }

    private static int CountMatches(string a, int aLo, int aHi, string b, int bLo, int bHi)
    {
        // find the longest common block, then recurse on the pieces left and right of it
        if (aLo >= aHi || bLo >= bHi)
        {
            return 0;
        }

        int bestI = aLo;
        int bestJ = bLo;
        int bestSize = 0;
        int width = bHi - bLo;
        int[] previous = new int[width + 1];

        for (int i = aLo; i < aHi; i++)
        {
            int[] current = new int[width + 1];
            for (int j = bLo; j < bHi; j++)
            {
                if (a[i] == b[j])
                {
                    int k = previous[j - bLo] + 1;
                    current[j - bLo + 1] = k;
                    if (k > bestSize)
                    {
                        bestSize = k;
                        bestI = i - k + 1;
                        bestJ = j - k + 1;
                    }
                }
            }
            previous = current;
        }

        if (bestSize == 0)
        {
            return 0;
        }

        return bestSize
            + CountMatches(a, aLo, bestI, b, bLo, bestJ)
            + CountMatches(a, bestI + bestSize, aHi, b, bestJ + bestSize, bHi);
    }
}
public class TrueSprinkler
{
    // Fires `count` times per day, at random minutes within [hour1:00, hour2:59].
    //
    // Each day's minutes are pre-rolled (_slots) and consumed one by one
    // as Check() is called — so a given minute only triggers once, even if
    // Check() is called multiple times within that minute's window on a fast loop.

    public int Count;
    public int Hour1;
    public int Hour2;
    private DateTime? _day = null;                      // date the current _slots belong to
    private HashSet<int> _slots = new HashSet<int>();   // remaining trigger minutes (minute-of-day) for today
    private static readonly Random _rnd = new Random();

    public TrueSprinkler(int count, int hour1, int hour2)
    {
        Count = Math.Max(0, count);                     // never negative
        Hour1 = Math.Max(0, Math.Min(23, hour1));       // clamp to valid hour range
        Hour2 = Math.Max(Hour1, Math.Min(23, hour2));   // clamp + ensure hour2 >= hour1
    }

    public void Roll(int fromMin = 0)
    {
        // Pick `count` random minutes (minute-of-day) inside [hour1:00, hour2:59],
        // excluding anything before `fromMin`.
        //
        // `fromMin` matters on startup mid-window: if the program starts at,
        // say, 14:30, we don't want to roll minutes at 14:00-14:29 that already
        // passed and will never fire. On a normal day rollover we pass 0,
        // since the whole window is still ahead.
        int start = Math.Max(Hour1 * 60, fromMin);      // window start, pulled forward if we're starting late
        int end = (Hour2 + 1) * 60;                     // window end, exclusive (end of hour2)

        int n = Math.Max(0, Math.Min(Count, end - start)); // can't sample more slots than exist in the window

        var pool = new List<int>();
        for (int i = start; i < end; i++)
        {
            pool.Add(i);
        }

        _slots = new HashSet<int>();
        for (int i = 0; i < n; i++)
        {
            int index = _rnd.Next(pool.Count);
            _slots.Add(pool[index]);
            pool.RemoveAt(index);
        }
    }

    public bool Check(DateTime? now = null)
    {
        // Call this periodically (e.g. once a minute). Returns true exactly once
        // per rolled minute, if `now` falls on one.
        DateTime current = now ?? DateTime.Now;
        int m = current.Hour * 60 + current.Minute;     // current minute-of-day
        DateTime today = current.Date;

        if (_day != today)                              // crossed into a new day (or first-ever call)
        {
            bool firstRun = _day == null;
            _day = today;
            // First run: skip minutes already passed today (avoid firing for the past).
            // Normal day rollover: reroll the full window, nothing's passed yet.
            Roll(firstRun ? m : 0);
        }

        if (_slots.Contains(m))
        {
            _slots.Remove(m);                           // consume so it only fires once
            return true;
        }
        return false;
    }
}
public class DailyEngager
{
    // span:  minutes an engagement stays "true" once triggered
    // times: how many times per day it can be engaged
    //
    // Poll(trigger) is the per-cycle call: trigger=true spends a credit
    // (free if a window is already open), then returns whether the window
    // is open. A lapsed window never renews itself, only a new trigger
    // does. The `times` counter resets when the calendar day changes.

    public int Span;
    public int Times;
    private int _count = 0;
    private DateTime _day;
    private DateTime? _activeUntil = null;

    public DailyEngager(int span, int times)
    {
        Span = Math.Max(0, span);
        Times = Math.Max(0, times);
        _day = DateTime.Now.Date;
    }

    private void RollDayIfNeeded()
    {
        DateTime today = DateTime.Now.Date;
        if (today != _day)
        {
            _day = today;
            _count = 0;
            _activeUntil = null;
        }
    }

    public bool Engage()
    {
        // Explicit credit spend. Don't call this every cycle, use Poll().
        RollDayIfNeeded();
        DateTime now = DateTime.Now;

        if (_activeUntil != null && now < _activeUntil.Value)
        {
            return true;
        }

        if (_count < Times)
        {
            _count++;
            _activeUntil = now.AddMinutes(Span);
            return true;
        }

        _activeUntil = null;
        return false;
    }

    public bool Poll(bool trigger = false)
    {
        // Safe per-cycle call. Only a trigger can consume a credit.
        if (trigger)
        {
            Engage();
        }
        return IsActive;
    }

    public void Stop()
    {
        _activeUntil = null;
    }

    public bool IsActive
    {
        get
        {
            // Peek at current state without consuming a use or re-engaging.
            RollDayIfNeeded();
            return _activeUntil != null && DateTime.Now < _activeUntil.Value;
        }
    }

    public int RemainingToday
    {
        get
        {
            RollDayIfNeeded();
            return Times - _count;
        }
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                     SPECIAL SKILLS DEPENDENCIES                        ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region DEPENDENCIES

public class TimedMessages
{
    private Dictionary<string, string> _messages = new Dictionary<string, string>();
    private string _lastMsg = "nothing";
    private bool _msg = false;

    public TimedMessages()
    {
    }

    public void AddMsg(string ear)
    {
        string tempMsg = RegexUtil.ExtractRegex("(?<=remind me to).*?(?=at)", ear);
        if (!string.IsNullOrEmpty(tempMsg))
        {
            string timeStamp = RegexUtil.ExtractRegex("[0-9]{1,2}:[0-9]{1,2}", ear);
            if (!string.IsNullOrEmpty(timeStamp))
            {
                _messages[timeStamp] = tempMsg;
            }
        }
    }

    public void AddMsgV2(string timeStamp, string msg)
    {
        _messages[timeStamp] = msg;
    }

    public void SprinkleMsg(string msg, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            _messages[GenerateRandomTimestamp()] = msg;
        }
    }

    public static string GenerateRandomTimestamp()
    {
        var random = new Random();
        int minutes = random.Next(0, 60);
        string m = minutes.ToString("00");
        int hours = random.Next(0, 12);
        return $"{hours}:{m}";
    }

    public void Clear()
    {
        _messages.Clear();
    }

    public void Tick()
    {
        string now = TimeUtils.GetCurrentTimeStamp();
        if (_messages.ContainsKey(now))
        {
            string message = _messages[now];
            if (_lastMsg != message)
            {
                _lastMsg = message;
                _msg = true;
            }
        }
    }

    public string GetLastMsg()
    {
        _msg = false;
        return _lastMsg;
    }

    public bool GetMsg()
    {
        return _msg;
    }
}
public class AXLearnability
{
    private bool _algSent = false;
    public HashSet<string> Defcons = new HashSet<string>();
    public HashSet<string> Defcon5 = new HashSet<string>();
    public HashSet<string> Goals = new HashSet<string>();
    private TrgTolerance _trgTolerance;

    public AXLearnability(int tolerance)
    {
        _trgTolerance = new TrgTolerance(tolerance);
        _trgTolerance.Reset();
    }

    public void PendAlg()
    {
        _algSent = true;
        _trgTolerance.Trigger();
    }

    public void PendAlgWithoutConfirmation()
    {
        _algSent = true;
    }

    public bool MutateAlg(string input1)
    {
        if (!_algSent)
        {
            return false;
        }
        if (Goals.Contains(input1))
        {
            _trgTolerance.Reset();
            _algSent = false;
            return false;
        }
        if (Defcon5.Contains(input1))
        {
            _trgTolerance.Reset();
            _algSent = false;
            return true;
        }
        if (Defcons.Contains(input1))
        {
            _algSent = false;
            bool mutate = !_trgTolerance.Trigger();
            if (mutate)
            {
                _trgTolerance.Reset();
            }
            return mutate;
        }
        return false;
    }

    public void ResetTolerance()
    {
        _trgTolerance.Reset();
    }
}
public class AlgorithmV2
{
    private int _priority;
    private Algorithm _algorithm;

    public AlgorithmV2(int priority, Algorithm algorithm)
    {
        _priority = priority;
        _algorithm = algorithm;
    }

    public int GetPriority()
    {
        return _priority;
    }

    public void SetPriority(int priority)
    {
        _priority = priority;
    }

    public Algorithm GetAlgorithm()
    {
        return _algorithm;
    }

    public void SetAlgorithm(Algorithm algorithm)
    {
        _algorithm = algorithm;
    }
}
public class SkillHubAlgDispenser
{
    // super class to output an algorithm out of a selection of skills
    //
    // engage the hub with dispenseAlg and return the value to outAlg attribute
    // of the containing skill (which houses the skill hub)
    // this module enables using a selection of 1 skill for triggers instead of having the triggers engage on multible skill
    // the methode is ideal for learnability and behavioral modifications
    // use a learnability auxiliary module as a condition to run an active skill shuffle or change methode
    // (rndAlg , cycleAlg)
    // moods can be used for specific cases to change behavior of the AGI, for example low energy state
    // for that use (moodAlg)

    private List<Skill> _skills = new List<Skill>();
    private int _activeSkill = 0;
    private Neuron _tempNeuron = new Neuron();
    private Kokoro _kokoro;

    public SkillHubAlgDispenser(params Skill[] skillsParams)
    {
        _kokoro = new Kokoro(new AbsDictionaryDB());
        for (int i = 0; i < skillsParams.Length; i++)
        {
            skillsParams[i].SetKokoro(_kokoro);
            _skills.Add(skillsParams[i]);
        }
    }

    public void SetKokoro(Kokoro kokoro)
    {
        _kokoro = kokoro;
        foreach (var skill in _skills)
        {
            skill.SetKokoro(kokoro);
        }
    }

    // builder pattern
    public SkillHubAlgDispenser AddSkill(Skill skill)
    {
        skill.SetKokoro(_kokoro);
        _skills.Add(skill);
        return this;
    }

    // returns Algorithm? (or None)
    // return value to outAlg param of (external) summoner DiskillV2
    public AlgorithmV2? DispenseAlgorithm(string ear, string skin, string eye)
    {
        _skills[_activeSkill].Input(ear, skin, eye);
        _skills[_activeSkill].Output(_tempNeuron);
        for (int i = 1; i <= 5; i++)
        {
            var temp = _tempNeuron.GetAlg(i);
            if (temp != null)
            {
                return new AlgorithmV2(i, temp);
            }
        }
        return null;
    }

    public void RandomizeActiveSkill()
    {
        var random = new Random();
        _activeSkill = random.Next(0, _skills.Count);
    }

    // mood integer represents active skill
    // different mood = different behavior
    public void SetActiveSkillWithMood(int mood)
    {
        if (-1 < mood && mood < _skills.Count)
        {
            _activeSkill = mood;
        }
    }

    // changes active skill
    // I recommend this method be triggered with a Learnability or SpiderSense object
    public void CycleActiveSkill()
    {
        _activeSkill++;
        if (_activeSkill == _skills.Count)
        {
            _activeSkill = 0;
        }
    }

    public int GetSize()
    {
        return _skills.Count;
    }

    public Skill ActiveSkillRef()
    {
        return _skills[_activeSkill];
    }
}
public class UniqueRandomGenerator
{
    private readonly int _n1;
    private readonly List<int> _numbers;
    private List<int> _remainingNumbers = new List<int>();

    public UniqueRandomGenerator(int n1)
    {
        _n1 = n1;
        _numbers = new List<int>();
        for (int i = 0; i < n1; i++)
        {
            _numbers.Add(i);
        }
        Reset();
    }

    public void Reset()
    {
        _remainingNumbers = new List<int>(_numbers);
        Shuffle(_remainingNumbers);
    }

    public int GetUniqueRandom()
    {
        if (_remainingNumbers.Count == 0)
        {
            Reset();
        }
        int lastIndex = _remainingNumbers.Count - 1;
        int result = _remainingNumbers[lastIndex];
        _remainingNumbers.RemoveAt(lastIndex);
        return result;
    }

    private static void Shuffle(List<int> list)
    {
        var random = new Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            int value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}
public class UniqueResponder
{
    // simple random response dispenser
    private List<string> _responses = new List<string>();
    private UniqueRandomGenerator _uniqueRandomGenerator;

    public UniqueResponder(params string[] replies)
    {
        if (replies.Length > 0)
        {
            foreach (var response in replies)
            {
                _responses.Add(response);
            }
            _uniqueRandomGenerator = new UniqueRandomGenerator(_responses.Count);
        }
        else
        {
            _uniqueRandomGenerator = new UniqueRandomGenerator(0);
        }
    }

    public string GetAResponse()
    {
        if (_responses.Count == 0)
        {
            return string.Empty;
        }
        return _responses[_uniqueRandomGenerator.GetUniqueRandom()];
    }

    public bool ResponsesContainsStr(string item)
    {
        return _responses.Contains(item);
    }

    public bool StrContainsResponse(string item)
    {
        foreach (var response in _responses)
        {
            if (string.IsNullOrEmpty(response))
            {
                continue;
            }
            if (item.Contains(response))
            {
                return true;
            }
        }
        return false;
    }

    public void AddResponse(string s1)
    {
        if (!_responses.Contains(s1))
        {
            _responses.Add(s1);
            _uniqueRandomGenerator = new UniqueRandomGenerator(_responses.Count);
        }
    }
}
public class AXSkillBundle
{
    private List<Skill> _skills = new List<Skill>();
    private Neuron _tempNeuron;
    private Kokoro _kokoro;

    public AXSkillBundle(params Skill[] skillsParams)
    {
        _skills = new List<Skill>();
        _tempNeuron = new Neuron();
        _kokoro = new Kokoro(new AbsDictionaryDB());

        foreach (var skill in skillsParams)
        {
            skill.SetKokoro(_kokoro);
            _skills.Add(skill);
        }
    }

    public void SetKokoro(Kokoro kokoro)
    {
        _kokoro = kokoro;
        foreach (var skill in _skills)
        {
            skill.SetKokoro(kokoro);
        }
    }

    // Builder pattern
    public AXSkillBundle AddSkill(Skill skill)
    {
        skill.SetKokoro(_kokoro);
        _skills.Add(skill);
        return this;
    }

    public AlgorithmV2? DispenseAlgorithm(string ear, string skin, string eye)
    {
        foreach (var skill in _skills)
        {
            skill.Input(ear, skin, eye);
            skill.Output(_tempNeuron);
            for (int j = 1; j <= 5; j++)
            {
                var temp = _tempNeuron.GetAlg(j);
                if (temp != null)
                {
                    return new AlgorithmV2(j, temp);
                }
            }
        }
        return null;
    }

    public int GetSize()
    {
        return _skills.Count;
    }
}
public class AXGamification
{
    // this auxiliary module can add fun to tasks, skills, and abilities simply by
    // tracking their usage, and maximum use count.
    private int _counter = 0;
    private int _max = 0;

    public AXGamification()
    {
    }

    public int GetCounter()
    {
        return _counter;
    }

    public int GetMax()
    {
        return _max;
    }

    public void ResetCount()
    {
        _counter = 0;
    }

    public void ResetAll()
    {
        _counter = 0;
        _max = 0;
    }

    public void Increment()
    {
        _counter++;
        if (_counter > _max)
        {
            _max = _counter;
        }
    }

    public void IncrementBy(int n)
    {
        _counter += n;
        if (_counter > _max)
        {
            _max = _counter;
        }
    }

    // game grind points used for rewards
    // consumables, items or upgrades this makes games fun
    public bool Reward(int cost)
    {
        if (cost < _counter)
        {
            _counter -= cost;
            return true;
        }
        return false;
    }

    public bool Surplus(int cost)
    {
        return cost < _counter;
    }
}
public class Responder
{
    // simple random response dispenser
    private List<string> _responses = new List<string>();

    public Responder(params string[] replies)
    {
        foreach (var response in replies)
        {
            _responses.Add(response);
        }
    }

    public string GetAResponse()
    {
        if (_responses.Count == 0)
        {
            return string.Empty;
        }
        var random = new Random();
        return _responses[random.Next(0, _responses.Count)];
    }

    public bool ResponsesContainsStr(string item)
    {
        return _responses.Contains(item);
    }

    public bool StrContainsResponse(string item)
    {
        foreach (var response in _responses)
        {
            if (string.IsNullOrEmpty(response))
            {
                continue;
            }
            if (item.Contains(response))
            {
                return true;
            }
        }
        return false;
    }

    public void AddResponse(string s1)
    {
        _responses.Add(s1);
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                        OUTPUT MANAGEMENT                               ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region OUTPUT MANAGEMENT

public class LimUniqueResponder
{
    private List<string> _responses = new List<string>();
    private readonly int _lim;
    private UniqueRandomGenerator _uniqueRandomGenerator;

    public LimUniqueResponder(int lim)
    {
        _lim = lim;
        _uniqueRandomGenerator = new UniqueRandomGenerator(0);
    }

    public string GetAResponse()
    {
        if (_responses.Count == 0)
        {
            return string.Empty;
        }
        return _responses[_uniqueRandomGenerator.GetUniqueRandom()];
    }

    public bool ResponsesContainsStr(string item)
    {
        return _responses.Contains(item);
    }

    public bool StrContainsResponse(string item)
    {
        return _responses.Any(response =>
            !string.IsNullOrEmpty(response) && item.Contains(response));
    }

    public void AddResponse(string s1)
    {
        int index = _responses.IndexOf(s1);
        if (index >= 0)
        {
            _responses.RemoveAt(index);
            _responses.Add(s1);
            return;
        }

        if (_responses.Count > _lim - 1)
        {
            _responses.RemoveAt(0);
        }
        else
        {
            _uniqueRandomGenerator = new UniqueRandomGenerator(_responses.Count + 1);
        }
        _responses.Add(s1);
    }

    public void AddResponses(params string[] replies)
    {
        foreach (var value in replies)
        {
            AddResponse(value);
        }
    }

    public string GetSavableStr()
    {
        return string.Join("_", _responses);
    }

    public string GetLastItem()
    {
        if (_responses.Count == 0)
        {
            return string.Empty;
        }
        return _responses[_responses.Count - 1];
    }

    public LimUniqueResponder Clone()
    {
        var clonedResponder = new LimUniqueResponder(_lim);
        clonedResponder._responses = new List<string>(_responses);
        clonedResponder._uniqueRandomGenerator = new UniqueRandomGenerator(_responses.Count);
        return clonedResponder;
    }
}

public class WeightedResponder
{
    private List<string> responses;
    private readonly int lim;

    public WeightedResponder(int lim)
    {
        responses = new List<string>();
        this.lim = lim;
    }

    public string GetAResponse()
    {
        int size = responses.Count;
        if (size == 0) return "";

        int totalWeight = 0;
        int[] weights = new int[size];
        for (int i = 0; i < size; i++)
        {
            weights[i] = i + 1;
            totalWeight += weights[i];
        }

        Random rnd = new Random();
        int pick = rnd.Next(totalWeight);

        int cumulative = 0;
        for (int i = 0; i < size; i++)
        {
            cumulative += weights[i];
            if (pick < cumulative)
                return responses[i];
        }

        return responses[size - 1];
    }

    public bool ResponsesContainsStr(string item)
    {
        return responses.Contains(item);
    }

    public bool StrContainsResponse(string item)
    {
        foreach (string response in responses)
        {
            if (string.IsNullOrEmpty(response)) continue;
            if (item.Contains(response)) return true;
        }
        return false;
    }

    public void AddResponse(string s1)
    {
        if (responses.Contains(s1))
        {
            responses.Remove(s1);
            responses.Add(s1);
            return;
        }
        if (responses.Count > lim - 1)
        {
            responses.RemoveAt(0);
        }
        responses.Add(s1);
    }

    public void AddResponses(params string[] replies)
    {
        foreach (string value in replies)
        {
            AddResponse(value);
        }
    }

    public string GetSavableStr()
    {
        return string.Join("_", responses);
    }

    public string GetLastItem()
    {
        if (responses.Count == 0) return "";
        return responses[responses.Count - 1];
    }

    public WeightedResponder CloneObj()
    {
        WeightedResponder clonedResponder = new WeightedResponder(this.lim);
        clonedResponder.responses = new List<string>(this.responses);
        return clonedResponder;
    }
}

public class PercentDripper
{
    private int _limit;

    public PercentDripper()
    {
        _limit = 35;
    }

    public void SetLimit(int limit)
    {
        _limit = limit;
    }

    public bool Drip()
    {
        return DrawRnd.GetSimpleRndNum(100) < _limit;
    }

    public bool DripPlus(int plus)
    {
        return DrawRnd.GetSimpleRndNum(100) < _limit + plus;
    }
}
public class AXTimeContextResponder
{
    // Output reply based on the part of day as context
    private readonly Responder _morning = new Responder();
    private readonly Responder _afternoon = new Responder();
    private readonly Responder _evening = new Responder();
    private readonly Responder _night = new Responder();
    private readonly Dictionary<string, Responder> _responders;

    public AXTimeContextResponder()
    {
        _responders = new Dictionary<string, Responder>
        {
            { "morning", _morning },
            { "afternoon", _afternoon },
            { "evening", _evening },
            { "night", _night }
        };
    }

    public string Respond()
    {
        string partOfDay = TimeUtils.PartOfDay();
        if (_responders.ContainsKey(partOfDay))
        {
            return _responders[partOfDay].GetAResponse();
        }
        return string.Empty;
    }
}
public class Magic8Ball
{
    private Responder _questions;
    private Responder _answers;

    public Magic8Ball()
    {
        _questions = new Responder("will i", "can i expect", "should i", "is it a good idea",
                                   "will it be a good idea for me to", "is it possible", "future hold",
                                   "will there be");
        _answers = new Responder();

        // Affirmative answers
        _answers.AddResponse("It is certain");
        _answers.AddResponse("It is decidedly so");
        _answers.AddResponse("Without a doubt");
        _answers.AddResponse("Yes definitely");
        _answers.AddResponse("You may rely on it");
        _answers.AddResponse("As I see it, yes");
        _answers.AddResponse("Most likely");
        _answers.AddResponse("Outlook good");
        _answers.AddResponse("Yes");
        _answers.AddResponse("Signs point to yes");

        // Non-Committal answers
        _answers.AddResponse("Reply hazy, try again");
        _answers.AddResponse("Ask again later");
        _answers.AddResponse("Better not tell you now");
        _answers.AddResponse("Cannot predict now");
        _answers.AddResponse("Concentrate and ask again");

        // Negative answers
        _answers.AddResponse("Don't count on it");
        _answers.AddResponse("My reply is no");
        _answers.AddResponse("My sources say no");
        _answers.AddResponse("Outlook not so good");
        _answers.AddResponse("Very doubtful");
    }

    public void SetQuestions(Responder q)
    {
        _questions = q;
    }

    public void SetAnswers(Responder answers)
    {
        _answers = answers;
    }

    public Responder GetQuestions()
    {
        return _questions;
    }

    public Responder GetAnswers()
    {
        return _answers;
    }

    public bool Engage(string ear)
    {
        if (string.IsNullOrEmpty(ear))
        {
            return false;
        }
        return _questions.StrContainsResponse(ear);
    }

    public string Reply()
    {
        return _answers.GetAResponse();
    }
}
public class Responder1Word
{
    private UniqueItemSizeLimitedPriorityQueue _queue;

    public Responder1Word()
    {
        _queue = new UniqueItemSizeLimitedPriorityQueue(5);
        _queue.Insert("chi");
        _queue.Insert("gaga");
        _queue.Insert("gugu");
        _queue.Insert("baby");
    }

    public void Listen(string ear)
    {
        if (!(ear.Contains(" ") || string.IsNullOrEmpty(ear)))
        {
            _queue.Insert(ear);
        }
    }

    public string GetAResponse()
    {
        return _queue.GetRandomElement();
    }

    public bool Contains(string ear)
    {
        return _queue.Contains(ear);
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                         STATE MANAGEMENT                               ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region STATE MANAGEMENT

public class ButtonEngager
{
    // detect if a button was pressed
    // this class disables physical button engagement while it remains being pressed

    private bool _previousState = false;

    public ButtonEngager()
    {
    }

    public bool Engage(bool buttonState)
    {
        // send true for pressed state
        if (_previousState != buttonState)
        {
            _previousState = buttonState;
            if (buttonState)
            {
                return true;
            }
        }
        return false;
    }
}
public class Differ
{
    private int _powerLevel = 90;
    private int _difference = 0;

    public Differ()
    {
    }

    public int GetPowerLevel()
    {
        return _powerLevel;
    }

    public int GetPowerLevelDifference()
    {
        return _difference;
    }

    public void ClearPowerLevelDifference()
    {
        _difference = 0;
    }

    public void SamplePowerLevel(int pl)
    {
        // pl is the current power level
        _difference = pl - _powerLevel;
        _powerLevel = pl;
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                         LEARNABILITY                                   ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region LEARNABILITY

public class SpiderSense
{
    private bool _spiderSense = false;
    private UniqueItemSizeLimitedPriorityQueue _events;
    private UniqueItemSizeLimitedPriorityQueue _alerts;
    private string _previous = "null";

    public SpiderSense(int lim)
    {
        _events = new UniqueItemSizeLimitedPriorityQueue(lim);
        _alerts = new UniqueItemSizeLimitedPriorityQueue(lim);
    }

    public SpiderSense AddEvent(string event1)
    {
        // builder pattern
        _events.Insert(event1);
        return this;
    }

    /*
     * input param  can be run through an input filter prior to this function
     *  weather related data (sky state) only for example for weather events predictions
     *
     * side note:
     *  use separate spider sense for data learned by hear say in contrast to actual experience
     *  as well as lies (false predictions)
     */

    public void Learn(string in1)
    {
        if (string.IsNullOrEmpty(in1))
        {
            return;
        }
        // simple prediction of an event from the events que :
        if (_alerts.Contains(in1))
        {
            _spiderSense = true;
            return;
        }
        // event has occured, remember what lead to it
        if (_events.Contains(in1))
        {
            _alerts.Insert(_previous);
            return;
        }
        // nothing happend
        _previous = in1;
    }

    public bool GetSpiderSense()
    {
        // spider sense is tingling? event predicted?
        bool temp = _spiderSense;
        _spiderSense = false;
        return temp;
    }

    public List<string> GetAlertsShallowCopy()
    {
        // return shallow copy of alerts list
        return _events.GetAsList();
    }

    public List<string> GetAlertsClone()
    {
        // return deep copy of alerts list
        return _alerts.GetAsList();
    }

    public void ClearAlerts()
    {
        /*
         * this can for example prevent war, because say once a month or a year you stop
         *  being on alert against a rival
         */
        _alerts.Clear();
    }

    public bool EventTriggered(string in1)
    {
        return _events.Contains(in1);
    }
}
public class Strategy
{
    private readonly UniqueResponder _allStrategies;
    private readonly int _strategiesLimit;
    private UniqueItemSizeLimitedPriorityQueue _activeStrategy;

    public Strategy(UniqueResponder allStrategies, int strategiesLimit)
    {
        _allStrategies = allStrategies;
        _strategiesLimit = strategiesLimit;
        _activeStrategy = new UniqueItemSizeLimitedPriorityQueue(strategiesLimit);

        // Initialize active strategies
        for (int i = 0; i < strategiesLimit; i++)
        {
            _activeStrategy.Insert(_allStrategies.GetAResponse());
        }
    }

    public void EvolveStrategies()
    {
        for (int i = 0; i < _strategiesLimit; i++)
        {
            _activeStrategy.Insert(_allStrategies.GetAResponse());
        }
    }

    public string GetStrategy()
    {
        return _activeStrategy.GetRandomElement();
    }
}
public class Notes
{
    private List<string> _log = new List<string>();
    private int _index = 0;

    public Notes()
    {
    }

    public void Add(string s1)
    {
        _log.Add(s1);
    }

    public void Clear()
    {
        _log.Clear();
    }

    public string GetNote()
    {
        if (_log.Count == 0)
        {
            return "zero notes";
        }
        return _log[_index];
    }

    public string GetNextNote()
    {
        if (_log.Count == 0)
        {
            return "zero notes";
        }
        _index++;
        if (_index == _log.Count)
        {
            _index = 0;
        }
        return _log[_index];
    }
}
public class Catche
{
    private readonly int _limit;
    private UniqueItemSizeLimitedPriorityQueue _keys;
    public Dictionary<string, string> Dictionary = new Dictionary<string, string>();

    public Catche(int size)
    {
        _limit = size;
        _keys = new UniqueItemSizeLimitedPriorityQueue(size);
    }

    public void Insert(string key, string value)
    {
        // update
        if (Dictionary.ContainsKey(key))
        {
            Dictionary[key] = value;
            return;
        }
        // insert:
        if (_keys.Size() == _limit)
        {
            string temp = _keys.Peek();
            Dictionary.Remove(temp);
        }
        _keys.Insert(key);
        Dictionary[key] = value;
    }

    public void Clear()
    {
        _keys.Clear();
        Dictionary.Clear();
    }

    public string Read(string key)
    {
        if (Dictionary.ContainsKey(key))
        {
            return Dictionary[key];
        }
        return "null";
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                            MISCELLANEOUS                               ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region MISC

public class AXKeyValuePair
{
    public string Key;
    public string Value;

    public AXKeyValuePair(string key = "", string value = "")
    {
        Key = key;
        Value = value;
    }

    public string GetKey()
    {
        return Key;
    }

    public void SetKey(string key)
    {
        Key = key;
    }

    public string GetValue()
    {
        return Value;
    }

    public void SetValue(string value)
    {
        Value = value;
    }

    public override string ToString()
    {
        return $"{Key};{Value}";
    }
}
public class CombinatoricalUtils
{
    private List<string> _result = new List<string>();

    public CombinatoricalUtils()
    {
    }

    private void GeneratePermutationsRecursive(List<List<string>> lists, ref List<string> result, int depth, string current)
    {
        // this function has a private modifier
        if (depth == lists.Count)
        {
            result.Add(current);
            return;
        }
        for (int i = 0; i < lists[depth].Count; i++)
        {
            GeneratePermutationsRecursive(lists, ref result, depth + 1, current + lists[depth][i]);
        }
    }

    public void GeneratePermutations(List<List<string>> lists)
    {
        // generate all permutations between all string lists in lists, which is a list of lists of strings
        _result = new List<string>();
        GeneratePermutationsRecursive(lists, ref _result, 0, string.Empty);
    }

    public void GeneratePermutationsV2(params string[][] lists)
    {
        // this is the varargs version of this function
        // example method call: cu.generatePermutations(l1,l2)
        var tempLists = new List<List<string>>();
        for (int i = 0; i < lists.Length; i++)
        {
            tempLists.Add(new List<string>(lists[i]));
        }
        _result = new List<string>();
        GeneratePermutationsRecursive(tempLists, ref _result, 0, string.Empty);
    }
}
public class AXNightRider
{
    private int _mode = 0;
    private int _position = 0;
    private int _limit = 0;
    private int _direction = 1;

    public AXNightRider(int limit)
    {
        if (limit > 0)
        {
            _limit = limit;
        }
    }

    public void SetLimit(int limit)
    {
        // number of LEDs
        _limit = limit;
    }

    public void SetMode(int mode)
    {
        // room for more modes to be added
        if (mode > -1 && mode < 10)
        {
            _mode = mode;
        }
    }

    public int GetPosition()
    {
        switch (_mode)
        {
            case 0:
                Mode0();
                break;
        }
        return _position;
    }

    private void Mode0()
    {
        // classic night rider display
        _position += _direction;
        if (_direction < 1)
        {
            if (_position < 1)
            {
                _position = 0;
                _direction = 1;
            }
        }
        else
        {
            if (_position > _limit - 1)
            {
                _position = _limit;
                _direction = -1;
            }
        }
    }
}

#endregion
// ╔════════════════════════════════════════════════════════════════════════╗
// ║                            UNDER USE                                   ║
// ╚════════════════════════════════════════════════════════════════════════╝
#region underuse

public class DeepCopier
{
    public static List<string> CopyList(List<string> original)
    {
        var deepCopy = new List<string>();
        foreach (var item in original)
        {
            deepCopy.Add(item);
        }
        return deepCopy;
    }

    public static List<int> CopyListOfInts(List<int> original)
    {
        var deepCopy = new List<int>();
        foreach (var item in original)
        {
            deepCopy.Add(item);
        }
        return deepCopy;
    }
}

// the PlayGround cls is not a core class but very useful
public enum EnumTimes
{
    DATE,
    DAY,
    YEAR,
    HOUR,
    MINUTES,
    SECONDS
}
public class EmoDetectorCurious : Responder
{
    public EmoDetectorCurious() : base("why", "where", "when", "how", "who", "which", "whose", "what")
    {
    }

    public bool IsCurious(string item)
    {
        return StrContainsResponse(item);
    }
}
public class EmoDetectorHappy : Responder
{
    public EmoDetectorHappy() : base("good", "awesome", "great", "happy")
    {
    }

    public bool IsHappy(string item)
    {
        return StrContainsResponse(item);
    }
}
public class EmoDetectorStressed : Responder
{
    public EmoDetectorStressed() : base("ouch", "help", "dough")
    {
    }

    public bool IsStressed(string item)
    {
        return StrContainsResponse(item);
    }
}
public class Map
{
    private Dictionary<string, string> _pointDescription = new Dictionary<string, string>();
    private Dictionary<string, string> _descriptionPoint = new Dictionary<string, string>();
    private LGPointInt _currentPosition = new LGPointInt(0, 0);

    public Map()
    {
    }

    public void Reset()
    {
        // sleep location is considered (0,0) location
        _currentPosition.Reset();
    }

    public void MoveBy(int x, int y)
    {
        // shift current position
        _currentPosition.Shift(x, y);
    }

    public void MoveTo(string location)
    {
        // use this when the AI is returning home
        if (_descriptionPoint.ContainsKey(location))
        {
            string value = _descriptionPoint[location];
            LGPointInt p1 = RegexUtil.PointRegex(value);
            _currentPosition.X = p1.X;
            _currentPosition.Y = p1.Y;
        }
    }

    public void Write(string description)
    {
        // location name or item description will be
        // saved on the map on the current point position
        string pointStr = _currentPosition.ToString();
        _pointDescription[pointStr] = description;
        _descriptionPoint[description] = pointStr;
    }

    public string Read()
    {
        // read place description
        string temp = _currentPosition.ToString();
        if (!_pointDescription.ContainsKey(temp))
        {
            return "null";
        }
        return _pointDescription[temp];
    }

    public string ReadPoint(LGPointInt p1)
    {
        // used for predition of upcoming locations
        // returns: what is the location name at point
        string temp = p1.ToString();
        if (!_pointDescription.ContainsKey(temp))
        {
            return "null";
        }
        return _pointDescription[temp];
    }

    public string LocationCoordinate(string description)
    {
        // get location coordinate
        if (!_descriptionPoint.ContainsKey(description))
        {
            return "null";
        }
        return _descriptionPoint[description];
    }
}
public class OutputDripper : Cycler
{
    // drips true once every limit times
    public OutputDripper(int limit) : base(limit)
    {
        // set limit to 1 for on off effect
    }

    public bool Drip()
    {
        return CycleCount() == 0;
    }

    public void SetLimit(int lim)
    {
        Limit = lim;
    }
}

// getOrDefault (function): C# has no free functions, so it is housed in AXStrOrDefault
public static class AXStrOrDefault
{
    public static string GetOrDefault(string str1, string default1)
    {
        return str1 == "" ? default1 : str1;
    }
}
public class DBAntiGlitch
{
    // prevents database hacks with livingrimoire naming convensions
    public static bool StartsWithTrigger(string s)
    {
        string lower = s.ToLower();
        return lower.StartsWith("ah", StringComparison.Ordinal)
            || lower.StartsWith("di", StringComparison.Ordinal)
            || lower.StartsWith("da", StringComparison.Ordinal);
    }
}
public class Sarcophagus
{
    private HashSet<string> _shieldedItems = new HashSet<string>();

    public Sarcophagus()
    {
        // Initialize the sarcophagus with an empty set of shielded items.
    }

    public HashSet<string> ShieldedItems
    {
        // Return a copy of the shielded items set (read-only access).
        get
        {
            return new HashSet<string>(_shieldedItems);
        }
    }

    public bool Shield(string inputStr)
    {
        // Returns true if the input string contains any item from the shielded set.
        foreach (var item in _shieldedItems)
        {
            if (inputStr.Contains(item))
            {
                return true;
            }
        }
        return false;
    }

    public void AddItem(string item)
    {
        _shieldedItems.Add(item);
    }

    public bool AddItemViaRegex(string item)
    {
        string pattern = "do not say (\\w+)";
        var match = Regex.Match(item, pattern, RegexOptions.IgnoreCase);
        if (match.Success)
        {
            string actualWord = match.Groups[1].Value;
            _shieldedItems.Add(actualWord);
            return true;
        }
        return false;
    }

    public void ClearItems()
    {
        // Clear all items from the shielded set.
        _shieldedItems.Clear();
    }
}

#endregion