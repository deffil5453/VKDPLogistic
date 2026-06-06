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
    public class VehicleListViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private ObservableCollection<Vehicle> _vehicles;       // Текущая отображаемая коллекция
        private ObservableCollection<Vehicle> _allVehicles;    // Исходная полная коллекция
        private Vehicle _selectedVehicle;
        private string _searchQuery;                           // Поисковый запрос

        public ObservableCollection<Vehicle> Vehicles
        {
            get { return _vehicles; }
            set { _vehicles = value; OnPropertyChanged("Vehicles"); }
        }

        public Vehicle SelectedVehicle
        {
            get { return _selectedVehicle; }
            set { _selectedVehicle = value; OnPropertyChanged("SelectedVehicle"); }
        }

        public string SearchQuery
        {
            get { return _searchQuery; }
            set
            {
                _searchQuery = value;
                OnPropertyChanged("SearchQuery");
                ApplySearchFilter(); // ✅ Авто-фильтрация при каждом изменении
            }
        }

        public ICommand LoadVehiclesCommand { get; set; }
        public ICommand AddVehicleCommand { get; set; }
        public ICommand DeleteVehicleCommand { get; set; }
        public ICommand EditVehicleCommand { get; set; }
        public ICommand ClearSearchCommand { get; set; } // ✅ Новая команда
        public ICommand ShowHistoryCommand { get; set; }
        public VehicleListViewModel()
        {
            context = new ProgramDbContext();
            LoadVehiclesCommand = new ProgramCommand(LoadVehicles);
            AddVehicleCommand = new ProgramCommand(AddVehicle);
            DeleteVehicleCommand = new ProgramCommand(DeleteVehicle);
            EditVehicleCommand = new ProgramCommand(EditVehicle);
            ClearSearchCommand = new ProgramCommand(ClearSearch); // ✅ Инициализация
            ShowHistoryCommand = new ProgramCommand(ShowHistory);
            LoadVehicles(null);
        }
        private string CalculateMaintenanceStatus(Vehicle v, List<MaintenanceRecord> allMaintenance)
        {
            // 1. Ищем последнюю запись ТО для этого авто
            MaintenanceRecord lastRec = null;
            foreach (MaintenanceRecord rec in allMaintenance)
            {
                if (rec.VehicleIdentificationNumber == v.IdentificationNumber)
                {
                    if (lastRec == null || rec.RecordDate > lastRec.RecordDate)
                    {
                        lastRec = rec;
                    }
                }
            }

            if (lastRec == null) return "⚠️ Не обслуживалось";

            // 2. Определяем плановый интервал в месяцах (из справочника или по умолчанию 6)
            int intervalMonths = 6;
            if (lastRec.ServiceType != null && lastRec.ServiceType.IntervalMonths.HasValue)
            {
                intervalMonths = lastRec.ServiceType.IntervalMonths.Value;
            }

            // 3. Считаем, сколько полных месяцев прошло с последнего ТО
            int monthsPassed = (DateTime.Today.Year - lastRec.RecordDate.Year) * 12 +
                               DateTime.Today.Month - lastRec.RecordDate.Month;

            // 4. Возвращаем статус с эмодзи для цветовой индикации
            if (monthsPassed >= intervalMonths) return "🔴 Просрочено";
            if (monthsPassed >= intervalMonths - 1) return "🟡 Скоро ТО";
            return "🟢 В норме";
        }
        private void ShowHistory(object parameter)
        {
            if (SelectedVehicle == null)
            {
                MessageBox.Show("Выберите автомобиль для просмотра истории ТО");
                return;
            }

            var window = new Views.VehicleMaintenanceHistoryWindow();
            window.Owner = Application.Current.MainWindow; // Модальное окно
            window.DataContext = new VehicleMaintenanceHistoryViewModel(SelectedVehicle, context);
            window.ShowDialog();
        }
        // === Метод фильтрации поиска (явный цикл, без лямбд) ===
        private void ApplySearchFilter()
        {
            if (string.IsNullOrEmpty(SearchQuery))
            {
                // Если поиск пустой — показываем все авто
                Vehicles = new ObservableCollection<Vehicle>(_allVehicles);
                OnPropertyChanged("ActiveVehiclesCount");
                return;
            }

            // Фильтруем коллекцию
            ObservableCollection<Vehicle> filtered = new ObservableCollection<Vehicle>();
            string query = SearchQuery.ToLower();

            foreach (Vehicle v in _allVehicles)
            {
                bool matchesPlate = v.LicensePlate != null && v.LicensePlate.ToLower().Contains(query);
                bool matchesBrand = v.Brand != null && v.Brand.ToLower().Contains(query);
                bool matchesModel = v.Model != null && v.Model.ToLower().Contains(query);

                if (matchesPlate || matchesBrand || matchesModel)
                {
                    filtered.Add(v);
                }
            }

            Vehicles = filtered;
            OnPropertyChanged("ActiveVehiclesCount");
        }

        private void LoadVehicles(object parameter)
        {
            // Загружаем все записи ТО с привязанными видами работ (нужно для расчёта интервалов)
            var allMaintenance = new List<MaintenanceRecord>();
            foreach (var rec in context.MaintenanceRecords.Include(m => m.ServiceType))
            {
                allMaintenance.Add(rec);
            }

            _allVehicles = new ObservableCollection<Vehicle>();
            foreach (Vehicle v in context.Vehicles)
            {
                // ✅ Рассчитываем статус ТО для каждого авто
                v.MaintenanceStatus = CalculateMaintenanceStatus(v, allMaintenance);
                _allVehicles.Add(v);
            }

            // Применяем фильтр поиска (или показываем всё)
            ApplySearchFilter();
        }

        private void AddVehicle(object parameter)
        {
            AddVehicleWindow window = new AddVehicleWindow();
            window.DataContext = new AddVehicleViewModel();
            bool? result = window.ShowDialog();

            if (result == true)
            {
                LoadVehicles(null);
            }
        }

        private void EditVehicle(object parameter)
        {
            if (SelectedVehicle == null)
            {
                MessageBox.Show("Выберите транспортное средство для редактирования");
                return;
            }

            var window = new Views.EditVehicleWindow();

            // ✅ ПЕРЕДАЕМ контекст вторым параметром!
            window.DataContext = new EditVehicleViewModel(SelectedVehicle, context);

            bool? result = window.ShowDialog();

            if (result == true)
            {
                // Так как мы редактировали тот же объект, который лежит в коллекции,
                // и если Vehicle реализует INotifyPropertyChanged, то UI обновится сам.
                // Если нет, можно принудительно уведомить об изменении свойства:
                ApplySearchFilter();
                OnPropertyChanged("Vehicles");
            }
        }

        private void DeleteVehicle(object parameter)
        {
            if (SelectedVehicle == null)
            {
                MessageBox.Show("Выберите транспортное средство для удаления");
                return;
            }

            // Проверка на связанные рейсы через явный цикл
            bool hasTrips = false;
            foreach (Trip t in context.Trips)
            {
                if (t.VehicleIdentificationNumber == SelectedVehicle.IdentificationNumber)
                {
                    hasTrips = true;
                    break;
                }
            }

            if (hasTrips == true)
            {
                MessageBox.Show("Нельзя удалить: транспортное средство используется в выполненных рейсах");
                return;
            }

            context.Vehicles.Remove(SelectedVehicle);
            context.SaveChanges();
            LoadVehicles(null);
            MessageBox.Show("Транспортное средство удалено из справочника");
        }

        private void ClearSearch(object parameter)
        {
            SearchQuery = ""; // ApplySearchFilter вызовется автоматически через сеттер
        }

        public int ActiveVehiclesCount
        {
            get
            {
                int count = 0;
                foreach (Vehicle v in Vehicles)
                {
                    if (v.Status == "В работе")
                    {
                        count = count + 1;
                    }
                }
                return count;
            }
        }
    }

}