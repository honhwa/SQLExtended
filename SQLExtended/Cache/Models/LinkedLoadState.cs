using System;

namespace SQLExtended.Cache.Models
{

    /// <summary>How far a linked-server load has got, for the Schema Cache window.</summary>
    internal enum LinkedLoadState
    {
        NotLoaded,
        Loading,
        Ready,
        Failed
    }
}
