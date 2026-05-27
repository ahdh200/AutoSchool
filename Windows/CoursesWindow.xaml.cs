using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class CoursesWindow : Window
{
    public CoursesWindow()
    {
        InitializeComponent();
        LoadCourses();
    }

    private void LoadCourses()
    {
        using var db = new AppDbContext();
        DgCourses.ItemsSource = db.Courses
            .Include(c => c.Category)
            .AsNoTracking()
            .ToList();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        LoadCourses();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new CourseEditWindow();
        if (window.ShowDialog() == true)
            LoadCourses();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgCourses.SelectedItem is Course course)
        {
            var window = new CourseEditWindow(course.Id);
            if (window.ShowDialog() == true)
                LoadCourses();
        }
        else
        {
            MessageBox.Show("Выберите курс", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgCourses.SelectedItem is Course course)
        {
            if (MessageBox.Show($"Удалить курс {course.Name}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Courses.Remove(db.Courses.Find(course.Id)!);
                db.SaveChanges();
                LoadCourses();
            }
        }
        else
        {
            MessageBox.Show("Выберите курс", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
