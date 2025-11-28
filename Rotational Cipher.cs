public static class RotationalCipher
{
    public static string Rotate(string text, int key)
    {
        key = key % 26; // ROT26 == ROT0

        char RotateChar(char c)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                return (char)((((c - offset) + key) % 26) + offset);
            }
            return c; // punctuation, space, digits stay unchanged
        }

        return new string(text.Select(RotateChar).ToArray());
    }
}