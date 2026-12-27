
using System;
using System.Text;

class Program
{
    static void Main()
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
    }
}
