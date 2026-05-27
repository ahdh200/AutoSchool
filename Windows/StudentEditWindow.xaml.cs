using AutoSchool.Data;
using AutoSchool.Models;
using System.Windows;

namespace AutoSchool.Windows;

public partial class StudentEditWindow : Window
{
    private int? _studentId;

    public StudentEditWindow(int? studentId = null)
    {
        InitializeComponent();
        _studentId = studentId;
        LoadCategories();

        if (_studentId.HasValue)
        {
            LblTitle.Text = "Редактирование студента";
            LoadStudent();
        }
        else
        {
            DpStartDate.SelectedDate = DateTime.Now;
            CmbStatus.SelectedIndex = 0;
        }
    }

    private void LoadCategories()
    {
        using var db = new AppDbContext();
        CmbCategory.ItemsSource = db.Categories.ToList();
    }

    private void LoadStudent()
    {
        using var db = new AppDbContext();
        var student = db.Students.Find(_studentId.Value);
        if (student == null) return;

        TxtFullName.Text = student.FullName;
        TxtPhone.Text = student.Phone;
        TxtEmail.Text = student.Email;
        DpBirthDate.SelectedDate = student.BirthDate;
        TxtGroup.Text = student.GroupName;
        CmbCategory.SelectedValue = student.CategoryId;
        CmbStatus.Text = student.Status;
        DpStartDate.SelectedDate = student.StartDate;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtFullName.Text))
        {
            MessageBox.Show("Введите ФИО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var student = _studentId.HasValue
            ? db.Students.Find(_studentId.Value)
            : new Student();

        if (student == null) return;

        student.FullName = TxtFullName.Text.Trim();
        student.Phone = TxtPhone.Text.Trim();
        student.Email = TxtEmail.Text.Trim();
        student.BirthDate = DpBirthDate.SelectedDate;
        student.GroupName = TxtGroup.Text.Trim();
        student.CategoryId = (int?)CmbCategory.SelectedValue;
        student.Status = (CmbStatus.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Обучается";
        student.StartDate = DpStartDate.SelectedDate ?? DateTime.Now;

        if (!_studentId.HasValue)
        {
            db.Students.Add(student);
        }

        db.SaveChanges();
        DialogResult = true;
        Close();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
