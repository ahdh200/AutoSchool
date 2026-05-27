using AutoSchool.Data;
using AutoSchool.Models;
using System.Windows;

namespace AutoSchool.Windows;

public partial class CourseEditWindow : Window
{
    private int? _courseId;

    public CourseEditWindow(int? courseId = null)
    {
        InitializeComponent();
        _courseId = courseId;
        LoadCategories();

        if (_courseId.HasValue)
        {
            LblTitle.Text = "Редактирование курса";
            LoadCourse();
        }
    }

    private void LoadCategories()
    {
        using var db = new AppDbContext();
        CmbCategory.ItemsSource = db.Categories.ToList();
    }

    private void LoadCourse()
    {
        using var db = new AppDbContext();
        var course = db.Courses.Find(_courseId.Value);
        if (course == null) return;

        TxtName.Text = course.Name;
        CmbCategory.SelectedValue = course.CategoryId;
        TxtTheory.Text = course.TheoryHours.ToString();
        TxtPractice.Text = course.PracticeHours.ToString();
        TxtCost.Text = course.Cost.ToString();
        TxtDescription.Text = course.Description;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtName.Text))
        {
            MessageBox.Show("Введите название", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!int.TryParse(TxtTheory.Text, out int theory) || !int.TryParse(TxtPractice.Text, out int practice))
        {
            MessageBox.Show("Часы должны быть числами", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!decimal.TryParse(TxtCost.Text, out decimal cost))
        {
            MessageBox.Show("Стоимость должна быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var course = _courseId.HasValue
            ? db.Courses.Find(_courseId.Value)
            : new Course();

        if (course == null) return;

        course.Name = TxtName.Text.Trim();
        course.CategoryId = (int)CmbCategory.SelectedValue;
        course.TheoryHours = theory;
        course.PracticeHours = practice;
        course.Cost = cost;
        course.Description = TxtDescription.Text.Trim();

        if (!_courseId.HasValue)
            db.Courses.Add(course);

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
