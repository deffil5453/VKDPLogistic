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
    public class EditFuelViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private FuelRecord _editingRecord; // ✅ Ссылка на объект из списка

        // Поля формы
        private Trip _selectedTrip;
        private DateTime _recordDate;
        private decimal _liters;
        private decimal _price;
        private decimal _odometer;
        private ObservableCollection<Trip> _trips;

        public Trip SelectedTrip
        {
            get { return _selectedTrip; }
            set { _selectedTrip = value; OnPropertyChanged("SelectedTrip"); }
        }

        public DateTime RecordDate
        {
            get { return _recordDate; }
            set
            {
                _recordDate = value;
                OnPropertyChanged("RecordDate");
                if (_editingRecord != null) _editingRecord.RecordDate = value; // ✅ Мгновенное обновление
            }
        }

        public decimal Liters
        {
            get { return _liters; }
            set
            {
                _liters = value;
                OnPropertyChanged("Liters");
                if (_editingRecord != null) _editingRecord.LitersAdded = value; // ✅ Мгновенное обновление
            }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
                OnPropertyChanged("Price");
                if (_editingRecord != null) _editingRecord.PricePerLiter = value; // ✅ Мгновенное обновление
            }
        }

        public decimal Odometer
        {
            get { return _odometer; }
            set
            {
                _odometer = value;
                OnPropertyChanged("Odometer");
                if (_editingRecord != null) _editingRecord.OdometerReading = value; // ✅ Мгновенное обновление
            }
        }

        public ObservableCollection<Trip> Trips { get { return _trips; } set { _trips = value; OnPropertyChanged("Trips"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditFuelViewModel(FuelRecord recordToEdit, ProgramDbContext sharedContext)
        {
            context = sharedContext;
            _editingRecord = recordToEdit;

            // Заполняем поля (сработают сеттеры)
            SelectedTrip = _editingRecord.Trip;
            RecordDate = _editingRecord.RecordDate;
            Liters = _editingRecord.LitersAdded;
            Price = _editingRecord.PricePerLiter;
            Odometer = _editingRecord.OdometerReading;

            // Загружаем список рейсов
            Trips = new ObservableCollection<Trip>();
            foreach (Trip t in context.Trips)
            {
                Trips.Add(t);
            }

            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (SelectedTrip == null) { MessageBox.Show("Выберите рейс"); return; }
            if (Liters <= 0) { MessageBox.Show("Укажите объём топлива больше 0"); return; }
            if (Price <= 0) { MessageBox.Show("Укажите цену за литр"); return; }

            // Обновляем ID рейса (ComboBox)
            _editingRecord.TripIdentificationNumber = SelectedTrip.IdentificationNumber;

            context.SaveChanges();
            MessageBox.Show("Изменения сохранены");
            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.EditFuelWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}
