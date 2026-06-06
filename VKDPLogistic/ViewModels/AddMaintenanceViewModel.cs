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
    public class AddMaintenanceViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private Vehicle _selectedVehicle;
        private ServiceType _selectedServiceType; // ✅ Новое свойство
        private DateTime _recordDate;
        private string _type;
        private string _description;
        private decimal _estimatedCost;
        private decimal _actualCost;
        private ObservableCollection<Vehicle> _vehicles;
        private ObservableCollection<ServiceType> _serviceTypes; // ✅ Новый список

        public Vehicle SelectedVehicle { get { return _selectedVehicle; } set { _selectedVehicle = value; OnPropertyChanged("SelectedVehicle"); } }
        public ServiceType SelectedServiceType { get { return _selectedServiceType; } set { _selectedServiceType = value; OnPropertyChanged("SelectedServiceType"); } } // ✅
        public DateTime RecordDate { get { return _recordDate; } set { _recordDate = value; OnPropertyChanged("RecordDate"); } }
        public string Type { get { return _type; } set { _type = value; OnPropertyChanged("Type"); } }
        public string Description { get { return _description; } set { _description = value; OnPropertyChanged("Description"); } }
        public decimal EstimatedCost { get { return _estimatedCost; } set { _estimatedCost = value; OnPropertyChanged("EstimatedCost"); } }
        public decimal ActualCost { get { return _actualCost; } set { _actualCost = value; OnPropertyChanged("ActualCost"); } }
        public ObservableCollection<Vehicle> Vehicles { get { return _vehicles; } set { _vehicles = value; OnPropertyChanged("Vehicles"); } }
        public ObservableCollection<ServiceType> ServiceTypes { get { return _serviceTypes; } set { _serviceTypes = value; OnPropertyChanged("ServiceTypes"); } } // ✅

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public AddMaintenanceViewModel()
        {
            context = new ProgramDbContext();
            RecordDate = DateTime.Now;
            EstimatedCost = 0m;
            ActualCost = 0m;

            // Загружаем список транспорта
            Vehicles = new ObservableCollection<Vehicle>();
            foreach (Vehicle v in context.Vehicles)
            {
                if (v.IsActive == true) Vehicles.Add(v);
            }

            // ✅ Загружаем список видов работ ТО
            ServiceTypes = new ObservableCollection<ServiceType>();
            foreach (ServiceType s in context.ServiceTypes)
            {
                ServiceTypes.Add(s);
            }

            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (SelectedVehicle == null) { MessageBox.Show("Выберите автомобиль"); return; }

            // ✅ ИЗМЕНЕНА ВАЛИДАЦИЯ: проверяем, что выбран вид работ ИЛИ введён текст
            if (SelectedServiceType == null && string.IsNullOrEmpty(Type))
            {
                MessageBox.Show("Выберите вид работ из справочника или укажите тип работ текстом");
                return;
            }

            MaintenanceRecord newRecord = new MaintenanceRecord();
            newRecord.VehicleIdentificationNumber = SelectedVehicle.IdentificationNumber;

            // ✅ Сохраняем связь с видом работ и определяем тип
            if (SelectedServiceType != null)
            {
                newRecord.ServiceTypeId = SelectedServiceType.IdentificationNumber;
                // Если выбран вид работ из справочника, используем его название как тип
                newRecord.Type = SelectedServiceType.Name;
            }
            //else
            //{
            //    // Если не выбран справочник, используем ручной ввод
            //    newRecord.Type = Type?.Trim() ?? "";
            //    newRecord.ServiceTypeId = null;
            //}

            newRecord.RecordDate = RecordDate;
            newRecord.Description = Description?.Trim() ?? "";
            newRecord.EstimatedCost = EstimatedCost;
            newRecord.ActualCost = ActualCost;
            newRecord.CompletionStatus = "Завершено";

            context.MaintenanceRecords.Add(newRecord);
            context.SaveChanges();

            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.AddMaintenanceWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}
