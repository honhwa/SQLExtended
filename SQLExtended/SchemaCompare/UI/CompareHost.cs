using System;

namespace SQLExtended.SchemaCompare.UI
{
    public static class CompareHost
    {
        /// <summary>Set once by whichever host starts first (the package, or the shell's App).</summary>
        public static ICompareHost Current { get; set; }
    }
}
