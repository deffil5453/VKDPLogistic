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
using VKDPLogistic.Views;

namespace VKDPLogistic.ViewModels
{
    public class AddTripViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private Driver _selectedDriver;
        private Vehicle _selectedVehicle;
        private MaterialType _selectedMaterial;
        private decimal _tonnage;
        private string _startLocation;
        private string _endLocation;
        private string _purpose;
        private DateTime _departureDate;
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
        public ObservableCollection<Driver> Drivers { get { return _drivers; } set { _drivers = value; OnPropertyChanged("Drivers"); } }
        public ObservableCollection<Vehicle> Vehicles { get { return _vehicles; } set { _vehicles = value; OnPropertyChanged("Vehicles"); } }
        public ObservableCollection<MaterialType> MaterialTypes { get { return _materialTypes; } set { _materialTypes = value; OnPropertyChanged("MaterialTypes"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public AddTripViewModel()
        {
            context = new ProgramDbContext();
            DepartureDate = DateTime.Now;
            Tonnage = 0m;

            // Загружаем справочники в память
            Drivers = new ObservableCollection<Driver>();
            foreach (Driver d in context.Drivers)
            {
                if (d.IsActive == true)
                {
                    Drivers.Add(d);
                }
            }

            Vehicles = new ObservableCollection<Vehicle>();
            foreach (Vehicle v in context.Vehicles)
            {
                if (v.IsActive == true && v.Status == "В работе")
                {
                    Vehicles.Add(v);
                }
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
            if (SelectedDriver == null)
            {
                MessageBox.Show("Выберите водителя");
                return;
            }
            if (SelectedVehicle == null)
            {
                MessageBox.Show("Выберите транспортное средство");
                return;
            }
            if (SelectedMaterial == null)
            {
                MessageBox.Show("Выберите тип груза");
                return;
            }
            if (string.IsNullOrEmpty(StartLocation) || string.IsNullOrEmpty(EndLocation))
            {
                MessageBox.Show("Заполните места отправления и назначения");
                return;
            }
            if (string.IsNullOrEmpty(Purpose))
            {
                MessageBox.Show("Укажите цель поездки");
                return;
            }

            Trip newTrip = new Trip();
            newTrip.DriverIdentificationNumber = SelectedDriver.IdentificationNumber;
            newTrip.VehicleIdentificationNumber = SelectedVehicle.IdentificationNumber;
            newTrip.MaterialTypeId = SelectedMaterial.IdentificationNumber;
            newTrip.Tonnage = Tonnage;
            newTrip.StartLocation = StartLocation.Trim();
            newTrip.EndLocation = EndLocation.Trim();
            newTrip.Purpose = Purpose.Trim();
            newTrip.DepartureTime = DepartureDate;
            newTrip.Status = "Запланирован";

            context.Trips.Add(newTrip);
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
                if (w is AddTripWindow)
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
