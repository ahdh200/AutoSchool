using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class ScheduleWindow : Window
{
    public ScheduleWindow()
    {
        InitializeComponent();
        DpFilter.SelectedDate = DateTime.Now;
        LoadSchedule();
    }

    private void LoadSchedule()
    {
        using var db = new AppDbContext();
        DgSchedule.ItemsSource = db.Schedules
            .Include(s => s.Instructor)
            .Include(s => s.Car)
            .AsNoTracking()
            .OrderBy(s => s.Date)
            .ThenBy(s => s.TimeStart)
            .ToList();
    }

    private void BtnFilter_Click(object sender, RoutedEventArgs e)
    {
        if (DpFilter.SelectedDate.HasValue)
        {
            using var db = new AppDbContext();
            var date = DpFilter.SelectedDate.Value.Date;
            DgSchedule.ItemsSource = db.Schedules
                .Include(s => s.Instructor)
                .Include(s => s.Car)
                .AsNoTracking()
                .Where(s => s.Date == date)
                .OrderBy(s => s.TimeStart)
                .ToList();
        }
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        LoadSchedule();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new ScheduleEditWindow();
        if (window.ShowDialog() == true)
            LoadSchedule();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgSchedule.SelectedItem is Schedule schedule)
        {
            var window = new ScheduleEditWindow(schedule.Id);
            if (window.ShowDialog() == true)
                LoadSchedule();
        }
        else
        {
            MessageBox.Show("Выберите занятие", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgSchedule.SelectedItem is Schedule schedule)
        {
            if (MessageBox.Show("Удалить занятие?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Schedules.Remove(db.Schedules.Find(schedule.Id)!);
                db.SaveChanges();
                LoadSchedule();
            }
        }
        else
        {
            MessageBox.Show("Выберите занятие", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
