using System;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// The kind of value a built-in function argument expects, when it draws from a
    /// known fixed set worth offering as completion (rather than an arbitrary expression).
    /// </summary>
    internal enum SqlArgKind
    {
        None,
        DataType,
        DatePart
    }
}
