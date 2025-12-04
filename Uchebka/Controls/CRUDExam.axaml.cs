using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Uchebka.Data;

namespace Uchebka.Controls;

public partial class CRUDExam : Window
{
    private Data.Exam? _exam;
    
    public CRUDExam()
    {
        InitializeComponent();
        LoadStudents();
        LoadDisciplines();
        LoadTeachers();
        DatePicker.SelectedDate = DateTimeOffset.Now;
    }
    
    public void SetExam(Data.Exam? exam)
    {
        _exam = exam;
        
        if (exam != null)
        {
            DatePicker.SelectedDate = new DateTimeOffset(exam.Date.Year, exam.Date.Month, exam.Date.Day, 0, 0, 0, TimeSpan.Zero);
            ClassroomTextBox.Text = exam.Classroom ?? "";
            GradeTextBox.Text = exam.Grade?.ToString() ?? "";
            
            if (exam.RegNumberNavigation != null)
            {
                var student = App.DbContext.Students1
                    .FirstOrDefault(s => s.RegNumber == exam.RegNumber);
                StudentComboBox.SelectedItem = student;
            }
            
            if (exam.DisciplineCodeNavigation != null)
            {
                var discipline = App.DbContext.Disciplines
                    .FirstOrDefault(d => d.Code == exam.DisciplineCode);
                DisciplineComboBox.SelectedItem = discipline;
            }
            
            if (exam.TabNumberNavigation != null)
            {
                var teacher = App.DbContext.Teachers
                    .Include(t => t.TabNumberNavigation)
                    .FirstOrDefault(t => t.TabNumber == exam.TabNumber);
                TeacherComboBox.SelectedItem = teacher;
            }
        }
    }
    
    private void LoadStudents()
    {
        StudentComboBox.ItemsSource = App.DbContext.Students1
            .OrderBy(s => s.LastName)
            .ToList();
    }
    
    private void LoadDisciplines()
    {
        DisciplineComboBox.ItemsSource = App.DbContext.Disciplines
            .OrderBy(d => d.Name)
            .ToList();
    }
    
    private void LoadTeachers()
    {
        TeacherComboBox.ItemsSource = App.DbContext.Teachers
            .Include(t => t.TabNumberNavigation)
            .OrderBy(t => t.TabNumberNavigation.LastName)
            .ToList();
    }
    
    private void SaveButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!DatePicker.SelectedDate.HasValue)
        {
            return;
        }
        
        if (StudentComboBox.SelectedItem is not Data.Student1 student)
        {
            return;
        }
        
        if (DisciplineComboBox.SelectedItem is not Data.Discipline discipline)
        {
            return;
        }
        
        Data.Teacher? teacher = null;
        if (TeacherComboBox.SelectedItem is Data.Teacher selectedTeacher)
        {
            teacher = selectedTeacher;
        }
        
        if (!int.TryParse(GradeTextBox.Text, out int grade))
        {
            grade = 0;
        }
        var selectedDate = DatePicker.SelectedDate.Value;
        var dateOnly = new DateOnly(selectedDate.Year, selectedDate.Month, selectedDate.Day);
        
        if (_exam != null)
        {
            _exam.Date = dateOnly;
            _exam.RegNumber = student.RegNumber;
            _exam.DisciplineCode = discipline.Code;
            _exam.Classroom = ClassroomTextBox.Text;
            _exam.Grade = grade;
            _exam.TabNumber = teacher?.TabNumber;
        }
        else
        {
            var newExam = new Data.Exam
            {
                Date = dateOnly,
                RegNumber = student.RegNumber,
                DisciplineCode = discipline.Code,
                Classroom = ClassroomTextBox.Text,
                Grade = grade,
                TabNumber = teacher?.TabNumber
            };
            
            App.DbContext.Exams.Add(newExam);
        }
        
        App.DbContext.SaveChanges();
        Close();
    }
    
    private void CancelButtonClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}