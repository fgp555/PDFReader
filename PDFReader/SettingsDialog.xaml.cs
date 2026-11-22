using System.Windows;

namespace PDFReader;

public partial class SettingsDialog : Window
{
    public bool RememberLastPage => RememberLastPageCheckBox.IsChecked == true;

    public SettingsDialog(bool rememberLastPage)
    {
        InitializeComponent();
        RememberLastPageCheckBox.IsChecked = rememberLastPage;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
