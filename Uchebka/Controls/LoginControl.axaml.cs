using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Uchebka.Data;

namespace Uchebka.Controls;

public partial class LoginControl : UserControl
{
    public LoginControl()
    {
        InitializeComponent();
    }
    
    private async void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        string username = LoginTextBox.Text?.Trim() ?? "";
        string password = PasswordTextBox.Text?.Trim() ?? "";
        
        if (username == "" || password == "")
        {
            ErrorTextBlock.Text = "Заполните все поля";
            ErrorTextBlock.IsVisible = true;
            return;
        }
        
        using (var context = new AppDbContext())
        {
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Login == username && u.Password == password);
                
            if (user != null)
            {
                switch (user.Role.ToLower())
                {
                    case "студент":
                        ((MainWindow)VisualRoot).Content = new StudentControl();
                        break;
                    case "преподаватель":
                        ((MainWindow)VisualRoot).Content = new TeacherControl();
                        break;
                    case "зав. кафедры":
                        ((MainWindow)VisualRoot).Content = new DepartmentHeadControl();
                        break;
                    case "администратор":
                        ((MainWindow)VisualRoot).Content = new AdminControl();
                        break;
                    case "инженер":
                        ((MainWindow)VisualRoot).Content = new AdminControl();
                        break;
                    default:
                        ErrorTextBlock.Text = "Неизвестная роль пользователя";
                        ErrorTextBlock.IsVisible = true;
                        break;
                }
            }
            else
            {
                ErrorTextBlock.Text = "Неверный логин или пароль";
                ErrorTextBlock.IsVisible = true;
                PasswordTextBox.Text = "";
            }
        }
    }
}