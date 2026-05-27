using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class InstructorsWindow : Window
{
    public InstructorsWindow()
    {
        InitializeComponent();
        LoadInstructors();
    }

    private void LoadInstructors()
    {
        using var db = new AppDbContext();
        DgInstructors.ItemsSource = db.Instructors.AsNoTracking().ToList();
    }

    private void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        var query = TxtSearch.Text.Trim().ToLower();
        DgInstructors.ItemsSource = db.Instructors
            .AsNoTracking()
            .Where(i => i.FullName.ToLower().Contains(query))
            .ToList();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        TxtSearch.Clear();
        LoadInstructors();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new InstructorEditWindow();
        if (window.ShowDialog() == true)
            LoadInstructors();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgInstructors.SelectedItem is Instructor instructor)
        {
            var window = new InstructorEditWindow(instructor.Id);
            if (window.ShowDialog() == true)
                LoadInstructors();
        }
        else
        {
            MessageBox.Show("Выберите инструктора", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgInstructors.SelectedItem is Instructor instructor)
        {
            if (MessageBox.Show($"Удалить инструктора {instructor.FullName}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Instructors.Remove(db.Instructors.Find(instructor.Id)!);
                db.SaveChanges();
                LoadInstructors();
            }
        }
        else
        {
            MessageBox.Show("Выберите инструктора", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
