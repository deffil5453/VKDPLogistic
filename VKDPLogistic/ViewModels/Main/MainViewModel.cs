using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.ViewModels.Command;
using VKDPLogistic.Views;

namespace VKDPLogistic.ViewModels.Main
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private string _userName;
        private bool _isAdmin;
        private object _currentView;

        public string UserName { get { return _userName; } set { _userName = value; OnPropertyChanged("UserName"); } }
        public bool IsAdmin { get { return _isAdmin; } set { _isAdmin = value; OnPropertyChanged("IsAdmin"); } }
        public object CurrentView { get { return _currentView; } set { _currentView = value; OnPropertyChanged("CurrentView"); } }

        public ICommand ShowVehicleListCommand { get; set; }
        public ICommand ShowAdminCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand ShowTripListCommand { get; set; }
        public ICommand ShowFuelListCommand { get; set; }
        public ICommand ShowReportCommand { get; set; }
        public ICommand ShowDriversCommand { get; set; }
        public ICommand ShowMaterialsCommand { get; set; }
        public ICommand ShowMaintenanceCommand { get; set; }
        public ICommand ShowServiceTypesCommand { get; set; }
        public MainViewModel(string loggedInUserName, bool isAdmin)
        {
            _userName = loggedInUserName;
            _isAdmin = isAdmin;

            ShowVehicleListCommand = new ProgramCommand(OnShowVehicleList);
            ShowTripListCommand = new ProgramCommand(OnShowTripList);
            ShowAdminCommand = new ProgramCommand(OnShowAdmin);
            LogoutCommand = new ProgramCommand(OnLogout);
            ShowFuelListCommand = new ProgramCommand(OnShowFuelList);
            ShowReportCommand = new ProgramCommand(OnShowReport);
            ShowDriversCommand = new ProgramCommand(OnShowDrivers);
            ShowMaterialsCommand = new ProgramCommand(OnShowMaterials);
            ShowMaintenanceCommand = new ProgramCommand(OnShowMaintenance);
            ShowServiceTypesCommand = new ProgramCommand(OnShowServiceTypes);
            OnShowVehicleList(null);
        }
        private void OnShowServiceTypes(object parameter)
        {
            CurrentView = new ServiceTypeListViewModel();
        }
        private void OnShowMaintenance(object parameter)
        {
            CurrentView = new MaintenanceListViewModel();
        }
        private void OnShowDrivers(object parameter) 
        { 
            CurrentView = new DriverListViewModel(); 
        }
        private void OnShowMaterials(object parameter)
        {
            CurrentView = new MaterialListViewModel();
        }
        private void OnShowReport(object parameter)
        {
            CurrentView = new ReportFleetViewModel();
        }
        private void OnShowFuelList(object parameter)
        {
            CurrentView = new FuelListViewModel();
        }
        private void OnShowVehicleList(object parameter)
        {
            CurrentView = new VehicleListViewModel();
        }
        private void OnShowTripList(object parameter)
        {
            CurrentView = new TriplistViewModel();
        }
        private void OnShowAdmin(object parameter)
        {
            // Заглушка для будущих админ-панелей
        }

        private void OnLogout(object parameter)
        {
            var loginWin = new Views.LoginWindow();
            loginWin.DataContext = new LoginViewModel();
            loginWin.Show();

            Window windowToClose = null;
            foreach (Window w in Application.Current.Windows)
            {
                if (w is MainWindow)
                {
                    windowToClose = w;
                    break;
                }
            }
            if (windowToClose != null)
            {
                windowToClose.Close();
            }
        }
    }
}
