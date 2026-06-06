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
    public class DriverListViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private ObservableCollection<Driver> _drivers;
        private Driver _selectedDriver;

        public ObservableCollection<Driver> Drivers
        {
            get { return _drivers; }
            set { _drivers = value; OnPropertyChanged("Drivers"); }
        }
        public Driver SelectedDriver
        {
            get { return _selectedDriver; }
            set { _selectedDriver = value; OnPropertyChanged("SelectedDriver"); }
        }

        public ICommand LoadDriversCommand { get; set; }
        public ICommand AddDriverCommand { get; set; }
        public ICommand EditDriverCommand { get; set; }
        public ICommand DeleteDriverCommand { get; set; }

        public DriverListViewModel()
        {
            context = new ProgramDbContext();
            LoadDriversCommand = new ProgramCommand(LoadDrivers);
            AddDriverCommand = new ProgramCommand(AddDriver);
            EditDriverCommand = new ProgramCommand(EditDriver);
            DeleteDriverCommand = new ProgramCommand(DeleteDriver);
            LoadDrivers(null);
        }

        private void LoadDrivers(object parameter)
        {
            Drivers = new ObservableCollection<Driver>();
            foreach (Driver d in context.Drivers)
            {
                Drivers.Add(d);
            }
            OnPropertyChanged("ActiveDriversCount");
        }

        private void AddDriver(object parameter)
        {
            var window = new Views.AddDriverWindow();
            window.DataContext = new AddDriverViewModel();
            bool? result = window.ShowDialog();
            if (result == true) LoadDrivers(null);
        }

        private void EditDriver(object parameter)
        {
            if (SelectedDriver == null)
            {
                MessageBox.Show("Выберите водителя для редактирования");
                return;
            }

            // ✅ ПЕРЕДАЁМ тот же объект + контекст, который его отслеживает
            var window = new Views.EditDriverWindow();
            window.DataContext = new EditDriverViewModel(SelectedDriver, context);
            bool? result = window.ShowDialog();

            // ✅ Принудительно обновляем таблицу после редактирования
            // (так как Driver может не реализовывать INotifyPropertyChanged)
            if (result == true)
            {
                LoadDrivers(null);
                OnPropertyChanged("Drivers");
            }
        }

        private void DeleteDriver(object parameter)
        {
            if (SelectedDriver == null)
            {
                MessageBox.Show("Выберите водителя для удаления");
                return;
            }

            bool hasTrips = false;
            foreach (Trip t in context.Trips)
            {
                if (t.DriverIdentificationNumber == SelectedDriver.IdentificationNumber)
                {
                    hasTrips = true;
                    break;
                }
            }

            if (hasTrips == true)
            {
                MessageBox.Show("Нельзя удалить: у водителя есть связанные рейсы");
                return;
            }

            context.Drivers.Remove(SelectedDriver);
            context.SaveChanges();
            LoadDrivers(null);
            MessageBox.Show("Водитель удалён из справочника");
        }

        public int ActiveDriversCount
        {
            get
            {
                int count = 0;
                foreach (Driver d in Drivers)
                {
                    if (d.IsActive == true) count = count + 1;
                }
                return count;
            }
        }
    }
}

