using System;

namespace SQLExtended.Settings
{

    /// <summary>How far IntelliSense reaches into linked servers. Each level includes the ones before it.</summary>
    public enum LinkedServerCompletionLevel
    {
        Off,
        Names,
        Databases,
        Objects
    }
}
