namespace SyntaxChecker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Quick C# Syntax Error Checker");
            Console.WriteLine("==================================");
            Console.WriteLine("This tool helps identify common syntax errors in C# code.");
            Console.WriteLine("Enter your C# code below (type 'END' on a new line to finish):\n");

            var checker = new SyntaxChecker();
            var codeLines = new List<string>();

            while (true)
            {
                string line = Console.ReadLine();
                if (line?.Trim().ToUpper() == "END")
                    break;
                codeLines.Add(line);
            }

            string code = string.Join("\n", codeLines);

            Console.WriteLine("\n" + new string('═', 50));
            Console.WriteLine(" ANALYZING CODE...");
            Console.WriteLine(new string('═', 50));

            var errors = checker.CheckSyntax(code);

            if (errors.Count == 0)
            {
                Console.WriteLine(" No syntax errors detected! Great job!");
                Console.WriteLine(" Tip: Remember to always test your code with different inputs.");
            }
            else
            {
                Console.WriteLine($" Found {errors.Count} potential issue(s):\n");

                for (int i = 0; i < errors.Count; i++)
                {
                    string error = errors[i];
                    Console.WriteLine($" Issue {i + 1}: {error}");

                    // Extract error type for detailed description
                    string errorType = error.Split(':')[0];
                    if (error.Contains(":"))
                        errorType = error.Split(':')[0];

                    if (ErrorDescriptions.Descriptions.ContainsKey(errorType))
                    {
                        Console.WriteLine(ErrorDescriptions.GetDescription(errorType));
                    }
                    Console.WriteLine();
                }
            }

            Console.WriteLine(new string('═', 50));
            Console.WriteLine(" #Learning Resources:");
            Console.WriteLine(" #Practice makes perfect! Keep coding daily.");
            Console.WriteLine(" #Use the error messages as learning opportunities.");
            Console.WriteLine(" #Don't hesitate to ask for help when stuck.");
            Console.WriteLine(new string('═', 50));

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}