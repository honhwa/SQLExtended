using SQLExtended.Formatting;
using System.Linq;
using System.Windows;

namespace SQLExtended;

/// <summary>
/// Match my style: the user pastes SQL in their own layout, the learner infers a profile, and the
/// changes are shown with the evidence behind each one. Apply returns the inferred options through
/// <see cref="ResultOptions"/>; the caller decides whether to save them as a profile.
/// </summary>
public partial class MatchStyleWindow : Window
{
    private readonly FormatterOptions _starting;

    internal MatchStyleWindow(FormatterOptions starting)
    {
        InitializeComponent();
        _starting = starting.Clone();
    }

    /// <summary>The inferred options, valid after Apply.</summary>
    internal FormatterOptions ResultOptions { get; private set; }

    private void Find_Click(object sender, RoutedEventArgs e)
    {
        var result = StyleLearner.Learn(SampleBox.Text, _starting);
        if (!result.Parsed)
        {
            StatusText.Text = result.Error ?? "No result.";
            ChangesList.ItemsSource = null;
            UnreproducedText.Visibility = Visibility.Collapsed;
            BtnApply.IsEnabled = false;
            return;
        }

        ChangesList.ItemsSource = result.Changes;
        StatusText.Text = result.Changes.Count == 0
            ? "No evidence to change — the sample already matches this profile."
            : $"{result.Changes.Count} option(s) inferred.";

        if (result.UnreproducedLines.Count > 0)
        {
            UnreproducedText.Text = "Some lines could not be reproduced by any setting (tokens differ beyond spacing/case): " +
                                    string.Join(", ", result.UnreproducedLines.Take(20)) +
                                    (result.UnreproducedLines.Count > 20 ? "…" : "");
            UnreproducedText.Visibility = Visibility.Visible;
        }
        else
        {
            UnreproducedText.Visibility = Visibility.Collapsed;
        }

        ResultOptions = result.Options;
        BtnApply.IsEnabled = true;
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
