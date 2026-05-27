using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class StudentsWindow : Window
{
    public StudentsWindow()
    {
        InitializeComponent();
        LoadStudents();
    }

    private void LoadStudents()
    {
        using var db = new AppDbContext();
        DgStudents.ItemsSource = db.Students
            .Include(s => s.Category)
            .AsNoTracking()
            .ToList();
    }

    private void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        var query = TxtSearch.Text.Trim().ToLower();
        DgStudents.ItemsSource = db.Students
            .Include(s => s.Category)
            .AsNoTracking()
            .Where(s => s.FullName.ToLower().Contains(query))
            .ToList();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        TxtSearch.Clear();
        LoadStudents();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new StudentEditWindow();
        if (window.ShowDialog() == true)
        {
            LoadStudents();
        }
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgStudents.SelectedItem is Student student)
        {
            var window = new StudentEditWindow(student.Id);
            if (window.ShowDialog() == true)
            {
                LoadStudents();
            }
        }
        else
        {
            MessageBox.Show("Выберите студента для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgStudents.SelectedItem is Student student)
        {
            if (MessageBox.Show($"Удалить студента {student.FullName}?", "Подтверждение", 
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Students.Remove(db.Students.Find(student.Id)!);
                db.SaveChanges();
                LoadStudents();
            }
        }
        else
        {
            MessageBox.Show("Выберите студента для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
