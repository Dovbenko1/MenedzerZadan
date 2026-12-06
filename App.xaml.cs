using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;

namespace MenedzerZadan;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        CultureInfo polish = new CultureInfo("pl-PL");
        CultureInfo.CurrentCulture = polish;

        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("pl-PL")));

        base.OnStartup(e);
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show("Wystąpił nieoczekiwany błąd:\n\n" + e.Exception.Message,
            "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);

        e.Handled = true;
    }
}
