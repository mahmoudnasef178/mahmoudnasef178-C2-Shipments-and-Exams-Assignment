using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        string examTitle;

        while (true)
        {
            Console.Write("Exam title: ");
            examTitle = Console.ReadLine()!.Trim();

            if (!string.IsNullOrWhiteSpace(examTitle))
                break;

            Console.WriteLine("Title cannot be empty.");
        }

        TimeZoneInfo germanyTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

        DateTime examStartGermany;

        while (true)
        {
            Console.Write("Exam date in Germany (yyyy-MM-dd): ");
            string examDate = Console.ReadLine()!;

            Console.Write("Exam time in Germany (HH:mm): ");
            string examTime = Console.ReadLine()!;

            if (!DateTime.TryParseExact(
                    examDate + " " + examTime,
                    "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out examStartGermany))
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            examStartGermany = DateTime.SpecifyKind(
                examStartGermany, DateTimeKind.Unspecified);

            if (germanyTimeZone.IsInvalidTime(examStartGermany))
            {
                Console.WriteLine("This time does not exist. Enter another time.");
                continue;
            }

            if (germanyTimeZone.IsAmbiguousTime(examStartGermany))
            {
                Console.WriteLine("This time happens twice. Enter another time.");
                continue;
            }

            break;
        }

        int duration;

        while (true)
        {
            Console.Write("Duration in minutes (1-480): ");

            if (int.TryParse(Console.ReadLine(), out duration)
                && duration >= 1 && duration <= 480)
                break;

            Console.WriteLine("Invalid duration.");
        }

        string answerKey;

        while (true)
        {
            Console.Write("Answer key: ");
            answerKey = Console.ReadLine()!.Replace(" ", "").ToUpperInvariant();

            bool isValid = answerKey.Length > 0;

            foreach (char answer in answerKey)
            {
                if (answer < 'A' || answer > 'D')
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid)
                break;

            Console.WriteLine("Invalid answer key. Use the letters A to D only.");
        }

        // Convert exam times to UTC
        DateTime examStartUtc =
            TimeZoneInfo.ConvertTimeToUtc(examStartGermany, germanyTimeZone);

        DateTime examEndUtc = examStartUtc.AddMinutes(duration);

        DateTime examEndGermany =
            TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyTimeZone);

        DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
        DateTime loginClosesUtc = examStartUtc.AddMinutes(15);

        // Get and clean the candidate name
        string candidateName;

        while (true)
        {
            Console.Write("Candidate name: ");
            string enteredName = Console.ReadLine()!.Trim();

            bool isValidName = true;

            foreach (char character in enteredName)
            {
                if (!char.IsLetter(character) && character != ' ')
                {
                    isValidName = false;
                    break;
                }
            }

            string[] nameParts = enteredName.Split(
                ' ', StringSplitOptions.RemoveEmptyEntries);

            if (!isValidName || nameParts.Length < 2)
            {
                Console.WriteLine("Invalid name. Enter first and last name, letters only.");
                continue;
            }

            StringBuilder nameBuilder = new StringBuilder();

            foreach (string word in nameParts)
            {
                if (nameBuilder.Length > 0)
                    nameBuilder.Append(' ');

                nameBuilder.Append(char.ToUpperInvariant(word[0]));
                nameBuilder.Append(word.Substring(1).ToLowerInvariant());
            }

            candidateName = nameBuilder.ToString();
            break;
        }

        // Get the candidate location
        int location;

        while (true)
        {
            Console.Write("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");

            if (int.TryParse(Console.ReadLine(), out location)
                && location >= 1 && location <= 4)
                break;

            Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
        }

        // Select the candidate time zone
        string timeZoneId = location switch
        {
            1 => "Europe/Berlin",
            2 => "Africa/Cairo",
            3 => "Asia/Dubai",
            4 => "America/New_York",
            _ => ""
        };

        TimeZoneInfo candidateTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

        // Convert exam times to the candidate's local time
        DateTimeOffset candidateStart = TimeZoneInfo.ConvertTime(
            new DateTimeOffset(examStartUtc, TimeSpan.Zero),
            candidateTimeZone);

        DateTimeOffset candidateEnd = TimeZoneInfo.ConvertTime(
            new DateTimeOffset(examEndUtc, TimeSpan.Zero),
            candidateTimeZone);

        Console.WriteLine();
        Console.WriteLine($"Exam              : {examTitle}");
        Console.WriteLine(
            $"Germany           : {examStartGermany:yyyy-MM-dd HH:mm} to {examEndGermany:yyyy-MM-dd HH:mm}");
        Console.WriteLine(
            $"UTC               : {examStartUtc:yyyy-MM-dd HH:mm} to {examEndUtc:yyyy-MM-dd HH:mm}");
        Console.WriteLine(
            $"Login opens       : {loginOpensUtc:yyyy-MM-dd HH:mm} UTC");
        Console.WriteLine(
            $"Login closes      : {loginClosesUtc:yyyy-MM-dd HH:mm} UTC");

        // Display candidate details and local exam times
        Console.WriteLine($"Candidate         : {candidateName}");
        Console.WriteLine($"Local exam start  : {candidateStart:yyyy-MM-dd HH:mm zzz}");
        Console.WriteLine($"Local exam end    : {candidateEnd:yyyy-MM-dd HH:mm zzz}");
    }
}