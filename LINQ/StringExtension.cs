using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.LINQ
{
    public static class StringExtension 
    {
        public static int WordCount(this string str) {
            return str.Split(" ").Length;
        }
    }
}
