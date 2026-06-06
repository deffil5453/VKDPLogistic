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
    public class FuelListViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private DateTime _startDate;
        private DateTime _endDate;
        private Vehicle _selectedVehicleFilter;
        private ObservableCollection<Vehicle> _vehicles;
        private ObservableCollection<FuelRow> _records;
        private decimal _totalCost;
        private FuelRow _selectedFuelRow;

        public FuelRow SelectedFuelRow
        {
            get { return _selectedFuelRow; }
            set { _selectedFuelRow = value; OnPropertyChanged("SelectedFuelRow"); }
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
        public Vehicle SelectedVehicleFilter
        {
            get { return _selectedVehicleFilter; }
            set { _selectedVehicleFilter = value; OnPropertyChanged("SelectedVehicleFilter"); }
        }
        public ObservableCollection<Vehicle> Vehicles
        {
            get { return _vehicles; }
            set { _vehicles = value; OnPropertyChanged("Vehicles"); }
        }
        public ObservableCollection<FuelRow> Records
        {
            get { return _records; }
            set { _records = value; OnPropertyChanged("Records"); }
        }
        public decimal TotalCost
        {
            get { return _totalCost; }
            set { _totalCost = value; OnPropertyChanged("TotalCost"); }
        }

        public ICommand LoadRecordsCommand { get; set; }
        public ICommand AddRecordCommand { get; set; }
        public ICommand ClearFiltersCommand { get; set; }
        public ICommand EditRecordCommand { get; set; }

        public FuelListViewModel()
        {
            context = new ProgramDbContext();
            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;

            Vehicles = new ObservableCollection<Vehicle>();
            Vehicle allOption = new Vehicle();
            allOption.IdentificationNumber = 0;
            allOption.LicensePlate = "Все автомобили";
            Vehicles.Add(allOption);
            foreach (Vehicle v in context.Vehicles)
            {
                Vehicles.Add(v);
            }
            SelectedVehicleFilter = allOption;

            LoadRecordsCommand = new ProgramCommand(LoadRecords);
            AddRecordCommand = new ProgramCommand(AddRecord);
            ClearFiltersCommand = new ProgramCommand(ClearFilters);
            EditRecordCommand = new ProgramCommand(EditRecord);
            LoadRecords(null);
        }

        private void EditRecord(object parameter)
        {
            if (SelectedFuelRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования");
                return;
            }

            // Ищем сущность по дате и госномеру
            FuelRecord recordToEdit = null;
            foreach (FuelRecord fr in context.FuelRecords.Include(f => f.Trip))
            {
                if (fr.RecordDate.Date == SelectedFuelRow.Date.Date &&
                    fr.Trip.Vehicle != null &&
                    fr.Trip.Vehicle.LicensePlate == SelectedFuelRow.LicensePlate)
                {
                    recordToEdit = fr;
                    break;
                }
            }

            if (recordToEdit == null)
            {
                MessageBox.Show("Не удалось найти запись для редактирования");
                return;
            }

            // ✅ Передаём сущность + контекст в редактор
            var window = new Views.EditFuelWindow();
            window.DataContext = new EditFuelViewModel(recordToEdit, context);
            bool? result = window.ShowDialog();

            // ✅ После редактирования обновляем плоскую строку И уведомляем интерфейс
            if (result == true)
            {
                LoadRecords(null);
                //foreach (FuelRow row in Records)
                //{
                //    if (row.Date.Date == recordToEdit.RecordDate.Date &&
                //        row.LicensePlate == recordToEdit.Trip?.Vehicle?.LicensePlate)
                //    {
                //        row.Date = recordToEdit.RecordDate;
                //        row.LicensePlate = recordToEdit.Trip?.Vehicle?.LicensePlate ?? "";
                //        row.DriverName = GetDriverFullName(recordToEdit.Trip?.Driver);
                //        row.Liters = recordToEdit.LitersAdded;
                //        row.Price = recordToEdit.PricePerLiter;
                //        row.Odometer = recordToEdit.OdometerReading;
                //        row.Total = recordToEdit.LitersAdded * recordToEdit.PricePerLiter;
                //        row.TripRoute = recordToEdit.Trip?.StartLocation + " → " + recordToEdit.Trip?.EndLocation;
                //        break;
                //    }
                //}
                // ✅ КЛЮЧЕВОЕ: принудительно обновляем таблицу
                OnPropertyChanged("Records");
                OnPropertyChanged("TotalCost");
            }
        }

        private void LoadRecords(object parameter)
        {
            Records = new ObservableCollection<FuelRow>();
            TotalCost = 0m;

            var query = context.FuelRecords
                .Include(f => f.Trip)
                    .ThenInclude(t => t.Vehicle)
                .Include(f => f.Trip)
                    .ThenInclude(t => t.Driver);

            var recordsList = new List<FuelRecord>();
            foreach (FuelRecord rec in query)
            {
                recordsList.Add(rec);
            }

            foreach (FuelRecord rec in recordsList)
            {
                if (rec.RecordDate.Date < StartDate.Date) continue;
                if (rec.RecordDate.Date > EndDate.Date.AddDays(1)) continue;

                if (SelectedVehicleFilter != null && SelectedVehicleFilter.IdentificationNumber > 0)
                {
                    if (rec.Trip.VehicleIdentificationNumber != SelectedVehicleFilter.IdentificationNumber) continue;
                }

                FuelRow row = new FuelRow();
                row.Date = rec.RecordDate;
                row.LicensePlate = rec.Trip.Vehicle != null ? rec.Trip.Vehicle.LicensePlate : "";
                row.DriverName = GetDriverFullName(rec.Trip.Driver);
                row.Liters = rec.LitersAdded;
                row.Price = rec.PricePerLiter;
                row.Odometer = rec.OdometerReading;
                row.Total = rec.LitersAdded * rec.PricePerLiter;
                row.TripRoute = rec.Trip.StartLocation + " → " + rec.Trip.EndLocation;

                Records.Add(row);
                TotalCost = TotalCost + row.Total;
            }
        }

        private string GetDriverFullName(Driver driver)
        {
            if (driver == null) return "";
            string result = driver.LastName;
            if (!string.IsNullOrEmpty(driver.FirstName)) result = result + " " + driver.FirstName;
            if (!string.IsNullOrEmpty(driver.MiddleName)) result = result + " " + driver.MiddleName;
            return result;
        }

        private void AddRecord(object parameter)
        {
            AddFuelWindow window = new AddFuelWindow();
            window.DataContext = new AddFuelViewModel();
            bool? result = window.ShowDialog();
            if (result == true) LoadRecords(null);
        }

        private void ClearFilters(object parameter)
        {
            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;
            foreach (Vehicle v in Vehicles)
            {
                if (v.IdentificationNumber == 0)
                {
                    SelectedVehicleFilter = v;
                    break;
                }
            }
            LoadRecords(null);
        }
    }

    public class FuelRow
    {
        public DateTime Date { get; set; }
        public string LicensePlate { get; set; } = "";
        public string DriverName { get; set; } = "";
        public decimal Liters { get; set; }
        public decimal Price { get; set; }
        public decimal Odometer { get; set; }
        public decimal Total { get; set; }
        public string TripRoute { get; set; } = "";
    }
}
