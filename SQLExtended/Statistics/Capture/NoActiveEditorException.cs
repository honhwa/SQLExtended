// -----------------------------------------------------------------------------
// Adapted from https://github.com/BrentOzarULTD/StatisticsParserExtension
//   commit e1526b4, file source/StatisticsParser.Vsix/Capture/MessagesBrokeredClient.cs
// Copyright (c) 2026 Brent Ozar Unlimited. MIT License.
// See THIRD-PARTY-NOTICES.md.
// -----------------------------------------------------------------------------
using System;
using System.Linq;

namespace SQLExtended.Statistics.Capture
{

    /// <summary>
    /// Sentinel raised inside <see cref="MessagesBrokeredClient.CreateAsync"/> when no SQL editor is active or the moniker
    /// lookup fails. <see cref="MessagesTabReader"/> catches this specifically and maps it to
    /// <see cref="MessagesCaptureStatus.NoActiveWindow"/>.
    /// </summary>
    internal sealed class NoActiveEditorException : Exception
    {
        public NoActiveEditorException(string message) : base(message) { }
        public NoActiveEditorException(string message, Exception inner) : base(message, inner) { }
    }
}
