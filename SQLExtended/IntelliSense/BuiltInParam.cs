using System;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// A single parameter of a built-in T-SQL function, used for signature help and
    /// the parenthesized signature shown in completion suffixes.
    /// </summary>
    internal sealed class BuiltInParam
    {
        public BuiltInParam(string name, bool isOptional)
        {
            Name = name;
            IsOptional = isOptional;
        }

        public string Name { get; }
        public bool IsOptional { get; }

        /// <summary>Display form, wrapping optional params in square brackets.</summary>
        public string Display => IsOptional ? $"[{Name}]" : Name;
    }
}
