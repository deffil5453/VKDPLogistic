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
    public class AddFuelViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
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

        public AddFuelViewModel()
        {
            context = new ProgramDbContext();
            RecordDate = DateTime.Now;
            Liters = 0m;
            Price = 0m;
            Odometer = 0m;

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

            FuelRecord newRecord = new FuelRecord();
            newRecord.TripIdentificationNumber = SelectedTrip.IdentificationNumber;
            newRecord.RecordDate = RecordDate;
            newRecord.LitersAdded = Liters;
            newRecord.PricePerLiter = Price;
            newRecord.OdometerReading = Odometer;

            context.FuelRecords.Add(newRecord);
            context.SaveChanges();

            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            Window target = null;
            foreach (Window w in Application.Current.Windows)
            {
                if (w is AddFuelWindow) { target = w; break; }
            }
            if (target != null) target.DialogResult = result;
        }
    }
}
