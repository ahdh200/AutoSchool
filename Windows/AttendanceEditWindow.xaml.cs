using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class AttendanceEditWindow : Window
{
    private int? _attendanceId;

    public AttendanceEditWindow(int? attendanceId = null)
    {
        InitializeComponent();
        _attendanceId = attendanceId;
        LoadData();

        if (_attendanceId.HasValue)
        {
            LblTitle.Text = "Редактирование посещаемости";
            LoadAttendance();
        }
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        CmbStudent.ItemsSource = db.Students.ToList();
        CmbSchedule.ItemsSource = db.Schedules
            .Include(s => s.Instructor)
            .OrderByDescending(s => s.Date)
            .Take(50)
            .ToList();
    }

    private void LoadAttendance()
    {
        using var db = new AppDbContext();
        var attendance = db.Attendances.Find(_attendanceId.Value);
        if (attendance == null) return;

        CmbStudent.SelectedValue = attendance.StudentId;
        CmbSchedule.SelectedValue = attendance.ScheduleId;
        ChkPresent.IsChecked = attendance.IsPresent;
        TxtComment.Text = attendance.Comment;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (CmbStudent.SelectedValue == null || CmbSchedule.SelectedValue == null)
        {
            MessageBox.Show("Выберите студента и занятие", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var attendance = _attendanceId.HasValue
            ? db.Attendances.Find(_attendanceId.Value)
            : new Attendance();

        if (attendance == null) return;

        attendance.StudentId = (int)CmbStudent.SelectedValue;
        attendance.ScheduleId = (int)CmbSchedule.SelectedValue;
        attendance.IsPresent = ChkPresent.IsChecked ?? false;
        attendance.Comment = TxtComment.Text.Trim();

        if (!_attendanceId.HasValue)
            db.Attendances.Add(attendance);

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
