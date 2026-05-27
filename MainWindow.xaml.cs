using AutoSchool.Data;
using AutoSchool.Windows;
using System.Windows;

namespace AutoSchool;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
    }

    private void BtnStudents_Click(object sender, RoutedEventArgs e)
    {
        new StudentsWindow().ShowDialog();
    }

    private void BtnInstructors_Click(object sender, RoutedEventArgs e)
    {
        new InstructorsWindow().ShowDialog();
    }

    private void BtnCars_Click(object sender, RoutedEventArgs e)
    {
        new CarsWindow().ShowDialog();
    }

    private void BtnCourses_Click(object sender, RoutedEventArgs e)
    {
        new CoursesWindow().ShowDialog();
    }

    private void BtnSchedule_Click(object sender, RoutedEventArgs e)
    {
        new ScheduleWindow().ShowDialog();
    }

    private void BtnPayments_Click(object sender, RoutedEventArgs e)
    {
        new PaymentsWindow().ShowDialog();
    }

    private void BtnGrades_Click(object sender, RoutedEventArgs e)
    {
        new GradesWindow().ShowDialog();
    }

    private void BtnAttendance_Click(object sender, RoutedEventArgs e)
    {
        new AttendanceWindow().ShowDialog();
    }

    private void BtnReports_Click(object sender, RoutedEventArgs e)
    {
        new ReportsWindow().ShowDialog();
    }
}
