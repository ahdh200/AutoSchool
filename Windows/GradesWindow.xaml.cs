using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class GradesWindow : Window
{
    public GradesWindow()
    {
        InitializeComponent();
        LoadGrades();
    }

    private void LoadGrades()
    {
        using var db = new AppDbContext();
        DgGrades.ItemsSource = db.Grades
            .Include(g => g.Student)
            .AsNoTracking()
            .OrderByDescending(g => g.Date)
            .ToList();
    }

    private void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        var query = TxtSearch.Text.Trim().ToLower();
        DgGrades.ItemsSource = db.Grades
            .Include(g => g.Student)
            .AsNoTracking()
            .Where(g => g.Student.FullName.ToLower().Contains(query))
            .OrderByDescending(g => g.Date)
            .ToList();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        TxtSearch.Clear();
        LoadGrades();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new GradeEditWindow();
        if (window.ShowDialog() == true)
            LoadGrades();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgGrades.SelectedItem is Grade grade)
        {
            var window = new GradeEditWindow(grade.Id);
            if (window.ShowDialog() == true)
                LoadGrades();
        }
        else
        {
            MessageBox.Show("Выберите оценку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgGrades.SelectedItem is Grade grade)
        {
            if (MessageBox.Show("Удалить оценку?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Grades.Remove(db.Grades.Find(grade.Id)!);
                db.SaveChanges();
                LoadGrades();
            }
        }
        else
        {
            MessageBox.Show("Выберите оценку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
