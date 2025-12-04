using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;

namespace Uchebka.Controls;

public partial class AdminControl : UserControl
{
    public AdminControl()
    {
        InitializeComponent();
        LoadAllData();
    }

    private void LoadAllData()
    {
        var students = App.DbContext.Students1
            .Include(s => s.SpecialtyNumberNavigation)
            .ToList();
        StudentsDataGrid.ItemsSource = students;
        
        var exams = App.DbContext.Exams
            .Include(e => e.RegNumberNavigation)
            .Include(e => e.DisciplineCodeNavigation)
            .Include(e => e.TabNumberNavigation)
            .ToList();
        ExamsDataGrid.ItemsSource = exams;
            
        var disciplines = App.DbContext.Disciplines.ToList();
        DisciplinesDataGrid.ItemsSource = disciplines;
            
        var teachers = App.DbContext.Teachers
            .Include(t => t.TabNumberNavigation)
            .ToList();
        TeachersDataGrid.ItemsSource = teachers;
    }
    
    private void AddStudent_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CRUDStudent();
        window.SetStudent(null);
        window.Closed += (s, args) => LoadAllData();
        window.ShowDialog((Window)VisualRoot);
    }

    private void EditStudent_Click(object? sender, RoutedEventArgs e)
    {
        if (StudentsDataGrid.SelectedItem is Data.Student1 student)
        {
            var window = new CRUDStudent();
            window.SetStudent(student); 
            window.Closed += (s, args) => LoadAllData();
            window.ShowDialog((Window)VisualRoot);
        }
    }

    private void DeleteStudent_Click(object? sender, RoutedEventArgs e)
    {
        if (StudentsDataGrid.SelectedItem is Data.Student1 student)
        {
            var dbStudent = App.DbContext.Students1
                .FirstOrDefault(s => s.RegNumber == student.RegNumber);

            if (dbStudent != null)
            {
                App.DbContext.Students1.Remove(dbStudent);
                App.DbContext.SaveChanges();
                LoadAllData();
            }
        }
    }
    
    private void SearchStudentTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchStudentTextBox.Text?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            StudentsDataGrid.ItemsSource = App.DbContext.Students1
                .Include(s => s.SpecialtyNumberNavigation)
                .ToList();
        }
        else
        {
            StudentsDataGrid.ItemsSource = App.DbContext.Students1
                .Include(s => s.SpecialtyNumberNavigation)
                .Where(s => s.LastName.ToLower().Contains(searchText) ||
                           (s.SpecialtyNumberNavigation != null && 
                            s.SpecialtyNumberNavigation.Direction != null &&
                            s.SpecialtyNumberNavigation.Direction.ToLower().Contains(searchText)))
                .ToList();
        }
    }
    
    private void ClearStudentSearch_Click(object? sender, RoutedEventArgs e)
    {
        SearchStudentTextBox.Text = "";
        StudentsDataGrid.ItemsSource = App.DbContext.Students1
            .Include(s => s.SpecialtyNumberNavigation)
            .ToList();
    }
    
    private void StudentsDataGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        EditStudent_Click(sender, e);
    }
    
    private void AddExam_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CRUDExam();
        window.SetExam(null);
        window.Closed += (s, args) => LoadAllData();
        window.ShowDialog((Window)VisualRoot);
    }

    private void EditGrade_Click(object? sender, RoutedEventArgs e)
    {
        if (ExamsDataGrid.SelectedItem is Data.Exam exam)
        {
            var window = new CRUDExam();
            window.SetExam(exam);
            window.Closed += (s, args) => LoadAllData();
            window.ShowDialog((Window)VisualRoot);
        }
    }

    private void DeleteExam_Click(object? sender, RoutedEventArgs e)
    {
        if (ExamsDataGrid.SelectedItem is Data.Exam exam)
        {
            var dbExam = App.DbContext.Exams
                .FirstOrDefault(ex => ex.Date == exam.Date && 
                                      ex.DisciplineCode == exam.DisciplineCode && 
                                      ex.RegNumber == exam.RegNumber);
            
            if (dbExam != null)
            {
                App.DbContext.Exams.Remove(dbExam);
                App.DbContext.SaveChanges();
                LoadAllData();
            }
        }
    }
    
    private void SearchExamTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchExamTextBox.Text?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            ExamsDataGrid.ItemsSource = App.DbContext.Exams
                .Include(e => e.RegNumberNavigation)
                .Include(e => e.DisciplineCodeNavigation)
                .Include(e => e.TabNumberNavigation)
                .ToList();
        }
        else
        {
            ExamsDataGrid.ItemsSource = App.DbContext.Exams
                .Include(e => e.RegNumberNavigation)
                .Include(e => e.DisciplineCodeNavigation)
                .Include(e => e.TabNumberNavigation)
                .Where(ex => (ex.RegNumberNavigation != null && 
                              ex.RegNumberNavigation.LastName != null &&
                              ex.RegNumberNavigation.LastName.ToLower().Contains(searchText)) ||
                             (ex.DisciplineCodeNavigation != null &&
                              ex.DisciplineCodeNavigation.Name != null &&
                              ex.DisciplineCodeNavigation.Name.ToLower().Contains(searchText)) ||
                             (ex.TabNumberNavigation != null &&
                              ex.TabNumberNavigation.LastName != null &&
                              ex.TabNumberNavigation.LastName.ToLower().Contains(searchText)))
                .ToList();
        }
    }
    
    private void ClearExamSearch_Click(object? sender, RoutedEventArgs e)
    {
        SearchExamTextBox.Text = "";
        ExamsDataGrid.ItemsSource = App.DbContext.Exams
            .Include(e => e.RegNumberNavigation)
            .Include(e => e.DisciplineCodeNavigation)
            .Include(e => e.TabNumberNavigation)
            .ToList();
    }
    
    private void ExamsDataGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        EditGrade_Click(sender, e);
    }
    
    private void AddDiscipline_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CRUDDiscipline();
        window.SetDiscipline(null);
        window.Closed += (s, args) => LoadAllData();
        window.ShowDialog((Window)VisualRoot);
    }
    
    private void EditDiscipline_Click(object? sender, RoutedEventArgs e)
    {
        if (DisciplinesDataGrid.SelectedItem is Data.Discipline discipline)
        {
            var window = new CRUDDiscipline();
            window.SetDiscipline(discipline);
            window.Closed += (s, args) => LoadAllData();
            window.ShowDialog((Window)VisualRoot);
        }
    }

    private void DeleteDiscipline_Click(object? sender, RoutedEventArgs e)
    {
        if (DisciplinesDataGrid.SelectedItem is Data.Discipline discipline)
        {
            var dbDiscipline = App.DbContext.Disciplines
                .FirstOrDefault(d => d.Code == discipline.Code);
            
            if (dbDiscipline != null)
            {
                App.DbContext.Disciplines.Remove(dbDiscipline);
                App.DbContext.SaveChanges();
                LoadAllData();
            }
        }
    }
    
    private void SearchDisciplineTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchDisciplineTextBox.Text?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            DisciplinesDataGrid.ItemsSource = App.DbContext.Disciplines.ToList();
        }
        else
        {
            DisciplinesDataGrid.ItemsSource = App.DbContext.Disciplines
                .Where(d => d.Name.ToLower().Contains(searchText) ||
                           (d.Executor != null && d.Executor.ToLower().Contains(searchText)))
                .ToList();
        }
    }
    
    private void ClearDisciplineSearch_Click(object? sender, RoutedEventArgs e)
    {
        SearchDisciplineTextBox.Text = "";
        DisciplinesDataGrid.ItemsSource = App.DbContext.Disciplines.ToList();
    }
    
    private void DisciplinesDataGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        EditDiscipline_Click(sender, e);
    }
    
    private void AddTeacher_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CRUDTeacher();
        window.SetTeacher(null); 
        window.Closed += (s, args) => LoadAllData();
        window.ShowDialog((Window)VisualRoot);
    }
    
    private void EditTeacher_Click(object? sender, RoutedEventArgs e)
    {
        if (TeachersDataGrid.SelectedItem is Data.Teacher teacher)
        {
            var window = new CRUDTeacher();
            window.SetTeacher(teacher);
            window.Closed += (s, args) => LoadAllData();
            window.ShowDialog((Window)VisualRoot);
        }
    }

    private void DeleteTeacher_Click(object? sender, RoutedEventArgs e)
    {
        if (TeachersDataGrid.SelectedItem is Data.Teacher teacher)
        {
            var dbTeacher = App.DbContext.Teachers
                .FirstOrDefault(t => t.TabNumber == teacher.TabNumber);
            var dbEmployee = App.DbContext.Employees
                .FirstOrDefault(e => e.TabNumber == teacher.TabNumber);
                
            if (dbTeacher != null && dbEmployee != null)
            {
                App.DbContext.Teachers.Remove(dbTeacher);
                App.DbContext.Employees.Remove(dbEmployee);
                App.DbContext.SaveChanges();
                LoadAllData();
            }
        }
    }
    
    private void SearchTeacherTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = SearchTeacherTextBox.Text?.ToLower() ?? "";
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            TeachersDataGrid.ItemsSource = App.DbContext.Teachers
                .Include(t => t.TabNumberNavigation)
                .ToList();
        }
        else
        {
            TeachersDataGrid.ItemsSource = App.DbContext.Teachers
                .Include(t => t.TabNumberNavigation)
                .Where(t => (t.TabNumberNavigation != null &&
                             t.TabNumberNavigation.LastName != null &&
                             t.TabNumberNavigation.LastName.ToLower().Contains(searchText)) ||
                            (t.Rank != null && t.Rank.ToLower().Contains(searchText)) ||
                            (t.Degree != null && t.Degree.ToLower().Contains(searchText)))
                .ToList();
        }
    }
    
    private void ClearTeacherSearch_Click(object? sender, RoutedEventArgs e)
    {
        SearchTeacherTextBox.Text = "";
        TeachersDataGrid.ItemsSource = App.DbContext.Teachers
            .Include(t => t.TabNumberNavigation)
            .ToList();
    }
    
    private void TeachersDataGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        EditTeacher_Click(sender, e);
    }
}