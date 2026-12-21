// -----------------------------------------------------------------------------
// Adapted from https://github.com/BrentOzarULTD/StatisticsParserExtension
//   commit e1526b4, file source/StatisticsParser.Vsix/Capture/MessagesCaptureResult.cs
// Copyright (c) 2026 Brent Ozar Unlimited. MIT License.
// See THIRD-PARTY-NOTICES.md.
// -----------------------------------------------------------------------------
using System;

namespace SQLExtended.Statistics.Capture
{

    /// <summary>Outcome of a Messages-pane capture attempt. Everything except <see cref="Ok"/> is a reason we have no text.</summary>
    internal enum MessagesCaptureStatus
    {
        Ok,
        NoActiveWindow,
        EmptyMessages,
        ContractsAssemblyMissing,
        ProxyUnavailable,
        Failed
    }
}
