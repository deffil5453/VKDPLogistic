using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class EditMaintenanceViewModel : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private MaintenanceRecord _editingRecord;
        private Vehicle _selectedVehicle;
        private DateTime _recordDate;
        private string _type;
        private string _description;
        private decimal _estimatedCost;
        private decimal _actualCost;
        private ObservableCollection<Vehicle> _vehicles;

        public Vehicle SelectedVehicle { get { return _selectedVehicle; } set { _selectedVehicle = value; OnPropertyChanged("SelectedVehicle"); } }
        public DateTime RecordDate { get { return _recordDate; } set { _recordDate = value; OnPropertyChanged("RecordDate"); } }
        public string Type { get { return _type; } set { _type = value; OnPropertyChanged("Type"); } }
        public string Description { get { return _description; } set { _description = value; OnPropertyChanged("Description"); } }
        public decimal EstimatedCost { get { return _estimatedCost; } set { _estimatedCost = value; OnPropertyChanged("EstimatedCost"); } }
        public decimal ActualCost { get { return _actualCost; } set { _actualCost = value; OnPropertyChanged("ActualCost"); } }
        public ObservableCollection<Vehicle> Vehicles { get { return _vehicles; } set { _vehicles = value; OnPropertyChanged("Vehicles"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditMaintenanceViewModel(MaintenanceRecord recordToEdit)
        {
            context = new ProgramDbContext();
            _editingRecord = recordToEdit;

            // Заполняем поля данными из редактируемой записи
            SelectedVehicle = _editingRecord.Vehicle;
            RecordDate = _editingRecord.RecordDate;
            Type = _editingRecord.Type;
            Description = _editingRecord.Description;
            EstimatedCost = _editingRecord.EstimatedCost;
            ActualCost = _editingRecord.ActualCost;

            // Загружаем список транспорта
            Vehicles = new ObservableCollection<Vehicle>();
            foreach (Vehicle v in context.Vehicles)
            {
                if (v.IsActive == true) Vehicles.Add(v);
            }

            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (SelectedVehicle == null)
            {
                MessageBox.Show("Выберите автомобиль");
                return;
            }
            if (string.IsNullOrEmpty(Type))
            {
                MessageBox.Show("Укажите тип работ");
                return;
            }

            // Обновляем свойства отслеживаемой сущности
            _editingRecord.VehicleIdentificationNumber = SelectedVehicle.IdentificationNumber;
            _editingRecord.RecordDate = RecordDate;
            _editingRecord.Type = Type.Trim();
            _editingRecord.Description = Description.Trim();
            _editingRecord.EstimatedCost = EstimatedCost;
            _editingRecord.ActualCost = ActualCost;

            context.SaveChanges();
            CloseWindow(true);
        }

        private void OnCancel(object parameter)
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.EditMaintenanceWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}
