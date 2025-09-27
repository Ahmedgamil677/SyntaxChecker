namespace SyntaxChecker
{
    public static class ErrorDescriptions
    {
        public static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            {
                "MissingSemicolon",
                " Missing semicolon (;) at the end of the statement.\n" +
                " Fix: Add a semicolon at the end of the line.\n" +
                " Example: 'int x = 5' should be 'int x = 5;'"
            },
            {
                "UnclosedBrace",
                " Unclosed curly brace {. Every opening brace must have a closing brace.\n" +
                " Fix: Add a closing brace } to match the opening brace.\n" +
                " Example: 'if (true) { Console.WriteLine(\"Hello\");' should be 'if (true) { Console.WriteLine(\"Hello\"); }'"
            },
            {
                "UnclosedParenthesis",
                "Unclosed parenthesis (. Every opening parenthesis must have a closing parenthesis.\n" +
                " Fix: Add a closing parenthesis ) to match the opening one.\n" +
                " Example: 'if (x == 5' should be 'if (x == 5)'"
            },
            {
                "UnclosedString",
                " Unclosed string literal. String must start and end with double quotes.\n" +
                " Fix: Add closing double quotes to complete the string.\n" +
                " Example: 'string name = \"John' should be 'string name = \"John\"'"
            },
            {
                "InvalidVariableName",
                " Invalid variable name. Variable names cannot start with numbers or contain special characters.\n" +
                " Fix: Start with a letter and use only letters, numbers, and underscores.\n" +
                "Example: 'int 1number' should be 'int number1' or 'int _number'"
            },
            {
                "MissingMainMethod",
                "Missing Main method. Every C# program needs a Main method as the entry point.\n" +
                " Fix: Add 'static void Main(string[] args)' method.\n" +
                " Example: 'static void Main(string[] args) { ... }'"
            },
            {
                "TypeMismatch",
                " Type mismatch. Variable type doesn't match the assigned value.\n" +
                " Fix: Make sure the value matches the variable type, or use proper casting.\n" +
                " Example: 'int x = \"hello\"' should be 'string x = \"hello\"' or 'int x = 5'"
            }
        };

        public static string GetDescription(string errorType)
        {
            return Descriptions.ContainsKey(errorType) ? Descriptions[errorType] : "Unknown error type";
        }
    }
}