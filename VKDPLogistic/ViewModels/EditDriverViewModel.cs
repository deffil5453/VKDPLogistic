using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class EditDriverViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private Driver _editingDriver;
        private string _lastName;
        private string _firstName;
        private string _middleName;
        private string _licenseNumber;
        private string _phone;
        private string _department;

        public string LastName { get { return _lastName; } set { _lastName = value; OnPropertyChanged("LastName"); } }
        public string FirstName { get { return _firstName; } set { _firstName = value; OnPropertyChanged("FirstName"); } }
        public string MiddleName { get { return _middleName; } set { _middleName = value; OnPropertyChanged("MiddleName"); } }
        public string LicenseNumber { get { return _licenseNumber; } set { _licenseNumber = value; OnPropertyChanged("LicenseNumber"); } }
        public string Phone { get { return _phone; } set { _phone = value; OnPropertyChanged("Phone"); } }
        public string Department { get { return _department; } set { _department = value; OnPropertyChanged("Department"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditDriverViewModel(Driver driverToEdit)
        {
            context = new ProgramDbContext();
            _editingDriver = driverToEdit;
            LastName = _editingDriver.LastName;
            FirstName = _editingDriver.FirstName;
            MiddleName = _editingDriver.MiddleName;
            LicenseNumber = _editingDriver.LicenseNumber;
            Phone = _editingDriver.Phone;
            Department = _editingDriver.Department;

            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(FirstName))
            {
                MessageBox.Show("Заполните Фамилию и Имя");
                return;
            }

            _editingDriver.LastName = LastName.Trim();
            _editingDriver.FirstName = FirstName.Trim();
            _editingDriver.MiddleName = MiddleName.Trim();
            _editingDriver.LicenseNumber = LicenseNumber.Trim();
            _editingDriver.Phone = Phone.Trim();
            _editingDriver.Department = Department.Trim();

            context.SaveChanges();
            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            foreach (System.Windows.Window w in Application.Current.Windows)
            {
                if (w is Views.EditDriverWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}
