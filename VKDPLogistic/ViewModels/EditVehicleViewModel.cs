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
        private Vehicle _editingVehicle; // ✅ Ссылка на тот же объект, что в таблице

        // Поля формы
        private string _licensePlate;
        private string _brand;
        private string _model;
        private string _category;
        private decimal _currentMileage;
        private string _status;

        // ✅ Сеттеры теперь обновляют и ViewModel, и сущность в таблице
        public string LicensePlate
        {
            get { return _licensePlate; }
            set
            {
                _licensePlate = value;
                OnPropertyChanged("LicensePlate");
                if (_editingVehicle != null) _editingVehicle.LicensePlate = value; // Мгновенное обновление
            }
        }
        public string Brand
        {
            get { return _brand; }
            set
            {
                _brand = value;
                OnPropertyChanged("Brand");
                if (_editingVehicle != null) _editingVehicle.Brand = value; // Мгновенное обновление
            }
        }
        public string Model
        {
            get { return _model; }
            set
            {
                _model = value;
                OnPropertyChanged("Model");
                if (_editingVehicle != null) _editingVehicle.Model = value; // Мгновенное обновление
            }
        }
        public string Category
        {
            get { return _category; }
            set
            {
                _category = value;
                OnPropertyChanged("Category");
                if (_editingVehicle != null) _editingVehicle.Category = value; // Мгновенное обновление
            }
        }
        public decimal CurrentMileage
        {
            get { return _currentMileage; }
            set
            {
                _currentMileage = value;
                OnPropertyChanged("CurrentMileage");
                if (_editingVehicle != null) _editingVehicle.CurrentMileage = value; // Мгновенное обновление
            }
        }
        public string Status
        {
            get { return _status; }
            set
            {
                _status = value;
                OnPropertyChanged("Status");
                if (_editingVehicle != null) _editingVehicle.Status = value; // Мгновенное обновление
            }
        }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditVehicleViewModel(Vehicle vehicleToEdit, ProgramDbContext sharedContext)
        {
            context = sharedContext;
            _editingVehicle = vehicleToEdit; // ✅ Тот же объект

            // Заполняем поля (при этом сработают сеттеры и обновят сущность начальными значениями)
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

            // Сущность уже обновлена через сеттеры свойств выше!
            // Просто сохраняем изменения в БД
            try
            {
                context.SaveChanges();
                MessageBox.Show("Изменения сохранены");
                CloseWindow(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void OnCancel(object parameter)
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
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
