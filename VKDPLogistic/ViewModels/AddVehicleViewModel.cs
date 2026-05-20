using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;
using VKDPLogistic.Views;

namespace VKDPLogistic.ViewModels
{
    public class AddVehicleViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private string _licensePlate;
        private string _brand;
        private string _model;
        private string _category;
        private decimal _currentMileage;
        private string _status;

        public string LicensePlate { get { return _licensePlate; } set { _licensePlate = value; OnPropertyChanged("LicensePlate"); } }
        public string Brand { get { return _brand; } set { _brand = value; OnPropertyChanged("Brand"); } }
        public string Model { get { return _model; } set { _model = value; OnPropertyChanged("Model"); } }
        public string Category { get { return _category; } set { _category = value; OnPropertyChanged("Category"); } }
        public decimal CurrentMileage { get { return _currentMileage; } set { _currentMileage = value; OnPropertyChanged("CurrentMileage"); } }
        public string Status { get { return _status; } set { _status = value; OnPropertyChanged("Status"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public AddVehicleViewModel()
        {
            context = new ProgramDbContext();
            Status = "В работе";
            CurrentMileage = 0m;
            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (string.IsNullOrEmpty(LicensePlate) || string.IsNullOrEmpty(Brand))
            {
                MessageBox.Show("Заполните обязательные поля: Госномер и Марка");
                return;
            }

            Vehicle newVehicle = new Vehicle();
            newVehicle.LicensePlate = LicensePlate.Trim();
            newVehicle.Brand = Brand.Trim();
            newVehicle.Model = Model.Trim();
            newVehicle.Category = Category.Trim();
            newVehicle.CurrentMileage = CurrentMileage;
            newVehicle.Status = Status;
            newVehicle.IsActive = true;

            context.Vehicles.Add(newVehicle);
            context.SaveChanges();

            CloseWindow(true);
        }

        private void OnCancel(object parameter)
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool result)
        {
            Window targetWindow = null;
            foreach (Window w in Application.Current.Windows)
            {
                if (w is AddVehicleWindow)
                {
                    targetWindow = w;
                    break;
                }
            }
            if (targetWindow != null)
            {
                targetWindow.DialogResult = result;
            }
        }
    }
}
