using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Uchebka.Data;

namespace Uchebka;

public partial class App : Application
{
    public static AppDbContext DbContext { get; private set; } = new AppDbContext();
    
    public override void Initialize()
    {
        DbContext.Employees.ToList();
        DbContext.Students.ToList();
        DbContext.Exams.ToList();
        DbContext.Disciplines.ToList();
        DbContext.Departments.ToList();
    }
    
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}