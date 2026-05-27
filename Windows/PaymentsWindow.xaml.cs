using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class PaymentsWindow : Window
{
    public PaymentsWindow()
    {
        InitializeComponent();
        LoadPayments();
    }

    private void LoadPayments()
    {
        using var db = new AppDbContext();
        DgPayments.ItemsSource = db.Payments
            .Include(p => p.Student)
            .AsNoTracking()
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
    }

    private void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        var query = TxtSearch.Text.Trim().ToLower();
        DgPayments.ItemsSource = db.Payments
            .Include(p => p.Student)
            .AsNoTracking()
            .Where(p => p.Student.FullName.ToLower().Contains(query))
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        TxtSearch.Clear();
        LoadPayments();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new PaymentEditWindow();
        if (window.ShowDialog() == true)
            LoadPayments();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgPayments.SelectedItem is Payment payment)
        {
            var window = new PaymentEditWindow(payment.Id);
            if (window.ShowDialog() == true)
                LoadPayments();
        }
        else
        {
            MessageBox.Show("Выберите оплату", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgPayments.SelectedItem is Payment payment)
        {
            if (MessageBox.Show("Удалить запись об оплате?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Payments.Remove(db.Payments.Find(payment.Id)!);
                db.SaveChanges();
                LoadPayments();
            }
        }
        else
        {
            MessageBox.Show("Выберите оплату", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
