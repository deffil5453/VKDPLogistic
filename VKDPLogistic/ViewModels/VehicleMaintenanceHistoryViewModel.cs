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

namespace VKDPLogistic.ViewModels
{
    public class VehicleMaintenanceHistoryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private Vehicle _selectedVehicle;
        private DateTime _startDate;
        private DateTime _endDate;
        private ObservableCollection<MaintenanceHistoryRow> _records;
        private decimal _totalCost;

        public Vehicle SelectedVehicle
        {
            get { return _selectedVehicle; }
            set { _selectedVehicle = value; OnPropertyChanged("SelectedVehicle"); }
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

        public ObservableCollection<MaintenanceHistoryRow> Records
        {
            get { return _records; }
            set { _records = value; OnPropertyChanged("Records"); }
        }

        public decimal TotalCost
        {
            get { return _totalCost; }
            set { _totalCost = value; OnPropertyChanged("TotalCost"); }
        }

        public ICommand LoadCommand { get; set; }
        public ICommand CloseCommand { get; set; }

        public VehicleMaintenanceHistoryViewModel(Vehicle vehicle, ProgramDbContext sharedContext)
        {
            context = sharedContext;
            SelectedVehicle = vehicle;
            StartDate = DateTime.Today.AddYears(-2); // По умолчанию: последние 2 года
            EndDate = DateTime.Today;

            LoadCommand = new ProgramCommand(LoadHistory);
            CloseCommand = new ProgramCommand(CloseWindow);

            LoadHistory(null);
        }

        private void LoadHistory(object parameter)
        {
            Records = new ObservableCollection<MaintenanceHistoryRow>();
            _totalCost = 0m;

            // Загружаем записи ТО для выбранного авто с привязанными данными
            var query = context.MaintenanceRecords
                .Include(m => m.ServiceType)
                .Where(m => m.VehicleIdentificationNumber == SelectedVehicle.IdentificationNumber);

            foreach (MaintenanceRecord rec in query)
            {
                // Фильтр по дате
                if (rec.RecordDate.Date < StartDate.Date) continue;
                if (rec.RecordDate.Date > EndDate.Date.AddDays(1)) continue;

                MaintenanceHistoryRow row = new MaintenanceHistoryRow();
                row.RecordId = rec.IdentificationNumber;
                row.RecordDate = rec.RecordDate;
                row.ServiceTypeName = rec.ServiceType?.Name ?? rec.Type; // Показываем название из справочника или текст
                row.Description = rec.Description;
                row.EstimatedCost = rec.EstimatedCost;
                row.ActualCost = rec.ActualCost;
                row.CompletionStatus = rec.CompletionStatus;
                row.OdometerAtService = 0m; // Если нужно, можно добавить поле в модель

                Records.Add(row);
                _totalCost = _totalCost + rec.ActualCost;
            }

            OnPropertyChanged("TotalCost");
        }

        private void CloseWindow(object parameter)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.VehicleMaintenanceHistoryWindow)
                {
                    w.Close();
                    return;
                }
            }
        }
    }

    // Плоский класс для отображения в DataGrid
    public class MaintenanceHistoryRow
    {
        public int RecordId { get; set; }
        public DateTime RecordDate { get; set; }
        public string ServiceTypeName { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal EstimatedCost { get; set; }
        public decimal ActualCost { get; set; }
        public string CompletionStatus { get; set; } = "";
        public decimal OdometerAtService { get; set; }
    }
}
