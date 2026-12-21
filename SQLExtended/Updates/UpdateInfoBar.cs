using Microsoft.VisualStudio.Imaging;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using SQLExtended.Diagnostics;
using SQLExtended.Settings;
using System;
using System.Diagnostics;
using System.IO;

namespace SQLExtended.Updates
{

    /// <summary>
    /// Renders the update notification as a top-of-window VS InfoBar with Download / Notes / Skip actions.
    /// </summary>
    internal static class UpdateInfoBar
    {
        private const string ActionDownload = "download";
        private const string ActionNotes = "notes";
        private const string ActionSkip = "skip";

        public static void Show(AsyncPackage package, Version current, VersionManifest manifest, bool isRequired)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            var sp = (IServiceProvider)package;
            if (!(sp.GetService(typeof(SVsShell)) is IVsShell shell)) return;
            if (!(sp.GetService(typeof(SVsInfoBarUIFactory)) is IVsInfoBarUIFactory factory)) return;

            shell.GetProperty((int)__VSSPROPID7.VSSPROPID_MainWindowInfoBarHost, out object hostObj);
            if (!(hostObj is IVsInfoBarHost host)) return;

            var label = isRequired
                ? $"SQLExtended for SSMS {manifest.Version} is required (you have {current}). Close SSMS before installing the download."
                : $"SQLExtended for SSMS {manifest.Version} is available (you have {current}). Close SSMS before installing the download.";

            var actions = new System.Collections.Generic.List<IVsInfoBarActionItem>
        {
            new InfoBarHyperlink("Download and install", ActionDownload),
        };
            if (!string.IsNullOrWhiteSpace(manifest.Notes))
                actions.Add(new InfoBarHyperlink("Release notes", ActionNotes));
            if (!isRequired)
                actions.Add(new InfoBarHyperlink("Skip this version", ActionSkip));

            var model = new InfoBarModel(
                textSpans: new[] { new InfoBarTextSpan(label) },
                actionItems: actions.ToArray(),
                image: KnownMonikers.StatusInformation,
                isCloseButtonVisible: !isRequired);

            var element = factory.CreateInfoBar(model);
            var handler = new Handler(manifest);
            element.Advise(handler, out var cookie);
            handler.Cookie = cookie;
            host.AddInfoBar(element);
        }

        private sealed class Handler : IVsInfoBarUIEvents
        {
            private readonly VersionManifest _manifest;
            public uint Cookie;

            public Handler(VersionManifest manifest) { _manifest = manifest; }

            public void OnClosed(IVsInfoBarUIElement infoBarUIElement)
            {
                ThreadHelper.ThrowIfNotOnUIThread();
                try { infoBarUIElement.Unadvise(Cookie); } catch { }
            }

            public void OnActionItemClicked(IVsInfoBarUIElement infoBarUIElement, IVsInfoBarActionItem actionItem)
            {
                ThreadHelper.ThrowIfNotOnUIThread();

                switch (actionItem.ActionContext as string)
                {
                    case ActionDownload:
                        LaunchInstaller(_manifest.Url);
                        infoBarUIElement.Close();
                        break;

                    case ActionNotes:
                        ShowReleaseNotes(_manifest);
                        break;

                    case ActionSkip:
                        var s = SQLExtendedSettings.Load();
                        s.UpdateSkippedVersion = _manifest.Version;
                        s.Save();
                        infoBarUIElement.Close();
                        break;
                }
            }

            private static void LaunchInstaller(string url)
            {
                if (string.IsNullOrWhiteSpace(url)) return;
                try
                {
                    // Hand off to the user's browser. The feed points at the .vsix, which they run through
                    // VSIXInstaller once SSMS is closed — unlike the Inno installer this replaced, nothing
                    // closes SSMS for them, which is why the InfoBar text says to close it first.
                    // Downloading-then-launching in-process is also possible but the browser flow is
                    // simpler and matches what most SSMS extensions do.
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    SQLExtendedLog.Error(nameof(UpdateCheckService), $"Launching the download failed for {url}", ex);
                    Debug.WriteLine($"[SQLExtended] Launching installer failed: {ex}");
                }
            }

            private static void ShowReleaseNotes(VersionManifest manifest)
            {
                // Lightweight: write notes to a temp .txt and open with the default handler.
                // Replace with a proper WPF window later if the notes ever grow rich.
                try
                {
                    var path = Path.Combine(Path.GetTempPath(), $"SQLExtended-{manifest.Version}-notes.txt");
                    File.WriteAllText(path, $"SQLExtended for SSMS {manifest.Version}{Environment.NewLine}{Environment.NewLine}{manifest.Notes}");
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[SQLExtended] Showing release notes failed: {ex}");
                }
            }
        }
    }
}
