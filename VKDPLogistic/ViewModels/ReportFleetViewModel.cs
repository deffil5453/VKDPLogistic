using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class ReportFleetViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private DateTime _startDate;
        private DateTime _endDate;
        private Vehicle _selectedVehicle;
        private ObservableCollection<Vehicle> _vehicles;
        private ObservableCollection<FleetReportRow> _reportRows;
        private decimal _totalLiters;
        private int _totalTrips;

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

        public Vehicle SelectedVehicle
        {
            get { return _selectedVehicle; }
            set { _selectedVehicle = value; OnPropertyChanged("SelectedVehicle"); }
        }

        public ObservableCollection<Vehicle> Vehicles
        {
            get { return _vehicles; }
            set { _vehicles = value; OnPropertyChanged("Vehicles"); }
        }

        public ObservableCollection<FleetReportRow> ReportRows
        {
            get { return _reportRows; }
            set { _reportRows = value; OnPropertyChanged("ReportRows"); }
        }

        public decimal TotalLiters
        {
            get { return _totalLiters; }
            set { _totalLiters = value; OnPropertyChanged("TotalLiters"); }
        }

        public int TotalTrips
        {
            get { return _totalTrips; }
            set { _totalTrips = value; OnPropertyChanged("TotalTrips"); }
        }

        public ICommand GenerateCommand { get; set; }
        public ICommand ClearCommand { get; set; }
        public ICommand ExportCommand { get; set; }

        public ReportFleetViewModel()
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
                if (v.IsActive == true) Vehicles.Add(v);
            }
            SelectedVehicle = allOption;

            GenerateCommand = new ProgramCommand(GenerateReport);
            ClearCommand = new ProgramCommand(ClearFilters);
            ExportCommand = new ProgramCommand(ExportReport);

            GenerateReport(null);
        }

        private void GenerateReport(object parameter)
        {
            ReportRows = new ObservableCollection<FleetReportRow>();
            _totalLiters = 0m;
            _totalTrips = 0;

            // Загружаем заправки с привязанными рейсами и авто
            var fuelList = new System.Collections.Generic.List<FuelRecord>();
            foreach (FuelRecord fr in context.FuelRecords.Include(f => f.Trip).ThenInclude(t => t.Vehicle))
            {
                fuelList.Add(fr);
            }

            // Перебираем каждый автомобиль и считаем показатели вручную
            foreach (Vehicle v in context.Vehicles)
            {
                if (SelectedVehicle.IdentificationNumber > 0 && v.IdentificationNumber != SelectedVehicle.IdentificationNumber)
                {
                    continue;
                }

                FleetReportRow row = new FleetReportRow();
                row.LicensePlate = v.LicensePlate;
                row.BrandModel = v.Brand + " " + v.Model;

                decimal vehicleLiters = 0m;
                int vehicleTrips = 0;
                decimal minOdo = 0m;
                decimal maxOdo = 0m;
                bool hasData = false;

                // Считаем топливо и пробег по одометру
                foreach (FuelRecord fr in fuelList)
                {
                    if (fr.Trip != null && fr.Trip.VehicleIdentificationNumber == v.IdentificationNumber)
                    {
                        if (fr.RecordDate.Date >= StartDate.Date && fr.RecordDate.Date <= EndDate.Date.AddDays(1))
                        {
                            vehicleLiters = vehicleLiters + fr.LitersAdded;

                            // ✅ Инициализируем min/max только при первой найденной записи
                            if (hasData == false)
                            {
                                minOdo = fr.OdometerReading;
                                maxOdo = fr.OdometerReading;
                                hasData = true;
                            }
                            else
                            {
                                if (fr.OdometerReading < minOdo) minOdo = fr.OdometerReading;
                                if (fr.OdometerReading > maxOdo) maxOdo = fr.OdometerReading;
                            }
                        }
                    }
                }

                // Считаем количество рейсов
                foreach (Trip t in context.Trips)
                {
                    if (t.VehicleIdentificationNumber == v.IdentificationNumber)
                    {
                        if (t.DepartureTime.Date >= StartDate.Date && t.DepartureTime.Date <= EndDate.Date.AddDays(1))
                        {
                            vehicleTrips = vehicleTrips + 1;
                        }
                    }
                }

                row.FuelLiters = vehicleLiters;
                row.TripCount = vehicleTrips;

                // ✅ Расчёт пробега и расхода только если есть данные о заправках
                if (hasData == true)
                {
                    decimal mileage = maxOdo - minOdo;
                    row.Mileage = mileage > 0m ? mileage : 0m;

                    if (mileage > 0m)
                    {
                        row.Consumption100km = (vehicleLiters / mileage) * 100m;
                    }
                    else
                    {
                        row.Consumption100km = 0m;
                    }
                }
                else
                {
                    row.Mileage = 0m;
                    row.Consumption100km = 0m;
                }

                // Добавляем в отчёт только если есть активность
                if (hasData == true || vehicleTrips > 0)
                {
                    ReportRows.Add(row);
                    _totalLiters = _totalLiters + vehicleLiters;
                    _totalTrips = _totalTrips + vehicleTrips;
                }
            }

            OnPropertyChanged("TotalLiters");
            OnPropertyChanged("TotalTrips");
        }

        private void ClearFilters(object parameter)
        {
            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;
            foreach (Vehicle v in Vehicles)
            {
                if (v.IdentificationNumber == 0)
                {
                    SelectedVehicle = v;
                    break;
                }
            }
            GenerateReport(null);
        }

        private void ExportReport(object parameter)
        {
            if (ReportRows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            StringBuilder csv = new StringBuilder();
            csv.AppendLine("Госномер;Марка/Модель;Рейсов;Литры;Пробег (км);Расход л/100км");

            foreach (FleetReportRow r in ReportRows)
            {
                string line = r.LicensePlate + ";";
                line = line + r.BrandModel + ";";
                line = line + r.TripCount.ToString() + ";";
                line = line + r.FuelLiters.ToString("F1") + ";";
                line = line + r.Mileage.ToString("F1") + ";";
                line = line + r.Consumption100km.ToString("F2");
                csv.AppendLine(line);
            }

            string filePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "FleetReport_" + DateTime.Now.ToString("yyyyMMdd") + ".csv");

            File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
            MessageBox.Show("Отчёт сохранён: " + filePath);
        }
        public class FleetReportRow
        {
            public string LicensePlate { get; set; } = "";
            public string BrandModel { get; set; } = "";
            public int TripCount { get; set; }
            public decimal FuelLiters { get; set; }
            public decimal Mileage { get; set; }
            public decimal Consumption100km { get; set; }
        }
    }
}
