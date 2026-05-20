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
        private ObservableCollection<Vehicle> _vehicles;
        private Vehicle _selectedVehicle;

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

        public ICommand LoadVehiclesCommand { get; set; }
        public ICommand AddVehicleCommand { get; set; }
        public ICommand DeleteVehicleCommand { get; set; }
        public ICommand EditVehicleCommand { get; set; }
        public VehicleListViewModel()
        {
            context = new ProgramDbContext();
            LoadVehiclesCommand = new ProgramCommand(LoadVehicles);
            AddVehicleCommand = new ProgramCommand(AddVehicle);
            DeleteVehicleCommand = new ProgramCommand(DeleteVehicle);
            EditVehicleCommand = new ProgramCommand(EditVehicle);
            LoadVehicles(null);
        }
        private void EditVehicle(object parameter)
        {
            if (SelectedVehicle == null)
            {
                MessageBox.Show("Выберите транспортное средство для редактирования");
                return;
            }

            var window = new Views.EditVehicleWindow();
            window.DataContext = new EditVehicleViewModel(SelectedVehicle);
            bool? result = window.ShowDialog();

            if (result == true)
            {
                LoadVehicles(null);
            }
        }
        private void LoadVehicles(object parameter)
        {
            Vehicles = new ObservableCollection<Vehicle>();
            foreach (Vehicle v in context.Vehicles)
            {
                Vehicles.Add(v);
            }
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
    }
}
