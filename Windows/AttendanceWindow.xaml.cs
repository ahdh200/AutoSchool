using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class AttendanceWindow : Window
{
    public AttendanceWindow()
    {
        InitializeComponent();
        LoadAttendance();
    }

    private void LoadAttendance()
    {
        using var db = new AppDbContext();
        DgAttendance.ItemsSource = db.Attendances
            .Include(a => a.Student)
            .Include(a => a.Schedule)
            .AsNoTracking()
            .OrderByDescending(a => a.Schedule.Date)
            .ToList();
    }

    private void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        var query = TxtSearch.Text.Trim().ToLower();
        DgAttendance.ItemsSource = db.Attendances
            .Include(a => a.Student)
            .Include(a => a.Schedule)
            .AsNoTracking()
            .Where(a => a.Student.FullName.ToLower().Contains(query))
            .OrderByDescending(a => a.Schedule.Date)
            .ToList();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        TxtSearch.Clear();
        LoadAttendance();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new AttendanceEditWindow();
        if (window.ShowDialog() == true)
            LoadAttendance();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgAttendance.SelectedItem is Attendance attendance)
        {
            var window = new AttendanceEditWindow(attendance.Id);
            if (window.ShowDialog() == true)
                LoadAttendance();
        }
        else
        {
            MessageBox.Show("Выберите запись", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgAttendance.SelectedItem is Attendance attendance)
        {
            if (MessageBox.Show("Удалить запись посещаемости?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Attendances.Remove(db.Attendances.Find(attendance.Id)!);
                db.SaveChanges();
                LoadAttendance();
            }
        }
        else
        {
            MessageBox.Show("Выберите запись", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
