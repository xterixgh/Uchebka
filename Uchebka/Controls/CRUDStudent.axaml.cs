using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Uchebka.Data;

namespace Uchebka.Controls;

public partial class CRUDStudent : Window
{
    private Data.Student1? _student;
    
    public CRUDStudent()
    {
        InitializeComponent();
        LoadSpecialties();
    }
    
    public void SetStudent(Data.Student1? student)
    {
        _student = student;
        
        if (student != null)
        {
            Title = "Редактирование студента";
            RegNumberTextBox.Text = student.RegNumber.ToString();
            LastNameTextBox.Text = student.LastName;
            
            if (!string.IsNullOrEmpty(student.SpecialtyNumber))
            {
                foreach (var item in SpecialtyComboBox.Items)
                {
                    if (item is Data.Specialty specialty && 
                        specialty.Number == student.SpecialtyNumber)
                    {
                        SpecialtyComboBox.SelectedItem = item;
                        break;
                    }
                }
            }
        }
        else
        {
            Title = "Добавление студента";
            RegNumberTextBox.Text = "Новый";
        }
    }
    
    private void LoadSpecialties()
    {
        SpecialtyComboBox.ItemsSource = App.DbContext.Specialties
            .OrderBy(s => s.Direction)
            .ToList();
    }
    
    private void SaveButtonClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
        {
            return;
        }
        
        if (_student != null)
        {
            _student.LastName = LastNameTextBox.Text;
            
            if (SpecialtyComboBox.SelectedItem is Data.Specialty selectedSpecialty)
            {
                _student.SpecialtyNumber = selectedSpecialty.Number;
            }
        }
        else
        {
            var newStudent = new Data.Student1
            {
                RegNumber = GetNextRegNumber(),
                LastName = LastNameTextBox.Text,
                SpecialtyNumber = (SpecialtyComboBox.SelectedItem as Data.Specialty)?.Number
            };
            
            App.DbContext.Students1.Add(newStudent);
        }
        
        App.DbContext.SaveChanges();
        Close();
    }
    
    private int GetNextRegNumber()
    {
        var maxNumber = App.DbContext.Students1
            .Max(s => (int?)s.RegNumber) ?? 0;
        return maxNumber + 1;
    }
    
    private void CancelButtonClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}