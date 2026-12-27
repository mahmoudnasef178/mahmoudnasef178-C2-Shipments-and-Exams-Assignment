using System;

class Program
{
    static void Main()
    {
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
    }
}