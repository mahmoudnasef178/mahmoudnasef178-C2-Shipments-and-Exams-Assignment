using System;
using System.Globalization;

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


        DateTime examStartUtc =
            TimeZoneInfo.ConvertTimeToUtc(examStartGermany, germanyTimeZone);

        DateTime examEndUtc = examStartUtc.AddMinutes(duration);

        DateTime examEndGermany =
            TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyTimeZone);

        DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
        DateTime loginClosesUtc = examStartUtc.AddMinutes(15);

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
    }
}