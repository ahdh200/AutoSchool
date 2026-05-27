using AutoSchool.Data;
using AutoSchool.Models;
using System.Windows;

namespace AutoSchool.Windows;

public partial class ScheduleEditWindow : Window
{
    private int? _scheduleId;

    public ScheduleEditWindow(int? scheduleId = null)
    {
        InitializeComponent();
        _scheduleId = scheduleId;
        LoadData();

        if (_scheduleId.HasValue)
        {
            LblTitle.Text = "Редактирование занятия";
            LoadSchedule();
        }
        else
        {
            DpDate.SelectedDate = DateTime.Now;
            CmbType.SelectedIndex = 0;
        }
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        CmbInstructor.ItemsSource = db.Instructors.Where(i => i.Status == "Активен").ToList();
        CmbCar.ItemsSource = db.Cars.Where(c => c.Status == "Доступен").ToList();
    }

    private void LoadSchedule()
    {
        using var db = new AppDbContext();
        var schedule = db.Schedules.Find(_scheduleId.Value);
        if (schedule == null) return;

        DpDate.SelectedDate = schedule.Date;
        TxtStart.Text = schedule.TimeStart.ToString(@"hh\:mm");
        TxtEnd.Text = schedule.TimeEnd.ToString(@"hh\:mm");
        CmbType.Text = schedule.Type;
        TxtGroup.Text = schedule.GroupName;
        TxtTopic.Text = schedule.Topic;
        CmbInstructor.SelectedValue = schedule.InstructorId;
        CmbCar.SelectedValue = schedule.CarId;
        TxtClassroom.Text = schedule.Classroom;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (!DpDate.SelectedDate.HasValue || !TimeSpan.TryParse(TxtStart.Text, out var start) || !TimeSpan.TryParse(TxtEnd.Text, out var end))
        {
            MessageBox.Show("Заполните дату и время корректно", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var schedule = _scheduleId.HasValue
            ? db.Schedules.Find(_scheduleId.Value)
            : new Schedule();

        if (schedule == null) return;

        schedule.Date = DpDate.SelectedDate.Value;
        schedule.TimeStart = start;
        schedule.TimeEnd = end;
        schedule.Type = (CmbType.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Теория";
        schedule.GroupName = TxtGroup.Text.Trim();
        schedule.Topic = TxtTopic.Text.Trim();
        schedule.InstructorId = (int?)CmbInstructor.SelectedValue;
        schedule.CarId = (int?)CmbCar.SelectedValue;
        schedule.Classroom = TxtClassroom.Text.Trim();

        if (!_scheduleId.HasValue)
            db.Schedules.Add(schedule);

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
