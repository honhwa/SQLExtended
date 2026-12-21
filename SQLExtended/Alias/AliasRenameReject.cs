using System;
using System.Linq;

namespace SQLExtended.Alias
{

    /// <summary>Why a rename was refused.</summary>
    public enum AliasRenameReject { None, NotAnAlias, Malformed, Taken, WouldCapture }
}
