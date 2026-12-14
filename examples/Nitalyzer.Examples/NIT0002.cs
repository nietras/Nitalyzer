namespace Nitalyzer.Examples;

public sealed class NIT0002
{

    // The first pair is a true-positive code-fix case. Only blank lines after
    // brace-only lines are reported and removed.
    public static class CodeFixInput
    {
        // NIT0002: code-fix-input: braces
        public static int GetValue(bool useInnerBlock)
        { // NIT0002: diagnostic, message: Remove blank line after brace


            if (useInnerBlock)
            { // NIT0002: diagnostic, message: Remove blank line after brace

                return 1;
            } // NIT0002: diagnostic, message: Remove blank line after brace

            return 0;
        }
    }

    public static class CodeFixExpected
    {
        // NIT0002: code-fix-expected: braces
        public static int GetValue(bool useInnerBlock)
        {
            if (useInnerBlock)
            {
                return 1;
            }
            return 0;
        }
    }

    // A blank line after a line containing other syntax is intentionally allowed.
    public static int KeepsBlankLineAfterInlineBlock(bool useValue)
    {
        if (useValue) { return 1; }

        return 0;
    }
}
