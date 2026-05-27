using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Windows;

namespace AutoSchool.Windows;

public partial class ReportsWindow : Window
{
    public ReportsWindow()
    {
        InitializeComponent();
        CmbReport.SelectionChanged += CmbReport_SelectionChanged;
    }

    private void CmbReport_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        CmbParam.Items.Clear();
        CmbParam.Visibility = Visibility.Collapsed;

        if (CmbReport.SelectedIndex == 0)
        {
            CmbParam.Visibility = Visibility.Visible;
            CmbParam.Items.Add("Обучается");
            CmbParam.Items.Add("Завершил");
            CmbParam.Items.Add("Отчислен");
            CmbParam.SelectedIndex = 0;
        }
        else if (CmbReport.SelectedIndex == 1 || CmbReport.SelectedIndex == 2)
        {
            CmbParam.Visibility = Visibility.Visible;
            using var db = new AppDbContext();
            foreach (var s in db.Students.AsNoTracking().ToList())
                CmbParam.Items.Add(s);
            CmbParam.DisplayMemberPath = "FullName";
            CmbParam.SelectedValuePath = "Id";
        }
    }

    private void BtnGenerate_Click(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        switch (CmbReport.SelectedIndex)
        {
            case 0:
                var status = CmbParam.Text;
                DgReport.ItemsSource = db.Students
                    .Include(s => s.Category)
                    .AsNoTracking()
                    .Where(s => s.Status == status)
                    .Select(s => new { s.Id, s.FullName, s.GroupName, Category = s.Category.Name, s.StartDate, s.Status })
                    .ToList();
                break;
            case 1:
                if (CmbParam.SelectedValue is int studentId1)
                {
                    DgReport.ItemsSource = db.Grades
                        .Include(g => g.Student)
                        .AsNoTracking()
                        .Where(g => g.StudentId == studentId1)
                        .Select(g => new { g.Id, Student = g.Student.FullName, g.Type, g.Value, g.Date, g.Comment })
                        .ToList();
                }
                break;
            case 2:
                if (CmbParam.SelectedValue is int studentId2)
                {
                    DgReport.ItemsSource = db.Payments
                        .Include(p => p.Student)
                        .AsNoTracking()
                        .Where(p => p.StudentId == studentId2)
                        .Select(p => new { p.Id, Student = p.Student.FullName, p.Amount, p.PaymentDate, p.Type, p.Status })
                        .ToList();
                }
                break;
            case 3:
                DgReport.ItemsSource = db.Instructors
                    .AsNoTracking()
                    .Select(i => new
                    {
                        i.FullName,
                        i.Specialization,
                        i.Status,
                        LessonsCount = db.Schedules.Count(s => s.InstructorId == i.Id)
                    })
                    .ToList();
                break;
            case 4:
                DgReport.ItemsSource = new[]
                {
                    new { Metric = "Всего студентов", Value = db.Students.Count().ToString() },
                    new { Metric = "Обучается", Value = db.Students.Count(s => s.Status == "Обучается").ToString() },
                    new { Metric = "Завершили", Value = db.Students.Count(s => s.Status == "Завершил").ToString() },
                    new { Metric = "Всего инструкторов", Value = db.Instructors.Count().ToString() },
                    new { Metric = "Автомобилей", Value = db.Cars.Count().ToString() },
                    new { Metric = "Всего оплат", Value = db.Payments.Count().ToString() },
                    new { Metric = "Общая сумма оплат", Value = db.Payments.Sum(p => p.Amount).ToString("C") },
                    new { Metric = "Занятий в расписании", Value = db.Schedules.Count().ToString() }
                };
                break;
        }
    }

    private void BtnExport_Click(object sender, RoutedEventArgs e)
    {
        if (DgReport.ItemsSource == null) return;

        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV файлы (*.csv)|*.csv",
            FileName = "report.csv"
        };

        if (dialog.ShowDialog() == true)
        {
            using var writer = new StreamWriter(dialog.FileName, false, System.Text.Encoding.UTF8);
            var items = DgReport.ItemsSource as System.Collections.IEnumerable;
            if (items == null) return;

            bool headerWritten = false;
            foreach (var item in items)
            {
                var props = item.GetType().GetProperties();
                if (!headerWritten)
                {
                    writer.WriteLine(string.Join(";", props.Select(p => p.Name)));
                    headerWritten = true;
                }
                writer.WriteLine(string.Join(";", props.Select(p => p.GetValue(item)?.ToString() ?? "")));
            }

            MessageBox.Show("Отчет экспортирован", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
