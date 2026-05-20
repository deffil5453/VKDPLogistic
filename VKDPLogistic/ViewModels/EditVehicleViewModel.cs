using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class EditVehicleViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private Vehicle _editingVehicle;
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

        public EditVehicleViewModel(Vehicle vehicleToEdit)
        {
            context = new ProgramDbContext();
            _editingVehicle = vehicleToEdit;

            // Заполняем поля данными из редактируемой записи
            LicensePlate = _editingVehicle.LicensePlate;
            Brand = _editingVehicle.Brand;
            Model = _editingVehicle.Model;
            Category = _editingVehicle.Category;
            CurrentMileage = _editingVehicle.CurrentMileage;
            Status = _editingVehicle.Status;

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

            // Обновляем свойства отслеживаемой сущности
            _editingVehicle.LicensePlate = LicensePlate.Trim();
            _editingVehicle.Brand = Brand.Trim();
            _editingVehicle.Model = Model.Trim();
            _editingVehicle.Category = Category.Trim();
            _editingVehicle.CurrentMileage = CurrentMileage;
            _editingVehicle.Status = Status;

            context.SaveChanges();
            CloseWindow(true);
        }

        private void OnCancel(object parameter)
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool result)
        {
            foreach (System.Windows.Window w in Application.Current.Windows)
            {
                if (w is Views.EditVehicleWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}
