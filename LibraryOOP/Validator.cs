using System;

namespace LibraryOOP
{
    // فئة ساكنة لدوال التحقق/التحليل
    public static class Validator
    {
        public static bool IsNonEmpty(string s)
        {
            return !string.IsNullOrWhiteSpace(s);
        }

        public static bool IsPositive(int x)
        {
            return x > 0;
        }
    }
}
