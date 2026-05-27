using AutoSchool.Data;
using AutoSchool.Models;
using System.Windows;

namespace AutoSchool.Windows;

public partial class CarEditWindow : Window
{
    private int? _carId;

    public CarEditWindow(int? carId = null)
    {
        InitializeComponent();
        _carId = carId;
        LoadInstructors();

        if (_carId.HasValue)
        {
            LblTitle.Text = "Редактирование автомобиля";
            LoadCar();
        }
        else
        {
            CmbStatus.SelectedIndex = 0;
        }
    }

    private void LoadInstructors()
    {
        using var db = new AppDbContext();
        CmbInstructor.ItemsSource = db.Instructors.Where(i => i.Status == "Активен").ToList();
    }

    private void LoadCar()
    {
        using var db = new AppDbContext();
        var car = db.Cars.Find(_carId.Value);
        if (car == null) return;

        TxtBrand.Text = car.Brand;
        TxtModel.Text = car.Model;
        TxtPlate.Text = car.PlateNumber;
        TxtYear.Text = car.Year.ToString();
        CmbStatus.Text = car.Status;
        CmbInstructor.SelectedValue = car.InstructorId;
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtBrand.Text) || string.IsNullOrWhiteSpace(TxtModel.Text))
        {
            MessageBox.Show("Заполните марку и модель", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!int.TryParse(TxtYear.Text, out int year))
        {
            MessageBox.Show("Год должен быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        using var db = new AppDbContext();

        var car = _carId.HasValue
            ? db.Cars.Find(_carId.Value)
            : new Car();

        if (car == null) return;

        car.Brand = TxtBrand.Text.Trim();
        car.Model = TxtModel.Text.Trim();
        car.PlateNumber = TxtPlate.Text.Trim();
        car.Year = year;
        car.Status = (CmbStatus.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Доступен";
        car.InstructorId = (int?)CmbInstructor.SelectedValue;

        if (!_carId.HasValue)
            db.Cars.Add(car);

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
