public static class Bob
{
    public static string Response(string input)
    {
        var trimmed = input.Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
            return "Fine. Be that way!";

        bool isQuestion = trimmed.EndsWith("?");
        bool hasLetters = trimmed.Any(char.IsLetter);
        bool isShouting = hasLetters && trimmed.ToUpper() == trimmed;

        if (isQuestion && isShouting)
            return "Calm down, I know what I'm doing!";

        if (isShouting)
            return "Whoa, chill out!";

        if (isQuestion)
            return "Sure.";

        return "Whatever.";
    }
}