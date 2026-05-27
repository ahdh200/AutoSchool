using AutoSchool.Data;
using AutoSchool.Models;
using System.Windows;

namespace AutoSchool.Windows;

public partial class InstructorEditWindow : Window
{
    private int? _instructorId;

    public InstructorEditWindow(int? instructorId = null)
    {
        InitializeComponent();
        _instructorId = instructorId;

        if (_instructorId.HasValue)
        {
            LblTitle.Text = "Редактирование инструктора";
            LoadInstructor();
        }
        else
        {
            CmbStatus.SelectedIndex = 0;
        }
    }

    private void LoadInstructor()
    {
        using var db = new AppDbContext();
        var instructor = db.Instructors.Find(_instructorId.Value);
        if (instructor == null) return;

        TxtFullName.Text = instructor.FullName;
        TxtPhone.Text = instructor.Phone;
        TxtLicense.Text = instructor.LicenseNumber;
        TxtSpecialization.Text = instructor.Specialization;
        CmbStatus.Text = instructor.Status;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtFullName.Text))
        {
            MessageBox.Show("Введите ФИО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var instructor = _instructorId.HasValue
            ? db.Instructors.Find(_instructorId.Value)
            : new Instructor();

        if (instructor == null) return;

        instructor.FullName = TxtFullName.Text.Trim();
        instructor.Phone = TxtPhone.Text.Trim();
        instructor.LicenseNumber = TxtLicense.Text.Trim();
        instructor.Specialization = TxtSpecialization.Text.Trim();
        instructor.Status = (CmbStatus.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Активен";

        if (!_instructorId.HasValue)
            db.Instructors.Add(instructor);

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
