using Avalonia.Controls;
using Uchebka.Controls;

namespace Uchebka;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainControl.Content = new LoginControl();
    }
}