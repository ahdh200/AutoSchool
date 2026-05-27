using AutoSchool.Data;
using AutoSchool.Models;
using System.Windows;

namespace AutoSchool.Windows;

public partial class GradeEditWindow : Window
{
    private int? _gradeId;

    public GradeEditWindow(int? gradeId = null)
    {
        InitializeComponent();
        _gradeId = gradeId;
        LoadStudents();

        if (_gradeId.HasValue)
        {
            LblTitle.Text = "Редактирование оценки";
            LoadGrade();
        }
        else
        {
            DpDate.SelectedDate = DateTime.Now;
            CmbType.SelectedIndex = 0;
        }
    }

    private void LoadStudents()
    {
        using var db = new AppDbContext();
        CmbStudent.ItemsSource = db.Students.ToList();
    }

    private void LoadGrade()
    {
        using var db = new AppDbContext();
        var grade = db.Grades.Find(_gradeId.Value);
        if (grade == null) return;

        CmbStudent.SelectedValue = grade.StudentId;
        CmbType.Text = grade.Type;
        TxtValue.Text = grade.Value;
        DpDate.SelectedDate = grade.Date;
        TxtComment.Text = grade.Comment;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (CmbStudent.SelectedValue == null || string.IsNullOrWhiteSpace(TxtValue.Text))
        {
            MessageBox.Show("Выберите студента и введите оценку", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var grade = _gradeId.HasValue
            ? db.Grades.Find(_gradeId.Value)
            : new Grade();

        if (grade == null) return;

        grade.StudentId = (int)CmbStudent.SelectedValue;
        grade.Type = (CmbType.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Теория";
        grade.Value = TxtValue.Text.Trim();
        grade.Date = DpDate.SelectedDate ?? DateTime.Now;
        grade.Comment = TxtComment.Text.Trim();

        if (!_gradeId.HasValue)
            db.Grades.Add(grade);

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
