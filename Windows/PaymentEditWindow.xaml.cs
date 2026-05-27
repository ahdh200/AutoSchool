using AutoSchool.Data;
using AutoSchool.Models;
using System.Windows;

namespace AutoSchool.Windows;

public partial class PaymentEditWindow : Window
{
    private int? _paymentId;

    public PaymentEditWindow(int? paymentId = null)
    {
        InitializeComponent();
        _paymentId = paymentId;
        LoadStudents();

        if (_paymentId.HasValue)
        {
            LblTitle.Text = "Редактирование оплаты";
            LoadPayment();
        }
        else
        {
            DpDate.SelectedDate = DateTime.Now;
            CmbType.SelectedIndex = 0;
            CmbStatus.SelectedIndex = 0;
        }
    }

    private void LoadStudents()
    {
        using var db = new AppDbContext();
        CmbStudent.ItemsSource = db.Students.ToList();
    }

    private void LoadPayment()
    {
        using var db = new AppDbContext();
        var payment = db.Payments.Find(_paymentId.Value);
        if (payment == null) return;

        CmbStudent.SelectedValue = payment.StudentId;
        TxtAmount.Text = payment.Amount.ToString();
        DpDate.SelectedDate = payment.PaymentDate;
        CmbType.Text = payment.Type;
        CmbStatus.Text = payment.Status;
        TxtComment.Text = payment.Comment;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (CmbStudent.SelectedValue == null || !decimal.TryParse(TxtAmount.Text, out decimal amount))
        {
            MessageBox.Show("Выберите студента и введите корректную сумму", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var payment = _paymentId.HasValue
            ? db.Payments.Find(_paymentId.Value)
            : new Payment();

        if (payment == null) return;

        payment.StudentId = (int)CmbStudent.SelectedValue;
        payment.Amount = amount;
        payment.PaymentDate = DpDate.SelectedDate ?? DateTime.Now;
        payment.Type = (CmbType.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Наличные";
        payment.Status = (CmbStatus.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Оплачено";
        payment.Comment = TxtComment.Text.Trim();

        if (!_paymentId.HasValue)
            db.Payments.Add(payment);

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
