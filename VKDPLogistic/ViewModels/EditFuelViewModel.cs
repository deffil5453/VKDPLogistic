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
        private FuelRecord _editingRecord;
        private Trip _selectedTrip;
        private DateTime _recordDate;
        private decimal _liters;
        private decimal _price;
        private decimal _odometer;
        private ObservableCollection<Trip> _trips;

        public Trip SelectedTrip { get { return _selectedTrip; } set { _selectedTrip = value; OnPropertyChanged("SelectedTrip"); } }
        public DateTime RecordDate { get { return _recordDate; } set { _recordDate = value; OnPropertyChanged("RecordDate"); } }
        public decimal Liters { get { return _liters; } set { _liters = value; OnPropertyChanged("Liters"); } }
        public decimal Price { get { return _price; } set { _price = value; OnPropertyChanged("Price"); } }
        public decimal Odometer { get { return _odometer; } set { _odometer = value; OnPropertyChanged("Odometer"); } }
        public ObservableCollection<Trip> Trips { get { return _trips; } set { _trips = value; OnPropertyChanged("Trips"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditFuelViewModel(FuelRecord recordToEdit)
        {
            context = new ProgramDbContext();
            _editingRecord = recordToEdit;

            // Заполняем поля данными из редактируемой записи
            SelectedTrip = _editingRecord.Trip;
            RecordDate = _editingRecord.RecordDate;
            Liters = _editingRecord.LitersAdded;
            Price = _editingRecord.PricePerLiter;
            Odometer = _editingRecord.OdometerReading;

            // Загружаем список рейсов для ComboBox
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

            // Обновляем свойства отслеживаемой сущности
            _editingRecord.TripIdentificationNumber = SelectedTrip.IdentificationNumber;
            _editingRecord.RecordDate = RecordDate;
            _editingRecord.LitersAdded = Liters;
            _editingRecord.PricePerLiter = Price;
            _editingRecord.OdometerReading = Odometer;

            context.SaveChanges();
            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            foreach (System.Windows.Window w in Application.Current.Windows)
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
