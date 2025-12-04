using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Uchebka.Data;

namespace Uchebka.Controls;

public partial class TeacherControl : UserControl
{
    public TeacherControl()
    {
        InitializeComponent();
        LoadAllData();
    }
    
    private void LoadAllData()
    {
        var disciplines = App.DbContext.Disciplines.ToList();
        MyDisciplinesDataGrid.ItemsSource = disciplines;
        
        var exams = App.DbContext.Exams
            .Include(e => e.RegNumberNavigation)
            .Include(e => e.DisciplineCodeNavigation)
            .OrderBy(e => e.RegNumberNavigation.LastName)
            .ToList();
        MyStudentsDataGrid.ItemsSource = exams;
    }
    
    private void SearchDisciplineTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchDisciplineTextBox.Text?.Trim()?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            MyDisciplinesDataGrid.ItemsSource = App.DbContext.Disciplines.ToList();
            return;
        }
        
        var filtered = App.DbContext.Disciplines
            .Where(d => d.Name.ToLower().Contains(searchText))
            .ToList();
        
        MyDisciplinesDataGrid.ItemsSource = filtered;
    }
    
    private void ClearDisciplineSearch_Click(object? sender, RoutedEventArgs e)
    {
        SearchDisciplineTextBox.Text = "";
        MyDisciplinesDataGrid.ItemsSource = App.DbContext.Disciplines.ToList();
    }
    
    private void SearchStudentTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchStudentTextBox.Text?.Trim()?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            var exams = App.DbContext.Exams
                .Include(e => e.RegNumberNavigation)
                .Include(e => e.DisciplineCodeNavigation)
                .OrderBy(e => e.RegNumberNavigation.LastName)
                .ToList();
            MyStudentsDataGrid.ItemsSource = exams;
            return;
        }
        
        var filtered = App.DbContext.Exams
            .Include(e => e.RegNumberNavigation)
            .Include(e => e.DisciplineCodeNavigation)
            .Where(e => e.RegNumberNavigation != null &&
                       e.RegNumberNavigation.LastName != null &&
                       e.RegNumberNavigation.LastName.ToLower().Contains(searchText))
            .OrderBy(e => e.RegNumberNavigation.LastName)
            .ToList();
        
        MyStudentsDataGrid.ItemsSource = filtered;
    }
    
    private void ClearStudentSearch_Click(object? sender, RoutedEventArgs e)
    {
        SearchStudentTextBox.Text = "";
        var exams = App.DbContext.Exams
            .Include(e => e.RegNumberNavigation)
            .Include(e => e.DisciplineCodeNavigation)
            .OrderBy(e => e.RegNumberNavigation.LastName)
            .ToList();
        MyStudentsDataGrid.ItemsSource = exams;
    }
    
    private void EditGrade_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is Exam exam)
        {
            var window = new EditGrade(exam);
            window.Closed += (s, args) => 
            {
                SearchStudentTextBox_TextChanged(null, null);
            };
            window.ShowDialog((Window)VisualRoot);
        }
    }
}