using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Osnovica;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer feedback = new() { Interval = TimeSpan.FromSeconds(1.6) };

    [STAThread]
    public static void Main() => new Application().Run(new MainWindow());

    public MainWindow()
    {
        InitializeComponent();
        ApplyContrast();
        SystemParameters.StaticPropertyChanged += ContrastChanged;
        Closed += (_, _) => SystemParameters.StaticPropertyChanged -= ContrastChanged;
        Loaded += (_, _) => Gross.Focus();
        feedback.Tick += (_, _) => ResetFeedback();
    }

    private void ContrastChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SystemParameters.HighContrast)) ApplyContrast();
    }

    private readonly ResourceDictionary defaults = new();
    private void ApplyContrast()
    {
        void Set(string key, object color)
        {
            if (!defaults.Contains(key)) defaults[key] = Resources[key];
            Resources[key] = SystemParameters.HighContrast ? color : defaults[key];
        }
        Set("CanvasBrush", SystemColors.WindowBrush);
        Set("Surface", SystemColors.WindowBrush);
        Set("Ink", SystemColors.WindowTextBrush);
        Set("Line", SystemColors.WindowTextBrush);
        Set("Muted", SystemColors.WindowTextBrush);
        Set("Accent", SystemColors.HighlightBrush);
        Set("OnAccent", SystemColors.HighlightTextBrush);
        Set("Hover", SystemColors.WindowBrush);
        Set("ErrorBrush", SystemColors.WindowTextBrush);
        Set("ActionInk", SystemColors.WindowTextBrush);
    }

    private void PasteAmount(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text) return;
        text = text.Trim();
        if (text.EndsWith('€') && text.Length > 1)
            e.DataObject = new DataObject(DataFormats.UnicodeText, text[..^1].TrimEnd());
    }

    private void ChooseRate(object sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Left or Key.Up or Key.Right or Key.Down)) return;
        var target = Five.IsChecked == true ? Thirteen : Thirteen.IsChecked == true ? Five :
            e.Key is Key.Left or Key.Up ? Five : Thirteen;
        target.Focus();
        target.IsChecked = true;
        e.Handled = true;
    }

    private static void Announce(TextBlock block)
    {
        if (AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
            UIElementAutomationPeer.CreatePeerForElement(block)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
    }

    private void Refresh(object sender, RoutedEventArgs e)
    {
        ResetFeedback();
        Hint.Visibility = Gross.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        int? rate = Five.IsChecked == true ? 5 : Thirteen.IsChecked == true ? 13 : null;
        var (value, message) = Calculator.Calculate(Gross.Text, rate);
        Error.Text = message;
        Error.Visibility = message.Length == 0 ? Visibility.Hidden : Visibility.Visible;
        Copy.IsEnabled = value.HasValue;
        Result.Text = value.HasValue ? Calculator.Format(value.Value) : "—";
        Announce(message.Length > 0 ? Error : Result);
    }

    private void ResetFeedback()
    {
        feedback.Stop();
        Copy.Content = "Kopiraj";
    }

    private void CopyResult(object sender, RoutedEventArgs e)
    {
        try
        {
            Clipboard.SetText(Result.Text);
            Copy.Content = "Kopirano";
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            Copy.Content = "Pokušajte ponovno";
        }
        feedback.Start();
    }
}
