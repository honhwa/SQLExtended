using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>One column of a result set as the reader reported it.</summary>
    internal sealed class ResultColumn(string name, Type type, string sqlType)
    {
        public string Name { get; } = name ?? "";
        public Type Type { get; } = type ?? typeof(object);
        public string SqlType { get; } = sqlType ?? "";
    }
}
