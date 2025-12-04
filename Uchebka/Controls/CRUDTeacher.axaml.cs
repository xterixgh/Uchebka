using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Uchebka.Controls;

public partial class CRUDTeacher : Window
{
    private Data.Teacher? _teacher;
    
    public CRUDTeacher()
    {
        InitializeComponent();
        LoadDepartments();
        LoadChiefs();
    }
    
    public void SetTeacher(Data.Teacher? teacher)
    {
        _teacher = teacher;
        
        if (teacher != null && teacher.TabNumberNavigation != null)
        {
            TabNumberTextBox.Text = teacher.TabNumber.ToString();
            LastNameTextBox.Text = teacher.TabNumberNavigation.LastName;
            PositionTextBox.Text = teacher.TabNumberNavigation.Position;
            SalaryTextBox.Text = teacher.TabNumberNavigation.Salary?.ToString() ?? "";
            RankTextBox.Text = teacher.Rank;
            DegreeTextBox.Text = teacher.Degree;
            
            if (!string.IsNullOrEmpty(teacher.TabNumberNavigation.Code))
            {
                var department = App.DbContext.Departments
                    .FirstOrDefault(d => d.Code == teacher.TabNumberNavigation.Code);
                DepartmentComboBox.SelectedItem = department;
            }
            
            if (teacher.TabNumberNavigation.Chief.HasValue)
            {
                var chief = App.DbContext.Employees
                    .FirstOrDefault(e => e.TabNumber == teacher.TabNumberNavigation.Chief.Value);
                ChiefComboBox.SelectedItem = chief;
            }
        }
        else
        {
            TabNumberTextBox.Text = "Новый";
        }
    }
    
    private void LoadDepartments()
    {
        DepartmentComboBox.ItemsSource = App.DbContext.Departments
            .OrderBy(d => d.Name)
            .ToList();
    }
    
    private void LoadChiefs()
    {
        var chiefs = App.DbContext.Employees
            .OrderBy(e => e.LastName)
            .ToList();
        
        ChiefComboBox.ItemsSource = chiefs;
    }
    
    private void SaveButtonClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
        {
            return;
        }
        
        if (!decimal.TryParse(SalaryTextBox.Text, out decimal salary))
        {
            salary = 0;
        }
        
        int? chiefTabNumber = null;
        if (ChiefComboBox.SelectedItem is Data.Employee selectedChief)
        {
            chiefTabNumber = selectedChief.TabNumber;
        }
        
        if (_teacher != null)
        {
            if (chiefTabNumber == _teacher.TabNumber)
            {
                return;
            }
            
            _teacher.TabNumberNavigation.LastName = LastNameTextBox.Text;
            _teacher.TabNumberNavigation.Position = PositionTextBox.Text;
            _teacher.TabNumberNavigation.Salary = salary;
            _teacher.Rank = RankTextBox.Text;
            _teacher.Degree = DegreeTextBox.Text;
            
            if (DepartmentComboBox.SelectedItem is Data.Department selectedDepartment)
            {
                _teacher.TabNumberNavigation.Code = selectedDepartment.Code;
            }
            
            _teacher.TabNumberNavigation.Chief = chiefTabNumber;
        }
        else
        {
            int newTabNumber = GetNextTabNumber();
            
            var newEmployee = new Data.Employee
            {
                TabNumber = newTabNumber,
                LastName = LastNameTextBox.Text,
                Position = PositionTextBox.Text,
                Salary = salary
            };
            
            if (DepartmentComboBox.SelectedItem is Data.Department selectedDepartment)
            {
                newEmployee.Code = selectedDepartment.Code;
            }
            
            if (chiefTabNumber == newTabNumber)
            {
                return;
            }
            
            newEmployee.Chief = chiefTabNumber;
            
            var newTeacher = new Data.Teacher
            {
                TabNumber = newEmployee.TabNumber,
                Rank = RankTextBox.Text,
                Degree = DegreeTextBox.Text
            };
            
            App.DbContext.Employees.Add(newEmployee);
            App.DbContext.Teachers.Add(newTeacher);
        }
        
        App.DbContext.SaveChanges();
        Close();
    }
    
    private int GetNextTabNumber()
    {
        var maxNumber = App.DbContext.Employees
            .Max(e => (int?)e.TabNumber) ?? 0;
        return maxNumber + 1;
    }
    
    private void CancelButtonClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}