using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Uchebka.Data;

namespace Uchebka.Controls;

public partial class CRUDDiscipline : Window
{
    private Data.Discipline? _discipline;
    
    public CRUDDiscipline()
    {
        InitializeComponent();
        LoadDepartments();
    }

    public void SetDiscipline(Data.Discipline? discipline)
    {
        _discipline = discipline;
        
        if (discipline != null)
        {
            CodeTextBox.Text = discipline.Code.ToString();
            NameTextBox.Text = discipline.Name;
            VolumeTextBox.Text = discipline.Volume?.ToString() ?? "";
            
            if (!string.IsNullOrEmpty(discipline.Executor))
            {
                var department = App.DbContext.Departments
                    .FirstOrDefault(d => d.Code == discipline.Executor);
                ExecutorComboBox.SelectedItem = department;
            }
        }
        else
        {
            CodeTextBox.Text = "Новый";
        }
    }
    
    private void LoadDepartments()
    {
        ExecutorComboBox.ItemsSource = App.DbContext.Departments
            .OrderBy(d => d.Name)
            .ToList();
    }
    
    private int GetNextCode()
    {
        var maxCode = App.DbContext.Disciplines
            .Max(d => (int?)d.Code) ?? 0;
        return maxCode + 1;
    }
    
    private void SaveButtonClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            return;
        }
        
        if (!int.TryParse(VolumeTextBox.Text, out int volume))
        {
            volume = 0;
        }
        
        if (_discipline != null)
        {
            _discipline.Name = NameTextBox.Text;
            _discipline.Volume = volume;
            _discipline.Executor = (ExecutorComboBox.SelectedItem as Data.Department)?.Code;
        }
        else
        {
            var newDiscipline = new Data.Discipline
            {
                Code = GetNextCode(),
                Name = NameTextBox.Text,
                Volume = volume,
                Executor = (ExecutorComboBox.SelectedItem as Data.Department)?.Code
            };
            
            App.DbContext.Disciplines.Add(newDiscipline);
        }
        
        App.DbContext.SaveChanges();
        Close();
    }
    
    private void CancelButtonClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}