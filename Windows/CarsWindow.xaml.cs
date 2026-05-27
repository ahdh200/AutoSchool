using AutoSchool.Data;
using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace AutoSchool.Windows;

public partial class CarsWindow : Window
{
    public CarsWindow()
    {
        InitializeComponent();
        LoadCars();
    }

    private void LoadCars()
    {
        using var db = new AppDbContext();
        DgCars.ItemsSource = db.Cars
            .Include(c => c.Instructor)
            .AsNoTracking()
            .ToList();
    }

    private void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        var query = TxtSearch.Text.Trim().ToLower();
        DgCars.ItemsSource = db.Cars
            .Include(c => c.Instructor)
            .AsNoTracking()
            .Where(c => c.Brand.ToLower().Contains(query) 
                     || c.Model.ToLower().Contains(query) 
                     || c.PlateNumber.ToLower().Contains(query))
            .ToList();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        TxtSearch.Clear();
        LoadCars();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var window = new CarEditWindow();
        if (window.ShowDialog() == true)
            LoadCars();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (DgCars.SelectedItem is Car car)
        {
            var window = new CarEditWindow(car.Id);
            if (window.ShowDialog() == true)
                LoadCars();
        }
        else
        {
            MessageBox.Show("Выберите автомобиль", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (DgCars.SelectedItem is Car car)
        {
            if (MessageBox.Show($"Удалить автомобиль {car.Brand} {car.Model}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using var db = new AppDbContext();
                db.Cars.Remove(db.Cars.Find(car.Id)!);
                db.SaveChanges();
                LoadCars();
            }
        }
        else
        {
            MessageBox.Show("Выберите автомобиль", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
