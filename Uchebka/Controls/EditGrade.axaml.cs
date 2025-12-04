using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Uchebka.Data;

namespace Uchebka.Controls;

public partial class EditGrade : Window
{
    private Exam _exam;
    
    public EditGrade()
    {
        InitializeComponent();
    }
    
    public EditGrade(Exam exam) : this()
    {
        _exam = exam;
        StudentTextBlock.Text = $"Студент: {exam.RegNumberNavigation?.LastName}";
        DisciplineTextBlock.Text = $"Дисциплина: {exam.DisciplineCodeNavigation?.Name}";
        GradeTextBox.Text = exam.Grade?.ToString() ?? "";
    }
    
    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (int.TryParse(GradeTextBox.Text, out int grade))
        {
            _exam.Grade = grade;
            App.DbContext.SaveChanges();
            Close();
        }
    }
    
    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}