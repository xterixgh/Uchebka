using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using Uchebka.Data;

namespace Uchebka.Controls;

public partial class StudentControl : UserControl
{
    public StudentControl()
    {
        InitializeComponent();
        LoadAllData();
    }

    private async void LoadAllData()
    {
        var context = App.DbContext;
        
        var exams = await context.Exams
            .Include(e => e.RegNumberNavigation)
            .Include(e => e.DisciplineCodeNavigation)
            .Include(e => e.TabNumberNavigation)
            .ToListAsync();
        ExamsDataGrid.ItemsSource = exams;
        
        var disciplines = await context.Disciplines.ToListAsync();
        DisciplinesDataGrid.ItemsSource = disciplines;
    }
    
    private async void SearchExamTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchExamTextBox.Text?.Trim()?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            var exams = await App.DbContext.Exams
                .Include(e => e.RegNumberNavigation)
                .Include(e => e.DisciplineCodeNavigation)
                .Include(e => e.TabNumberNavigation)
                .ToListAsync();
            ExamsDataGrid.ItemsSource = exams;
            return;
        }
        
        var filteredExams = await App.DbContext.Exams
            .Include(e => e.RegNumberNavigation)
            .Include(e => e.DisciplineCodeNavigation)
            .Include(e => e.TabNumberNavigation)
            .Where(ex => (ex.DisciplineCodeNavigation != null &&
                         ex.DisciplineCodeNavigation.Name != null &&
                         ex.DisciplineCodeNavigation.Name.ToLower().Contains(searchText)) ||
                        (ex.TabNumberNavigation != null &&
                         ex.TabNumberNavigation.LastName != null &&
                         ex.TabNumberNavigation.LastName.ToLower().Contains(searchText)))
            .ToListAsync();
        
        ExamsDataGrid.ItemsSource = filteredExams;
    }
    
    private async void SearchDisciplineTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchDisciplineTextBox.Text?.Trim()?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            var disciplines = await App.DbContext.Disciplines.ToListAsync();
            DisciplinesDataGrid.ItemsSource = disciplines;
            return;
        }
        
        var filteredDisciplines = await App.DbContext.Disciplines
            .Where(d => d.Name.ToLower().Contains(searchText) ||
                       (d.Executor != null && d.Executor.ToLower().Contains(searchText)))
            .ToListAsync();
        
        DisciplinesDataGrid.ItemsSource = filteredDisciplines;
    }
}