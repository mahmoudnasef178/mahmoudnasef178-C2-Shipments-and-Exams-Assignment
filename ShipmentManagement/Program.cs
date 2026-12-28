using System;
using System.Text;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Task 09 - End of Day Summary

        StringBuilder shipmentList = new StringBuilder();

        int shipmentCount = 0;
        int scheduledCount = 0;
        int inTransitCount = 0;
        int overdueCount = 0;
        int deliveredOnTimeCount = 0;
        int deliveredLateCount = 0;
        int deliveredCount = 0;

        TimeSpan totalTripTime = TimeSpan.Zero;


        bool processAnotherShipment;

        do
        {
            // Task 01 - Shipment Reference

            string reference = "";
            bool isValid = false;

            while (!isValid)
            {
                Console.Write("Shipment Reference: ");

                string? input = Console.ReadLine();

                if (input != null)
                {
                    reference = input.Trim().ToUpper();
                }

                isValid = reference.Length == 7 &&
                          reference.StartsWith("SH-");

                if (isValid)
                {
                    for (int i = 3; i < reference.Length; i++)
                    {
                        if (reference[i] < '0' || reference[i] > '9')
                        {
                            isValid = false;
                            break;
                        }
                    }
                }

                if (!isValid)
                {
                    Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
                }
            }

            // Task 02 - Customer Name

            string customerName = "";
            isValid = false;

            while (!isValid)
            {
                Console.Write("Customer Name: ");

                string? input = Console.ReadLine();

                if (input != null)
                {
                    input = input.Trim();
                }

                StringBuilder cleanName = new StringBuilder();
                bool isNewWord = true;
                isValid = input != null && input.Length > 0;

                if (isValid)
                {
                    foreach (char character in input!)
                    {
                        if (char.IsLetter(character))
                        {
                            if (isNewWord)
                            {
                                cleanName.Append(char.ToUpper(character));
                            }
                            else
                            {
                                cleanName.Append(char.ToLower(character));
                            }

                            isNewWord = false;
                        }
                        else if (character == ' ')
                        {
                            if (!isNewWord)
                            {
                                cleanName.Append(' ');
                            }

                            isNewWord = true;
                        }
                        else
                        {
                            isValid = false;
                            break;
                        }
                    }
                }

                if (isValid)
                {
                    customerName = cleanName.ToString();
                }
                else
                {
                    Console.WriteLine("Invalid name. Use letters and spaces only.");
                }
            }

            // Task 03 - Origin, Destination and Category

            string origin = "";
            isValid = false;

            while (!isValid)
            {
                Console.Write("Origin: ");

                string? input = Console.ReadLine();

                if (input != null)
                {
                    input = input.Trim().ToLower();
                }

                if (input == "berlin")
                {
                    origin = "Berlin";
                    isValid = true;
                }
                else if (input == "cairo")
                {
                    origin = "Cairo";
                    isValid = true;
                }
                else if (input == "dubai")
                {
                    origin = "Dubai";
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
                }
            }

            string destination = "";
            isValid = false;

            while (!isValid)
            {
                Console.Write("Destination: ");

                string? input = Console.ReadLine();

                if (input != null)
                {
                    input = input.Trim().ToLower();
                }

                if (input == "berlin")
                {
                    destination = "Berlin";
                    isValid = true;
                }
                else if (input == "cairo")
                {
                    destination = "Cairo";
                    isValid = true;
                }
                else if (input == "dubai")
                {
                    destination = "Dubai";
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
                }

                if (isValid && destination == origin)
                {
                    Console.WriteLine("Destination must be different from origin.");
                    isValid = false;
                }
            }

            string category = "";
            isValid = false;

            while (!isValid)
            {
                Console.Write("Category: ");

                string? input = Console.ReadLine();

                if (input != null)
                {
                    input = input.Trim().ToLower();
                }

                if (input == "express")
                {
                    category = "Express";
                    isValid = true;
                }
                else if (input == "standard")
                {
                    category = "Standard";
                    isValid = true;
                }
                else if (input == "heavy cargo")
                {
                    category = "Heavy Cargo";
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Unknown category.");
                }
            }

            // Task 04 - Registration Date and Time

            string timeZoneId = "";

            if (origin == "Berlin")
            {
                timeZoneId = "Europe/Berlin";
            }
            else if (origin == "Cairo")
            {
                timeZoneId = "Africa/Cairo";
            }
            else if (origin == "Dubai")
            {
                timeZoneId = "Asia/Dubai";
            }

            TimeZoneInfo timeZone =
                TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            DateTime registrationDateTime = DateTime.MinValue;
            isValid = false;

            while (!isValid)
            {
                Console.Write("Registration date (yyyy-MM-dd): ");
                string? dateInput = Console.ReadLine();

                Console.Write("Registration time (HH:mm): ");
                string? timeInput = Console.ReadLine();

                if (dateInput != null)
                {
                    dateInput = dateInput.Trim();
                }

                if (timeInput != null)
                {
                    timeInput = timeInput.Trim();
                }

                bool validDate = DateTime.TryParseExact(
                    dateInput,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime registrationDate);

                bool validTime = DateTime.TryParseExact(
                    timeInput,
                    "HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime registrationTime);

                if (!validDate || !validTime)
                {
                    Console.WriteLine("Invalid date or time.");
                    continue;
                }

                DateTime localDateTime =
                    registrationDate.Date.Add(registrationTime.TimeOfDay);

                if (timeZone.IsInvalidTime(localDateTime))
                {
                    Console.WriteLine("This time does not exist. Enter another time.");
                    continue;
                }

                if (timeZone.IsAmbiguousTime(localDateTime))
                {
                    Console.WriteLine("This time happens twice. Enter another time.");
                    continue;
                }

                registrationDateTime = localDateTime;
                isValid = true;
            }

            // Task 05 - Dispatch Time Calculation

            TimeSpan openingTime = TimeSpan.Zero;
            TimeSpan cutoffTime = TimeSpan.Zero;

            if (origin == "Berlin")
            {
                openingTime = new TimeSpan(8, 0, 0);
                cutoffTime = new TimeSpan(15, 0, 0);
            }
            else if (origin == "Cairo")
            {
                openingTime = new TimeSpan(9, 0, 0);
                cutoffTime = new TimeSpan(14, 0, 0);
            }
            else if (origin == "Dubai")
            {
                openingTime = new TimeSpan(8, 0, 0);
                cutoffTime = new TimeSpan(16, 0, 0);
            }

            bool isWorkingDay = false;

            if (origin == "Berlin")
            {
                isWorkingDay =
                    registrationDateTime.DayOfWeek != DayOfWeek.Saturday &&
                    registrationDateTime.DayOfWeek != DayOfWeek.Sunday;
            }
            else if (origin == "Cairo")
            {
                isWorkingDay =
                    registrationDateTime.DayOfWeek != DayOfWeek.Friday &&
                    registrationDateTime.DayOfWeek != DayOfWeek.Saturday;
            }
            else if (origin == "Dubai")
            {
                isWorkingDay =
                    registrationDateTime.DayOfWeek != DayOfWeek.Sunday;
            }

            DateTime dispatchDateTime = registrationDateTime;

            if (!isWorkingDay ||
                registrationDateTime.TimeOfDay > cutoffTime)
            {
                DateTime nextDate = registrationDateTime.Date.AddDays(1);
                bool foundWorkingDay = false;

                while (!foundWorkingDay)
                {
                    if (origin == "Berlin")
                    {
                        foundWorkingDay =
                            nextDate.DayOfWeek != DayOfWeek.Saturday &&
                            nextDate.DayOfWeek != DayOfWeek.Sunday;
                    }
                    else if (origin == "Cairo")
                    {
                        foundWorkingDay =
                            nextDate.DayOfWeek != DayOfWeek.Friday &&
                            nextDate.DayOfWeek != DayOfWeek.Saturday;
                    }
                    else if (origin == "Dubai")
                    {
                        foundWorkingDay =
                            nextDate.DayOfWeek != DayOfWeek.Sunday;
                    }

                    if (foundWorkingDay)
                    {
                        dispatchDateTime = nextDate.Add(openingTime);
                    }
                    else
                    {
                        nextDate = nextDate.AddDays(1);
                    }
                }
            }
            else if (registrationDateTime.TimeOfDay < openingTime)
            {
                dispatchDateTime =
                    registrationDateTime.Date.Add(openingTime);
            }

            // Destination Time Zone

            string destinationTimeZoneId = "";

            if (destination == "Berlin")
            {
                destinationTimeZoneId = "Europe/Berlin";
            }
            else if (destination == "Cairo")
            {
                destinationTimeZoneId = "Africa/Cairo";
            }
            else if (destination == "Dubai")
            {
                destinationTimeZoneId = "Asia/Dubai";
            }

            TimeZoneInfo destinationTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById(destinationTimeZoneId);

            // Convert Dispatch Time

            DateTime dispatchUtc =
                TimeZoneInfo.ConvertTimeToUtc(dispatchDateTime, timeZone);

            DateTime destinationDispatchDateTime =
                TimeZoneInfo.ConvertTimeFromUtc(dispatchUtc, destinationTimeZone);

            Console.WriteLine();
            Console.WriteLine("Dispatch Time (Origin): " + dispatchDateTime);
            Console.WriteLine("Dispatch Time (UTC): " + dispatchUtc);
            Console.WriteLine("Dispatch Time (Destination): " + destinationDispatchDateTime);

            // Task 06 - Delivery Deadline Calculation

            TimeSpan closingTime = TimeSpan.Zero;

            if (destination == "Berlin")
            {
                closingTime = new TimeSpan(17, 0, 0);
            }
            else if (destination == "Cairo")
            {
                closingTime = new TimeSpan(16, 0, 0);
            }
            else if (destination == "Dubai")
            {
                closingTime = new TimeSpan(18, 0, 0);
            }

            int deliveryDays = 0;

            if (category == "Express")
            {
                deliveryDays = 1;
            }
            else if (category == "Standard")
            {
                deliveryDays = 3;
            }
            else if (category == "Heavy Cargo")
            {
                deliveryDays = 5;
            }

            DateTime deadlineDate = destinationDispatchDateTime.Date;
            int countedDays = 0;

            while (countedDays < deliveryDays)
            {
                deadlineDate = deadlineDate.AddDays(1);

                bool destinationWorkingDay = false;

                if (destination == "Berlin")
                {
                    destinationWorkingDay =
                        deadlineDate.DayOfWeek != DayOfWeek.Saturday &&
                        deadlineDate.DayOfWeek != DayOfWeek.Sunday;
                }
                else if (destination == "Cairo")
                {
                    destinationWorkingDay =
                        deadlineDate.DayOfWeek != DayOfWeek.Friday &&
                        deadlineDate.DayOfWeek != DayOfWeek.Saturday;
                }
                else if (destination == "Dubai")
                {
                    destinationWorkingDay =
                        deadlineDate.DayOfWeek != DayOfWeek.Sunday;
                }

                if (destinationWorkingDay)
                {
                    countedDays++;
                }
            }

            DateTime deadlineDateTime = deadlineDate.Add(closingTime);

            Console.WriteLine("Deadline (Destination): " + deadlineDateTime);

            // Task 07 - Shipment Tracking

            bool isDelivered = false;
            isValid = false;

            while (!isValid)
            {
                Console.Write("Was the shipment delivered? (Yes/No): ");

                string? input = Console.ReadLine();

                if (input != null)
                {
                    input = input.Trim().ToLower();
                }

                if (input == "yes")
                {
                    isDelivered = true;
                    isValid = true;
                }
                else if (input == "no")
                {
                    isDelivered = false;
                    isValid = true;
                }
            }

            DateTime deliveryDateTime = DateTime.MinValue;
            DateTime deliveryUtc = DateTime.MinValue;

            int tripDays = 0;
            int tripHours = 0;
            int tripMinutes = 0;

            string status = "";

            DateTime currentUtc =
                new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

            if (isDelivered)
            {
                isValid = false;

                while (!isValid)
                {
                    Console.Write("Delivery date (yyyy-MM-dd): ");
                    string? dateInput = Console.ReadLine();

                    Console.Write("Delivery time (HH:mm): ");
                    string? timeInput = Console.ReadLine();

                    if (dateInput != null)
                    {
                        dateInput = dateInput.Trim();
                    }

                    if (timeInput != null)
                    {
                        timeInput = timeInput.Trim();
                    }

                    bool validDate = DateTime.TryParseExact(
                        dateInput,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime deliveryDate);

                    bool validTime = DateTime.TryParseExact(
                        timeInput,
                        "HH:mm",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime deliveryTime);

                    if (!validDate || !validTime)
                    {
                        Console.WriteLine("Invalid date or time.");
                        continue;
                    }

                    DateTime localDeliveryDateTime =
                        deliveryDate.Date.Add(deliveryTime.TimeOfDay);

                    if (destinationTimeZone.IsInvalidTime(localDeliveryDateTime) ||
                        destinationTimeZone.IsAmbiguousTime(localDeliveryDateTime))
                    {
                        Console.WriteLine("Invalid date or time.");
                        continue;
                    }

                    DateTime convertedDeliveryUtc =
                        TimeZoneInfo.ConvertTimeToUtc(
                            localDeliveryDateTime,
                            destinationTimeZone);

                    if (convertedDeliveryUtc < dispatchUtc ||
                        convertedDeliveryUtc > currentUtc)
                    {
                        Console.WriteLine("Delivery time is not possible.");
                        continue;
                    }

                    deliveryDateTime = localDeliveryDateTime;
                    deliveryUtc = convertedDeliveryUtc;
                    isValid = true;
                }

                TimeSpan tripTime = deliveryUtc - dispatchUtc;

                tripDays = (int)tripTime.TotalDays;
                tripHours = tripTime.Hours;
                tripMinutes = tripTime.Minutes;

                DateTime deadlineUtc =
                    TimeZoneInfo.ConvertTimeToUtc(
                        deadlineDateTime,
                        destinationTimeZone);

                if (deliveryUtc <= deadlineUtc)
                {
                    status = "Delivered on Time";
                }
                else
                {
                    status = "Delivered Late";
                }
            }
            else
            {
                DateTime deadlineUtc =
                    TimeZoneInfo.ConvertTimeToUtc(
                        deadlineDateTime,
                        destinationTimeZone);

                if (dispatchUtc > currentUtc)
                {
                    status = "Scheduled";
                }
                else if (currentUtc <= deadlineUtc)
                {
                    status = "In Transit";
                }
                else
                {
                    status = "Overdue";
                }
            }

            Console.WriteLine("Status: " + status);

            // Task 08 - Shipment Report

            StringBuilder report = new StringBuilder();

            report.AppendLine("========================================");
            report.AppendLine("             SHIPMENT REPORT");
            report.AppendLine("========================================");

            report.AppendLine("Reference".PadRight(17) + ": " + reference);
            report.AppendLine("Customer".PadRight(17) + ": " + customerName);
            report.AppendLine("Route".PadRight(17) + ": " + origin + " to " + destination);
            report.AppendLine("Category".PadRight(17) + ": " + category);

            report.AppendLine(
                "Registered".PadRight(17) + ": " +
                registrationDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                " (" + origin + ")");

            report.AppendLine(
                "Dispatch".PadRight(17) + ": " +
                dispatchDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                " (" + origin + ")");

            report.AppendLine(
                "Dispatch UTC".PadRight(17) + ": " +
                dispatchUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                " UTC");

            report.AppendLine(
                "Destination Time".PadRight(17) + ": " +
                destinationDispatchDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                " (" + destination + ")");

            report.AppendLine(
                "Deadline".PadRight(17) + ": " +
                deadlineDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                " (" + destination + ")");

            if (isDelivered)
            {
                report.AppendLine(
                    "Delivered".PadRight(17) + ": " +
                    deliveryDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                    " (" + destination + ")");

                string dayText = tripDays == 1 ? " day" : " days";
                string hourText = tripHours == 1 ? " hour" : " hours";
                string minuteText = tripMinutes == 1 ? " minute" : " minutes";

                report.AppendLine(
                    "Trip Time".PadRight(17) + ": " +
                    tripDays + dayText + ", " +
                    tripHours + hourText + ", " +
                    tripMinutes + minuteText);
            }
            else
            {
                report.AppendLine(
                    "Delivered".PadRight(17) + ": not delivered yet");
            }

            report.AppendLine("Status".PadRight(17) + ": " + status);
            report.AppendLine("========================================");

            Console.WriteLine();
            Console.WriteLine(report.ToString());

            // Add Shipment to End of Day List

            shipmentCount++;

            shipmentList.AppendLine(
                shipmentCount + ". " +
                reference + " | " +
                customerName + " | " +
                origin + " to " +
                destination + " | " +
                status);

            if (status == "Scheduled")
            {
                scheduledCount++;
            }
            else if (status == "In Transit")
            {
                inTransitCount++;
            }
            else if (status == "Overdue")
            {
                overdueCount++;
            }
            else if (status == "Delivered on Time")
            {
                deliveredOnTimeCount++;
            }
            else if (status == "Delivered Late")
            {
                deliveredLateCount++;
            }

            if (isDelivered)
            {
                deliveredCount++;

                totalTripTime = totalTripTime.Add(
                    TimeSpan.FromDays(tripDays)
                        .Add(TimeSpan.FromHours(tripHours))
                        .Add(TimeSpan.FromMinutes(tripMinutes)));
            }

            Console.Write("Process another shipment? (Y/N): ");

            string? answer;

            do
            {
                answer = Console.ReadLine();

                if (answer != null)
                {
                    answer = answer.Trim().ToUpper();
                }

                if (answer != "Y" && answer != "N")
                {
                    Console.Write("Enter Y or N: ");
                }
            } while (answer != "Y" && answer != "N");

            processAnotherShipment = answer == "Y";
        } while (processAnotherShipment);

        // End of Day Report

        StringBuilder endOfDayReport = new StringBuilder();

        endOfDayReport.AppendLine("SHIPMENTS TODAY: " + shipmentCount);
        endOfDayReport.Append(shipmentList);

        endOfDayReport.AppendLine();

        endOfDayReport.AppendLine(
            "Scheduled".PadRight(23) + ": " + scheduledCount);

        endOfDayReport.AppendLine(
            "In Transit".PadRight(23) + ": " + inTransitCount);

        endOfDayReport.AppendLine(
            "Overdue".PadRight(23) + ": " + overdueCount);

        endOfDayReport.AppendLine(
            "Delivered on Time".PadRight(23) + ": " + deliveredOnTimeCount);

        endOfDayReport.AppendLine(
            "Delivered Late".PadRight(23) + ": " + deliveredLateCount);

        if (deliveredCount > 0)
        {
            TimeSpan averageTripTime = TimeSpan.FromTicks(
                totalTripTime.Ticks / deliveredCount);

            int averageDays = (int)averageTripTime.TotalDays;

            endOfDayReport.AppendLine(
                "Average trip time : " +
                averageDays + " days, " +
                averageTripTime.Hours + " hours, " +
                averageTripTime.Minutes + " minutes");
        }
        else
        {
            endOfDayReport.AppendLine("Average trip time : N/A");
        }

        Console.WriteLine();
        Console.WriteLine(endOfDayReport.ToString());
    }
}