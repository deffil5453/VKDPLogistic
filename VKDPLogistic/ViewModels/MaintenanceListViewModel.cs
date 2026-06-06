using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class MaintenanceListViewModel : INotifyPropertyChanged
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
        private ObservableCollection<MaintenanceRow> _records = new ObservableCollection<MaintenanceRow>();
        private decimal _totalActualCost;
        private MaintenanceRow _selectedRecord;

        public MaintenanceRow SelectedRecord
        {
            get { return _selectedRecord; }
            set { _selectedRecord = value; OnPropertyChanged("SelectedRecord"); }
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
        public ObservableCollection<MaintenanceRow> Records
        {
            get { return _records; }
            set { _records = value; OnPropertyChanged("Records"); }
        }
        public decimal TotalActualCost
        {
            get { return _totalActualCost; }
            set { _totalActualCost = value; OnPropertyChanged("TotalActualCost"); }
        }

        public ICommand LoadCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ClearFiltersCommand { get; set; }

        public MaintenanceListViewModel()
        {
            context = new ProgramDbContext();
            StartDate = DateTime.Today.AddDays(-90);
            EndDate = DateTime.Today;

            Vehicles = new ObservableCollection<Vehicle>();
            Vehicle allOption = new Vehicle();
            allOption.IdentificationNumber = 0;
            allOption.LicensePlate = "Все автомобили";
            Vehicles.Add(allOption);
            foreach (Vehicle v in context.Vehicles)
            {
                if (v.IsActive == true) Vehicles.Add(v);
            }
            SelectedVehicleFilter = allOption;

            LoadCommand = new ProgramCommand(LoadRecords);
            AddCommand = new ProgramCommand(AddRecord);
            EditCommand = new ProgramCommand(EditRecord);
            DeleteCommand = new ProgramCommand(DeleteRecord);
            ClearFiltersCommand = new ProgramCommand(ClearFilters);

            LoadRecords(null);
        }

        private void LoadRecords(object parameter)
        {
            try
            {
                Records.Clear();
                _totalActualCost = 0m;

                var query = context.MaintenanceRecords.Include(m => m.Vehicle);

                foreach (MaintenanceRecord rec in query)
                {
                    if (rec.RecordDate.Date < StartDate.Date) continue;
                    if (rec.RecordDate.Date > EndDate.Date.AddDays(1)) continue;
                    if (SelectedVehicleFilter != null && SelectedVehicleFilter.IdentificationNumber > 0)
                    {
                        if (rec.VehicleIdentificationNumber != SelectedVehicleFilter.IdentificationNumber) continue;
                    }

                    MaintenanceRow row = new MaintenanceRow();
                    row.RecordId = rec.IdentificationNumber;
                    row.RecordDate = rec.RecordDate;
                    row.LicensePlate = rec.Vehicle != null ? rec.Vehicle.LicensePlate : "";
                    row.Type = rec.Type;
                    row.Description = rec.Description;
                    row.EstimatedCost = rec.EstimatedCost;
                    row.ActualCost = rec.ActualCost;
                    row.CompletionStatus = rec.CompletionStatus;

                    Records.Add(row);
                    _totalActualCost = _totalActualCost + rec.ActualCost;
                }

                OnPropertyChanged("TotalActualCost");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ Ошибка загрузки ТО: {ex.Message}");
                Records.Clear();
            }
        }

        private void AddRecord(object parameter)
        {
            var window = new Views.AddMaintenanceWindow();
            window.DataContext = new AddMaintenanceViewModel();
            bool? result = window.ShowDialog();
            if (result == true) LoadRecords(null);
        }

        private void EditRecord(object parameter)
        {
            if (SelectedRecord == null)
            {
                MessageBox.Show("Выберите запись для редактирования");
                return;
            }

            // Ищем сущность по ID из плоской строки
            MaintenanceRecord recordToEdit = null;
            foreach (MaintenanceRecord rec in context.MaintenanceRecords)
            {
                if (rec.IdentificationNumber == SelectedRecord.RecordId)
                {
                    recordToEdit = rec;
                    break;
                }
            }

            if (recordToEdit == null)
            {
                MessageBox.Show("Не удалось загрузить данные записи");
                return;
            }

            // ✅ Передаём сущность + контекст в редактор
            var window = new Views.EditMaintenanceWindow();
            window.DataContext = new EditMaintenanceViewModel(recordToEdit, context);
            bool? result = window.ShowDialog();

            // ✅ После редактирования обновляем плоскую строку И уведомляем интерфейс
            if (result == true)
            {
                LoadRecords(null);
                //foreach (MaintenanceRow row in Records)
                //{
                //    if (row.RecordId == recordToEdit.IdentificationNumber)
                //    {
                //        row.RecordDate = recordToEdit.RecordDate;
                //        row.LicensePlate = recordToEdit.Vehicle?.LicensePlate ?? "";
                //        row.Type = recordToEdit.Type;
                //        row.Description = recordToEdit.Description;
                //        row.EstimatedCost = recordToEdit.EstimatedCost;
                //        row.ActualCost = recordToEdit.ActualCost;
                //        row.CompletionStatus = recordToEdit.CompletionStatus;
                //        break;
                //    }
                //}
                // ✅ КЛЮЧЕВОЕ: принудительно обновляем таблицу
                OnPropertyChanged("Records");
                OnPropertyChanged("TotalActualCost");
            }
        }

        private void DeleteRecord(object parameter)
        {
            if (SelectedRecord == null)
            {
                MessageBox.Show("Выберите запись для удаления");
                return;
            }

            MaintenanceRecord recordToDelete = null;
            foreach (MaintenanceRecord rec in context.MaintenanceRecords)
            {
                if (rec.IdentificationNumber == SelectedRecord.RecordId)
                {
                    recordToDelete = rec;
                    break;
                }
            }

            if (recordToDelete == null)
            {
                MessageBox.Show("Не удалось найти запись для удаления");
                return;
            }

            context.MaintenanceRecords.Remove(recordToDelete);
            context.SaveChanges();
            LoadRecords(null);
            MessageBox.Show("Запись о ТО удалена");
        }

        private void ClearFilters(object parameter)
        {
            StartDate = DateTime.Today.AddDays(-90);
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

    public class MaintenanceRow
    {
        public int RecordId { get; set; }
        public DateTime RecordDate { get; set; }
        public string LicensePlate { get; set; } = "";
        public string Type { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal EstimatedCost { get; set; }
        public decimal ActualCost { get; set; }
        public string CompletionStatus { get; set; } = "";
    }
}
