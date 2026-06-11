using System.Text;

namespace FileSystemSimulator.Cli.Parsing;

public static class CommandLineTokenizer
{
    public static IReadOnlyList<string> Tokenize(string input)
    {
        var tokens = new List<string>();
        if (string.IsNullOrWhiteSpace(input))
        {
            return tokens;
        }

        var sb = new StringBuilder();
        bool inQuotes = false;

        foreach (char symbol in input)
        {
            if (symbol == '\"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (!inQuotes && char.IsWhiteSpace(symbol))
            {
                FlushToken();
                continue;
            }

            sb.Append(symbol);
        }

        FlushToken();
        return tokens;

        void FlushToken()
        {
            if (sb.Length == 0)
                return;
            tokens.Add(sb.ToString());
            sb.Clear();
        }
    }
}
