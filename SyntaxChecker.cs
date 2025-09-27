using System.Text.RegularExpressions;

namespace SyntaxChecker
{
    public class SyntaxChecker
    {
        public List<string> CheckSyntax(string code)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(code))
                return errors;

            // Check for common syntax errors
            CheckMissingSemicolons(code, errors);
            CheckUnclosedBraces(code, errors);
            CheckUnclosedParentheses(code, errors);
            CheckUnclosedStrings(code, errors);
            CheckInvalidVariableNames(code, errors);
            CheckMainMethod(code, errors);
            CheckTypeMismatch(code, errors);

            return errors;
        }

        private void CheckMissingSemicolons(string code, List<string> errors)
        {
            var lines = code.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();

                // Skip empty lines, comments, and lines that end with {
                if (string.IsNullOrEmpty(line) ||
                    line.StartsWith("//") ||
                    line.StartsWith("/*") ||
                    line.EndsWith("{") ||
                    line.EndsWith("}") ||
                    line.Contains("class") && line.EndsWith("{"))
                    continue;

                // Check for statements that should end with semicolon
                if (line.Contains("=") || line.Contains("Console.WriteLine") ||
                    line.Contains("Console.Write") || line.Contains("return") ||
                    (line.Contains("int ") || line.Contains("string ") || line.Contains("double ") ||
                     line.Contains("bool ") || line.Contains("var ")) && line.Contains("="))
                {
                    if (!line.EndsWith(";") && !line.EndsWith("{") && !line.EndsWith("}"))
                    {
                        errors.Add($"Line {i + 1}: MissingSemicolon");
                    }
                }
            }
        }

        private void CheckUnclosedBraces(string code, List<string> errors)
        {
            int openBraces = code.Count(c => c == '{');
            int closeBraces = code.Count(c => c == '}');

            if (openBraces > closeBraces)
            {
                errors.Add("UnclosedBrace");
            }
            else if (closeBraces > openBraces)
            {
                errors.Add("Extra closing brace detected");
            }
        }

        private void CheckUnclosedParentheses(string code, List<string> errors)
        {
            int openParen = code.Count(c => c == '(');
            int closeParen = code.Count(c => c == ')');

            if (openParen > closeParen)
            {
                errors.Add("UnclosedParenthesis");
            }
            else if (closeParen > openParen)
            {
                errors.Add("Extra closing parenthesis detected");
            }
        }

        private void CheckUnclosedStrings(string code, List<string> errors)
        {
            // Count quotes - if odd number, there's an unclosed string
            int quoteCount = code.Count(c => c == '\"');
            if (quoteCount % 2 != 0)
            {
                errors.Add("UnclosedString");
            }
        }

        private void CheckInvalidVariableNames(string code, List<string> errors)
        {
            var variablePattern = @"\b(int|string|double|bool|float|var)\s+([a-zA-Z_][a-zA-Z0-9_]*)\s*[=;]";
            var matches = Regex.Matches(code, variablePattern);

            foreach (Match match in matches)
            {
                if (match.Groups.Count > 2)
                {
                    var varName = match.Groups[2].Value;
                    if (char.IsDigit(varName[0]))
                    {
                        errors.Add($"InvalidVariableName: '{varName}'");
                    }
                }
            }

            // Additional check for variables starting with numbers
            var invalidVars = Regex.Matches(code, @"\b(int|string|double|bool|float|var)\s+(\d+[a-zA-Z_][a-zA-Z0-9_]*)");
            if (invalidVars.Count > 0)
            {
                errors.Add("InvalidVariableName");
            }
        }

        private void CheckMainMethod(string code, List<string> errors)
        {
            // Simple check for Main method in complete programs
            if (code.Contains("class Program") || code.Contains("class ") && code.Contains("{"))
            {
                if (!code.Contains("static void Main") && !code.Contains("static int Main") &&
                    !code.Contains("static async Task Main"))
                {
                    errors.Add("MissingMainMethod");
                }
            }
        }

        private void CheckTypeMismatch(string code, List<string> errors)
        {
            var lines = code.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();

                // Check for obvious type mismatches
                if (line.Contains("int ") && line.Contains("=\"") && line.Contains("="))
                {
                    errors.Add($"Line {i + 1}: TypeMismatch - Cannot assign string to int variable");
                }
                else if (line.Contains("string ") && line.Contains("= true") || line.Contains("= false"))
                {
                    errors.Add($"Line {i + 1}: TypeMismatch - Cannot assign bool to string variable");
                }
                else if (line.Contains("bool ") && line.Contains("= \"") && line.Contains("="))
                {
                    errors.Add($"Line {i + 1}: TypeMismatch - Cannot assign string to bool variable");
                }
            }
        }
    }
}