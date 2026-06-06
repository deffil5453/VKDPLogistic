using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class EditTripViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private Trip _editingTrip; // ✅ Сущность, которую редактируем (из общего контекста)

        // Поля формы
        private Driver _selectedDriver;
        private Vehicle _selectedVehicle;
        private MaterialType _selectedMaterial;
        private decimal _tonnage;
        private string _startLocation;
        private string _endLocation;
        private string _purpose;
        private DateTime _departureDate;
        private string _status;
        private ObservableCollection<Driver> _drivers;
        private ObservableCollection<Vehicle> _vehicles;
        private ObservableCollection<MaterialType> _materialTypes;

        public Driver SelectedDriver { get { return _selectedDriver; } set { _selectedDriver = value; OnPropertyChanged("SelectedDriver"); } }
        public Vehicle SelectedVehicle { get { return _selectedVehicle; } set { _selectedVehicle = value; OnPropertyChanged("SelectedVehicle"); } }
        public MaterialType SelectedMaterial { get { return _selectedMaterial; } set { _selectedMaterial = value; OnPropertyChanged("SelectedMaterial"); } }
        public decimal Tonnage { get { return _tonnage; } set { _tonnage = value; OnPropertyChanged("Tonnage"); } }
        public string StartLocation { get { return _startLocation; } set { _startLocation = value; OnPropertyChanged("StartLocation"); } }
        public string EndLocation { get { return _endLocation; } set { _endLocation = value; OnPropertyChanged("EndLocation"); } }
        public string Purpose { get { return _purpose; } set { _purpose = value; OnPropertyChanged("Purpose"); } }
        public DateTime DepartureDate { get { return _departureDate; } set { _departureDate = value; OnPropertyChanged("DepartureDate"); } }
        public string Status { get { return _status; } set { _status = value; OnPropertyChanged("Status"); } }
        public ObservableCollection<Driver> Drivers { get { return _drivers; } set { _drivers = value; OnPropertyChanged("Drivers"); } }
        public ObservableCollection<Vehicle> Vehicles { get { return _vehicles; } set { _vehicles = value; OnPropertyChanged("Vehicles"); } }
        public ObservableCollection<MaterialType> MaterialTypes { get { return _materialTypes; } set { _materialTypes = value; OnPropertyChanged("MaterialTypes"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        // ✅ Конструктор принимает контекст извне
        public EditTripViewModel(Trip tripToEdit, ProgramDbContext sharedContext)
        {
            context = sharedContext; // ✅ Используем общий контекст
            _editingTrip = tripToEdit; // ✅ Эта сущность уже отслеживается

            // Заполняем поля формы
            SelectedDriver = _editingTrip.Driver;
            SelectedVehicle = _editingTrip.Vehicle;
            SelectedMaterial = _editingTrip.MaterialType;
            Tonnage = _editingTrip.Tonnage;
            StartLocation = _editingTrip.StartLocation;
            EndLocation = _editingTrip.EndLocation;
            Purpose = _editingTrip.Purpose;
            DepartureDate = _editingTrip.DepartureTime;
            Status = _editingTrip.Status;

            // Загружаем справочники
            Drivers = new ObservableCollection<Driver>();
            foreach (Driver d in context.Drivers)
            {
                if (d.IsActive == true) Drivers.Add(d);
            }

            Vehicles = new ObservableCollection<Vehicle>();
            foreach (Vehicle v in context.Vehicles)
            {
                if (v.IsActive == true && v.Status == "В работе") Vehicles.Add(v);
            }

            MaterialTypes = new ObservableCollection<MaterialType>();
            foreach (MaterialType m in context.MaterialTypes)
            {
                MaterialTypes.Add(m);
            }

            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (SelectedDriver == null) { MessageBox.Show("Выберите водителя"); return; }
            if (SelectedVehicle == null) { MessageBox.Show("Выберите транспортное средство"); return; }
            if (SelectedMaterial == null) { MessageBox.Show("Выберите тип груза"); return; }
            if (string.IsNullOrEmpty(StartLocation) || string.IsNullOrEmpty(EndLocation))
            {
                MessageBox.Show("Заполните места отправления и назначения");
                return;
            }
            if (string.IsNullOrEmpty(Purpose)) { MessageBox.Show("Укажите цель поездки"); return; }

            // Обновляем свойства отслеживаемой сущности
            _editingTrip.DriverIdentificationNumber = SelectedDriver.IdentificationNumber;
            _editingTrip.VehicleIdentificationNumber = SelectedVehicle.IdentificationNumber;
            _editingTrip.MaterialTypeId = SelectedMaterial.IdentificationNumber;
            _editingTrip.Tonnage = Tonnage;
            _editingTrip.StartLocation = StartLocation.Trim();
            _editingTrip.EndLocation = EndLocation.Trim();
            _editingTrip.Purpose = Purpose.Trim();
            _editingTrip.DepartureTime = DepartureDate;
            _editingTrip.Status = Status;

            context.SaveChanges(); // ✅ Сохраняем через тот же контекст
            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.EditTripWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}