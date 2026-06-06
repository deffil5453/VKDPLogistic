using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class EditMaintenanceViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private MaintenanceRecord _editingRecord;

        // Поля формы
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
        public DateTime RecordDate { get { return _recordDate; } set { _recordDate = value; OnPropertyChanged("RecordDate"); if (_editingRecord != null) _editingRecord.RecordDate = value; } }
        public string Type { get { return _type; } set { _type = value; OnPropertyChanged("Type"); if (_editingRecord != null) _editingRecord.Type = value; } }
        public string Description { get { return _description; } set { _description = value; OnPropertyChanged("Description"); if (_editingRecord != null) _editingRecord.Description = value; } }
        public decimal EstimatedCost { get { return _estimatedCost; } set { _estimatedCost = value; OnPropertyChanged("EstimatedCost"); if (_editingRecord != null) _editingRecord.EstimatedCost = value; } }
        public decimal ActualCost { get { return _actualCost; } set { _actualCost = value; OnPropertyChanged("ActualCost"); if (_editingRecord != null) _editingRecord.ActualCost = value; } }
        public ObservableCollection<Vehicle> Vehicles { get { return _vehicles; } set { _vehicles = value; OnPropertyChanged("Vehicles"); } }
        public ObservableCollection<ServiceType> ServiceTypes { get { return _serviceTypes; } set { _serviceTypes = value; OnPropertyChanged("ServiceTypes"); } } // ✅

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditMaintenanceViewModel(MaintenanceRecord recordToEdit, ProgramDbContext sharedContext)
        {
            context = sharedContext;
            _editingRecord = recordToEdit;

            // Заполняем поля (сработают сеттеры и обновят сущность)
            SelectedVehicle = _editingRecord.Vehicle;

            // ✅ Загружаем выбранный вид работ (если есть)
            if (_editingRecord.ServiceTypeId > 0)
            {
                foreach (ServiceType s in context.ServiceTypes)
                {
                    if (s.IdentificationNumber == _editingRecord.ServiceTypeId)
                    {
                        SelectedServiceType = s;
                        break;
                    }
                }
            }

            RecordDate = _editingRecord.RecordDate;
            Type = _editingRecord.Type;
            Description = _editingRecord.Description;
            EstimatedCost = _editingRecord.EstimatedCost;
            ActualCost = _editingRecord.ActualCost;

            // Загружаем списки
            Vehicles = new ObservableCollection<Vehicle>();
            foreach (Vehicle v in context.Vehicles)
            {
                if (v.IsActive == true) Vehicles.Add(v);
            }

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

            if (SelectedServiceType == null && string.IsNullOrEmpty(Type))
            {
                MessageBox.Show("Выберите вид работ из справочника или укажите тип работ текстом");
                return;
            }

            _editingRecord.VehicleIdentificationNumber = SelectedVehicle.IdentificationNumber;

            // ✅ Сохраняем связь и тип
            if (SelectedServiceType != null)
            {
                _editingRecord.ServiceTypeId = SelectedServiceType.IdentificationNumber;
                _editingRecord.Type = SelectedServiceType.Name;
            }
            //else
            //{
            //    _editingRecord.ServiceTypeId = null;
            //    _editingRecord.Type = Type?.Trim() ?? "";
            //}

            context.SaveChanges();
            MessageBox.Show("Изменения сохранены");
            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.EditMaintenanceWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}