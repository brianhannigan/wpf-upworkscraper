using System.Windows;
using System.Windows.Controls;
using UpworkScraper.App.ViewModels;

namespace UpworkScraper.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ApifyToken_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel vm)
            return;

        if (sender is PasswordBox pb)
            vm.Settings.ApifyToken = pb.Password;
    }
}
