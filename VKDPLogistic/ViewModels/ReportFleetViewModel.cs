using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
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
            if (ReportRows == null || ReportRows.Count == 0)
            {
                MessageBox.Show("Нет данных для печати");
                return;
            }

            // 1. Создаём документ
            FlowDocument doc = new FlowDocument();
            doc.PagePadding = new Thickness(30);
            doc.FontFamily = new FontFamily("Consolas"); // Моноширинный шрифт для таблиц
            doc.FontSize = 10;

            // Заголовок отчёта
            Paragraph title = new Paragraph(new Run("ОТЧЁТ ПО АВТОПАРКУ"));
            title.FontSize = 16;
            title.FontWeight = FontWeights.Bold;
            title.TextAlignment = TextAlignment.Center;
            title.Margin = new Thickness(0, 0, 0, 20);
            doc.Blocks.Add(title);

            Paragraph period = new Paragraph(new Run($"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}"));
            period.TextAlignment = TextAlignment.Center;
            period.Margin = new Thickness(0, 0, 0, 20);
            doc.Blocks.Add(period);

            // Таблица
            Table table = new Table();
            table.CellSpacing = 0;
            table.BorderThickness = new Thickness(1);
            //table. = Brushes.Black;

            // Колонки
            TableColumn col1 = new TableColumn() { Width = new GridLength(1, GridUnitType.Star) };
            TableColumn col2 = new TableColumn() { Width = new GridLength(1.5, GridUnitType.Star) };
            TableColumn col3 = new TableColumn() { Width = new GridLength(0.8, GridUnitType.Star) };
            TableColumn col4 = new TableColumn() { Width = new GridLength(0.9, GridUnitType.Star) };
            TableColumn col5 = new TableColumn() { Width = new GridLength(1, GridUnitType.Star) };
            TableColumn col6 = new TableColumn() { Width = new GridLength(1.2, GridUnitType.Star) };
            table.Columns.Add(col1); table.Columns.Add(col2); table.Columns.Add(col3);
            table.Columns.Add(col4); table.Columns.Add(col5); table.Columns.Add(col6);

            // Заголовки таблицы
            TableRowGroup header = new TableRowGroup();
            TableRow headerRow = new TableRow() { Background = Brushes.LightGray, FontWeight = FontWeights.Bold };
            AddCell(headerRow, "Госномер"); AddCell(headerRow, "Марка/Модель"); AddCell(headerRow, "Рейсов");
            AddCell(headerRow, "Литры"); AddCell(headerRow, "Пробег"); AddCell(headerRow, "Расход");
            header.Rows.Add(headerRow);
            table.RowGroups.Add(header);

            // Данные
            TableRowGroup body = new TableRowGroup();
            foreach (FleetReportRow r in ReportRows)
            {
                TableRow row = new TableRow();
                AddCell(row, r.LicensePlate);
                AddCell(row, r.BrandModel);
                AddCell(row, r.TripCount.ToString());
                AddCell(row, r.FuelLiters.ToString("F1"));
                AddCell(row, r.Mileage.ToString("F1"));
                AddCell(row, r.Consumption100km.ToString("F2"));
                body.Rows.Add(row);
            }
            table.RowGroups.Add(body);
            doc.Blocks.Add(table);

            // Итоги
            doc.Blocks.Add(new Paragraph());
            Paragraph totals = new Paragraph();
            totals.Inlines.Add(new Run($"Итого рейсов: {TotalTrips}\n") { FontWeight = FontWeights.Bold });
            totals.Inlines.Add(new Run($"Итого литров: {TotalLiters:F1}") { FontWeight = FontWeights.Bold });
            doc.Blocks.Add(totals);

            // 2. Диалог печати
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                IDocumentPaginatorSource idpSource = doc;
                printDialog.PrintDocument(idpSource.DocumentPaginator, "FleetReport_" + DateTime.Now.ToString("yyyyMMdd"));
                MessageBox.Show("✅ Отчёт отправлен на печать!", "Печать", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Вспомогательный метод для ячеек таблицы
        private void AddCell(TableRow row, string content)
        {
            TableCell cell = new TableCell(new Paragraph(new Run(content)));
            cell.BorderThickness = new Thickness(1);
            cell.Padding = new Thickness(5);
            cell.TextAlignment = TextAlignment.Center;
            row.Cells.Add(cell);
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
