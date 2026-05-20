using Microsoft.EntityFrameworkCore;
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
    public class TriplistViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _statusFilter;
        private ObservableCollection<TripRow> _trips;
        private ObservableCollection<string> _statusOptions;
        // В разделе свойств добавьте:
        private TripRow _selectedTrip;

        public TripRow SelectedTrip
        {
            get { return _selectedTrip; }
            set { _selectedTrip = value; OnPropertyChanged("SelectedTrip"); }
        }
        public DateTime StartDate
        {
            get { return _startDate; }
            set { _startDate = value; OnPropertyChanged("StartDate"); }
        }

        public DateTime EndDate
        {
            get { return _endDate; }
            set { _endDate = value; OnPropertyChanged("EndDate"); }
        }

        public string StatusFilter
        {
            get { return _statusFilter; }
            set { _statusFilter = value; OnPropertyChanged("StatusFilter"); }
        }

        public ObservableCollection<TripRow> Trips
        {
            get { return _trips; }
            set { _trips = value; OnPropertyChanged("Trips"); }
        }

        public ObservableCollection<string> StatusOptions
        {
            get { return _statusOptions; }
            set { _statusOptions = value; OnPropertyChanged("StatusOptions"); }
        }

        public ICommand LoadTripsCommand { get; set; }
        public ICommand AddTripCommand { get; set; }
        public ICommand ClearFiltersCommand { get; set; }
        public ICommand EditTripCommand { get; set; }
        public TriplistViewModel()
        {
            context = new ProgramDbContext();

            StartDate = DateTime.Today.AddDays(-7);
            EndDate = DateTime.Today;

            StatusOptions = new ObservableCollection<string>();
            StatusOptions.Add("Все статусы");
            StatusOptions.Add("Запланирован");
            StatusOptions.Add("В пути");
            StatusOptions.Add("Выполнен");
            StatusOptions.Add("Отменён");
            StatusFilter = "Все статусы";

            LoadTripsCommand = new ProgramCommand(LoadTrips);
            AddTripCommand = new ProgramCommand(AddTrip);
            ClearFiltersCommand = new ProgramCommand(ClearFilters);
            EditTripCommand = new ProgramCommand(EditTrip);
            LoadTrips(null);
        }
        private void EditTrip(object parameter)
        {
            if (SelectedTrip == null)
            {
                MessageBox.Show("Выберите рейс для редактирования");
                return;
            }

            // Загружаем полную сущность с привязанными данными для ComboBox
            Trip fullTrip = null;
            foreach (Trip t in context.Trips
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .Include(t => t.MaterialType))
            {
                if (t.IdentificationNumber == SelectedTrip.TripId)
                {
                    fullTrip = t;
                    break;
                }
            }

            if (fullTrip == null) return;

            var window = new Views.EditTripWindow();
            window.DataContext = new EditTripViewModel(fullTrip);
            bool? result = window.ShowDialog();

            if (result == true)
            {
                LoadTrips(null);
            }
        }
        private void LoadTrips(object parameter)
        {
            Trips = new ObservableCollection<TripRow>();

            // Это обязательно для EF Core: без Include навигационные свойства будут null
            var tripsList = new List<Trip>();
            foreach (Trip trip in context.Trips
                .Include(t => t.Vehicle)
                .Include(t => t.Driver)
                .Include(t => t.MaterialType))
            {
                tripsList.Add(trip);
            }

            foreach (Trip trip in tripsList)
            {
                // Фильтр по дате
                if (trip.DepartureTime.Date < StartDate.Date) continue;
                if (trip.DepartureTime.Date > EndDate.Date.AddDays(1)) continue;

                // Фильтр по статусу
                if (StatusFilter != "Все статусы")
                {
                    if (trip.Status != StatusFilter) continue;
                }

                // Формируем строку для таблицы с проверкой на null
                TripRow row = new TripRow();
                row.TripId = trip.IdentificationNumber;
                row.DepartureTime = trip.DepartureTime;
                row.ArrivalTime = trip.ArrivalTime;

                // ✅ Проверка: если водитель не загрузился, пишем "Неизвестно"
                row.DriverName = GetFullName(trip.Driver);

                // ✅ Проверка: если транспорт не загрузился, пишем заглушку
                if (trip.Vehicle != null)
                {
                    row.VehicleInfo = trip.Vehicle.Brand + " " + trip.Vehicle.Model + " (" + trip.Vehicle.LicensePlate + ")";
                }
                else
                {
                    row.VehicleInfo = "Данные не загружены";
                }

                row.StartLocation = trip.StartLocation;
                row.EndLocation = trip.EndLocation;

                // ✅ Проверка: если тип груза не загрузился
                if (trip.MaterialType != null)
                {
                    row.MaterialName = trip.MaterialType.Name;
                }
                else
                {
                    row.MaterialName = "Не указан";
                }

                row.Tonnage = trip.Tonnage;
                row.Purpose = trip.Purpose;
                row.Status = trip.Status;

                Trips.Add(row);
            }
        }

        private string GetFullName(Driver driver)
        {
            if (driver == null) return "";
            string result = driver.LastName;
            if (!string.IsNullOrEmpty(driver.FirstName))
            {
                result = result + " " + driver.FirstName;
            }
            if (!string.IsNullOrEmpty(driver.MiddleName))
            {
                result = result + " " + driver.MiddleName;
            }
            return result;
        }

        private void AddTrip(object parameter)
        {
            AddTripWindow window = new AddTripWindow();
            window.DataContext = new AddTripViewModel();
            bool? result = window.ShowDialog();

            if (result == true)
            {
                LoadTrips(null);
            }
        }

        private void ClearFilters(object parameter)
        {
            StartDate = DateTime.Today.AddDays(-7);
            EndDate = DateTime.Today;
            StatusFilter = "Все статусы";
            LoadTrips(null);
        }
    }
    public class TripRow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public int TripId { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public string DriverName { get; set; } = "";
        public string VehicleInfo { get; set; } = "";
        public string StartLocation { get; set; } = "";
        public string EndLocation { get; set; } = "";
        public string MaterialName { get; set; } = "";
        public decimal Tonnage { get; set; }
        public string Purpose { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
