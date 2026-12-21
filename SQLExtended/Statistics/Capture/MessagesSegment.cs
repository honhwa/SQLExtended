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

    /// <summary>One page of Messages-pane text, plus the total length so the reader knows when to stop paging.</summary>
    internal readonly struct MessagesSegment
    {
        public string Content { get; }
        public int StartPosition { get; }
        public int TotalLength { get; }

        public MessagesSegment(string content, int startPosition, int totalLength)
        {
            Content = content ?? string.Empty;
            StartPosition = startPosition;
            TotalLength = totalLength;
        }
    }
}
