using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{
    public enum CompareStatus
    {
        Different,
        LeftOnly,
        RightOnly,
        Identical,
    }
}
