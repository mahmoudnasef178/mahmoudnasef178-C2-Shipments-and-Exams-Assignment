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
            string examDate = Console.ReadLine()!.Trim();

            Console.Write("Exam time in Germany (HH:mm): ");
            string examTime = Console.ReadLine()!.Trim();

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

        // Task 10 - Convert exam times to UTC

        DateTime examStartUtc =
            TimeZoneInfo.ConvertTimeToUtc(examStartGermany, germanyTimeZone);

        DateTime examEndUtc = examStartUtc.AddMinutes(duration);

        DateTime examEndGermany =
            TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyTimeZone);

        DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
        DateTime loginClosesUtc = examStartUtc.AddMinutes(15);

        // Task 18 - Initialize candidate statistics

        int candidateCount;

        while (true)
        {
            Console.Write("Number of candidates: ");

            if (int.TryParse(Console.ReadLine(), out candidateCount)
                && candidateCount > 0)
                break;

            Console.WriteLine("Invalid number of candidates.");
        }

        StringBuilder candidatesBuilder = new StringBuilder();

        int acceptedCount = 0;
        int rejectedCount = 0;
        int passedCount = 0;
        int failedCount = 0;
        int invalidSubmissionCount = 0;

        decimal totalScore = 0;
        decimal highestScore = 0;
        int scoredCandidatesCount = 0;

        // Task 17 - Initialize certificate counter

        int certificateCounter = 1;

        for (int candidateNumber = 1;
             candidateNumber <= candidateCount;
             candidateNumber++)
        {
            string candidateStatus = "";

            // Task 12 - Get and clean the candidate name

            string candidateName;

            while (true)
            {
                Console.Write("Candidate name: ");
                string enteredName = Console.ReadLine()!.Trim();

                bool isValidName = true;
                bool inWord = false;
                int wordCount = 0;

                StringBuilder nameBuilder = new StringBuilder();

                foreach (char character in enteredName)
                {
                    if (char.IsLetter(character))
                    {
                        if (!inWord)
                        {
                            wordCount++;
                            nameBuilder.Append(char.ToUpperInvariant(character));
                        }
                        else
                        {
                            nameBuilder.Append(char.ToLowerInvariant(character));
                        }

                        inWord = true;
                    }
                    else if (character == ' ')
                    {
                        if (inWord)
                        {
                            nameBuilder.Append(' ');
                            inWord = false;
                        }
                    }
                    else
                    {
                        isValidName = false;
                        break;
                    }
                }

                if (!isValidName || wordCount < 2)
                {
                    Console.WriteLine(
                        "Invalid name. Enter first and last name, letters only.");
                    continue;
                }

                candidateName = nameBuilder.ToString();
                break;
            }

            // Task 12 - Get the candidate location

            int location;

            while (true)
            {
                Console.Write("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");

                if (int.TryParse(Console.ReadLine(), out location)
                    && location >= 1 && location <= 4)
                    break;

                Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
            }

            // Task 12 - Select the candidate time zone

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

            // Task 12 - Convert exam times to the candidate's local time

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

            // Task 12 - Display candidate details and local exam times

            Console.WriteLine($"Candidate         : {candidateName}");
            Console.WriteLine($"Local exam start  : {candidateStart:yyyy-MM-dd HH:mm zzz}");
            Console.WriteLine($"Local exam end    : {candidateEnd:yyyy-MM-dd HH:mm zzz}");

            // Task 13 - Get candidate login time

            DateTime candidateLoginLocal;

            while (true)
            {
                Console.Write("Local login time (yyyy-MM-dd HH:mm): ");
                string loginInput = Console.ReadLine()!.Trim();

                if (!DateTime.TryParseExact(
                        loginInput,
                        "yyyy-MM-dd HH:mm",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out candidateLoginLocal))
                {
                    Console.WriteLine("Invalid date or time.");
                    continue;
                }

                candidateLoginLocal = DateTime.SpecifyKind(
                    candidateLoginLocal, DateTimeKind.Unspecified);

                if (candidateTimeZone.IsInvalidTime(candidateLoginLocal))
                {
                    Console.WriteLine("This time does not exist. Enter another time.");
                    continue;
                }

                if (candidateTimeZone.IsAmbiguousTime(candidateLoginLocal))
                {
                    Console.WriteLine("This time happens twice. Enter another time.");
                    continue;
                }

                break;
            }

            // Task 13 - Convert candidate login time to UTC

            DateTime candidateLoginUtc =
                TimeZoneInfo.ConvertTimeToUtc(
                    candidateLoginLocal, candidateTimeZone);

            // Task 13 - Check candidate login status

            bool isLoginAccepted = false;

            if (candidateLoginUtc < loginOpensUtc)
            {
                Console.WriteLine("Rejected: too early");
                candidateStatus = "Rejected: too early";
            }
            else if (candidateLoginUtc < examStartUtc)
            {
                Console.WriteLine("Accepted, wait 20 minutes");
                Console.WriteLine($"Available exam time: {duration} minutes");
                isLoginAccepted = true;
            }
            else if (candidateLoginUtc == examStartUtc)
            {
                Console.WriteLine("Accepted on time");
                Console.WriteLine($"Available exam time: {duration} minutes");
                isLoginAccepted = true;
            }
            else if (candidateLoginUtc <= loginClosesUtc
                     && candidateLoginUtc <= examEndUtc)
            {
                int lateMinutes = (int)(
                    candidateLoginUtc - examStartUtc).TotalMinutes;

                Console.WriteLine($"Accepted late by {lateMinutes} minutes");

                int availableMinutes = (int)(
                    (examEndUtc - candidateLoginUtc).TotalMinutes);

                Console.WriteLine($"Available exam time: {availableMinutes} minutes");
                isLoginAccepted = true;
            }
            else
            {
                Console.WriteLine("Rejected: too late");
                candidateStatus = "Rejected: too late";
            }

            if (isLoginAccepted)
                acceptedCount++;
            else
                rejectedCount++;

            // Task 14 - Check submission time and validate answers

            if (isLoginAccepted)
            {
                DateTime candidateSubmissionLocal;

                while (true)
                {
                    Console.Write("Local submission time (yyyy-MM-dd HH:mm): ");
                    string submissionInput = Console.ReadLine()!.Trim();

                    if (!DateTime.TryParseExact(
                            submissionInput,
                            "yyyy-MM-dd HH:mm",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out candidateSubmissionLocal))
                    {
                        Console.WriteLine("Invalid date or time.");
                        continue;
                    }

                    candidateSubmissionLocal = DateTime.SpecifyKind(
                        candidateSubmissionLocal, DateTimeKind.Unspecified);

                    if (candidateTimeZone.IsInvalidTime(candidateSubmissionLocal))
                    {
                        Console.WriteLine("This time does not exist. Enter another time.");
                        continue;
                    }

                    if (candidateTimeZone.IsAmbiguousTime(candidateSubmissionLocal))
                    {
                        Console.WriteLine("This time happens twice. Enter another time.");
                        continue;
                    }

                    break;
                }

                // Task 14 - Convert submission time to UTC

                DateTime candidateSubmissionUtc =
                    TimeZoneInfo.ConvertTimeToUtc(
                        candidateSubmissionLocal, candidateTimeZone);

                DateTime candidateActualStartUtc =
                    candidateLoginUtc > examStartUtc
                        ? candidateLoginUtc
                        : examStartUtc;

                if (candidateSubmissionUtc < candidateActualStartUtc
                    || candidateSubmissionUtc > examEndUtc)
                {
                    Console.WriteLine(
                        "Submission rejected: outside the allowed time");

                    candidateStatus = "Invalid submission";
                    invalidSubmissionCount++;
                }
                else
                {
                    // Task 14 - Get and validate candidate answers

                    string candidateAnswers;

                    while (true)
                    {
                        Console.Write("Answers (A-D, - for blank): ");
                        candidateAnswers = Console.ReadLine()!
                            .Replace(" ", "")
                            .ToUpperInvariant();

                        bool isValidAnswers = true;

                        foreach (char answer in candidateAnswers)
                        {
                            if ((answer < 'A' || answer > 'D') && answer != '-')
                            {
                                isValidAnswers = false;
                                break;
                            }
                        }

                        if (!isValidAnswers
                            || candidateAnswers.Length != answerKey.Length)
                        {
                            Console.WriteLine(
                                "Invalid answers. Use A to D, or - for a blank.");
                            continue;
                        }

                        break;
                    }

                    // Task 15 - Mark answers and calculate score

                    int correctAnswers = 0;

                    StringBuilder markingBuilder = new StringBuilder();

                    for (int i = 0; i < answerKey.Length; i++)
                    {
                        if (candidateAnswers[i] == '-')
                        {
                            markingBuilder.Append('-');
                        }
                        else if (candidateAnswers[i] == answerKey[i])
                        {
                            markingBuilder.Append('+');
                            correctAnswers++;
                        }
                        else
                        {
                            markingBuilder.Append('x');
                        }
                    }

                    string marking = markingBuilder.ToString();

                    decimal score =
                        (decimal)correctAnswers / answerKey.Length * 100;

                    string grade;

                    if (score >= 90)
                        grade = "Excellent";
                    else if (score >= 80)
                        grade = "Very Good";
                    else if (score >= 70)
                        grade = "Good";
                    else if (score >= 60)
                        grade = "Pass";
                    else
                        grade = "Fail";

                    // Task 18 - Update score statistics

                    if (score >= 60)
                        passedCount++;
                    else
                        failedCount++;

                    totalScore += score;

                    if (scoredCandidatesCount == 0 || score > highestScore)
                        highestScore = score;

                    scoredCandidatesCount++;

                    // Task 16 - Build and print exam result

                    string candidateLocation = location switch
                    {
                        1 => "Germany",
                        2 => "Egypt",
                        3 => "UAE",
                        4 => "New York",
                        _ => ""
                    };

                    int usedMinutes = (int)(
                        candidateSubmissionUtc - candidateActualStartUtc).TotalMinutes;

                    StringBuilder resultBuilder = new StringBuilder();

                    resultBuilder.AppendLine("========================================");
                    resultBuilder.AppendLine("                EXAM RESULT");
                    resultBuilder.AppendLine("========================================");

                    resultBuilder.Append("Candidate".PadRight(15)).Append(": ")
                        .AppendLine(candidateName);

                    resultBuilder.Append("Exam".PadRight(15)).Append(": ")
                        .AppendLine(examTitle);

                    resultBuilder.Append("Location".PadRight(15)).Append(": ")
                        .AppendLine(candidateLocation);

                    resultBuilder.Append("Used time".PadRight(15)).Append(": ")
                        .Append(usedMinutes).AppendLine(" minutes");

                    resultBuilder.Append("Answer key".PadRight(15)).Append(": ")
                        .AppendLine(answerKey);

                    resultBuilder.Append("Your answers".PadRight(15)).Append(": ")
                        .AppendLine(candidateAnswers);

                    resultBuilder.Append("Marking".PadRight(15)).Append(": ")
                        .AppendLine(marking);

                    resultBuilder.Append("Correct".PadRight(15)).Append(": ")
                        .Append(correctAnswers).Append(" of ")
                        .AppendLine(answerKey.Length.ToString());

                    resultBuilder.Append("Score".PadRight(15)).Append(": ")
                        .Append(score.ToString("F2"))
                        .AppendLine("%");

                    resultBuilder.Append("Grade".PadRight(15)).Append(": ")
                        .AppendLine(grade);

                    resultBuilder.AppendLine("========================================");

                    Console.WriteLine(resultBuilder.ToString());

                    candidateStatus = $"{grade} {score:F2}%";

                    // Task 17 - Generate certificate for successful candidates

                    if (score >= 60)
                    {
                        DateTime certificateDate =
                            TimeZoneInfo.ConvertTimeFromUtc(
                                candidateSubmissionUtc, germanyTimeZone);

                        DateTime certificateExpiryDate =
                            certificateDate.AddYears(2);

                        int lastSpaceIndex = candidateName.LastIndexOf(' ');

                        string initials =
                            $"{candidateName[0]}{candidateName[lastSpaceIndex + 1]}";

                        string certificateNumber =
                            $"CERT-{certificateDate:yyyyMMdd}-{initials}-{certificateCounter.ToString("D4")}";

                        StringBuilder certificateBuilder = new StringBuilder();

                        certificateBuilder.AppendLine("Certificate {NUMBER}");
                        certificateBuilder.AppendLine(
                            "This certifies that {NAME} passed {EXAM}");
                        certificateBuilder.Append(
                            "with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");

                        certificateBuilder.Replace(
                            "{NUMBER}", certificateNumber);

                        certificateBuilder.Replace(
                            "{NAME}", candidateName);

                        certificateBuilder.Replace(
                            "{EXAM}", examTitle);

                        certificateBuilder.Replace(
                            "{GRADE}", grade);

                        certificateBuilder.Replace(
                            "{DATE}", certificateDate.ToString("yyyy-MM-dd"));

                        certificateBuilder.Replace(
                            "{EXPIRY}", certificateExpiryDate.ToString("yyyy-MM-dd"));

                        Console.WriteLine();
                        Console.WriteLine(certificateBuilder.ToString());

                        certificateCounter++;
                    }
                }
            }

            // Task 18 - Add one line for every candidate

            string candidateLocationForList = location switch
            {
                1 => "Germany",
                2 => "Egypt",
                3 => "UAE",
                4 => "New York",
                _ => ""
            };

            candidatesBuilder.Append(candidateNumber)
                .Append(". ")
                .Append(candidateName)
                .Append(" | ")
                .Append(candidateLocationForList)
                .Append(" | ")
                .AppendLine(candidateStatus);
        }

        // Task 18 - Print candidates list and statistics

        candidatesBuilder.Insert(
            0, $"CANDIDATES TODAY: {candidateCount}{Environment.NewLine}");

        Console.WriteLine();
        Console.WriteLine(candidatesBuilder.ToString());

        Console.WriteLine($"{"Accepted".PadRight(26)}: {acceptedCount}");
        Console.WriteLine($"{"Rejected".PadRight(26)}: {rejectedCount}");
        Console.WriteLine($"{"Passed".PadRight(26)}: {passedCount}");
        Console.WriteLine($"{"Failed".PadRight(26)}: {failedCount}");
        Console.WriteLine($"{"Invalid submission".PadRight(26)}: {invalidSubmissionCount}");

        if (scoredCandidatesCount > 0)
        {
            decimal averageScore = totalScore / scoredCandidatesCount;

            Console.WriteLine(
                $"{"Average score".PadRight(26)}: {averageScore:F2}%");

            Console.WriteLine(
                $"{"Highest score".PadRight(26)}: {highestScore:F2}%");
        }
        else
        {
            Console.WriteLine($"{"Average score".PadRight(26)}: N/A");
            Console.WriteLine($"{"Highest score".PadRight(26)}: N/A");
        }
    }
}