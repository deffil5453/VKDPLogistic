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
        private Driver _editingDriver; // ✅ Это ТОТ ЖЕ объект, что в таблице!

        // Поля формы (привязаны к UI)
        private string _lastName;
        private string _firstName;
        private string _middleName;
        private string _licenseNumber;
        private string _phone;
        private string _department;

        public string LastName
        {
            get { return _lastName; }
            set
            {
                _lastName = value;
                OnPropertyChanged("LastName");
                // ✅ МГНОВЕННО обновляем сущность в таблице
                if (_editingDriver != null) _editingDriver.LastName = value;
            }
        }
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                _firstName = value;
                OnPropertyChanged("FirstName");
                if (_editingDriver != null) _editingDriver.FirstName = value;
            }
        }
        public string MiddleName
        {
            get { return _middleName; }
            set
            {
                _middleName = value;
                OnPropertyChanged("MiddleName");
                if (_editingDriver != null) _editingDriver.MiddleName = value;
            }
        }
        public string LicenseNumber
        {
            get { return _licenseNumber; }
            set
            {
                _licenseNumber = value;
                OnPropertyChanged("LicenseNumber");
                if (_editingDriver != null) _editingDriver.LicenseNumber = value;
            }
        }
        public string Phone
        {
            get { return _phone; }
            set
            {
                _phone = value;
                OnPropertyChanged("Phone");
                if (_editingDriver != null) _editingDriver.Phone = value;
            }
        }
        public string Department
        {
            get { return _department; }
            set
            {
                _department = value;
                OnPropertyChanged("Department");
                if (_editingDriver != null) _editingDriver.Department = value;
            }
        }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        // ✅ Конструктор принимает объект + контекст
        public EditDriverViewModel(Driver driverToEdit, ProgramDbContext sharedContext)
        {
            context = sharedContext;
            _editingDriver = driverToEdit; // ✅ Это тот же объект, что в таблице!

            // Заполняем поля формы (двусторонняя привязка)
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

            // ✅ Сущность уже обновлена через свойства выше, просто сохраняем
            context.SaveChanges();

            MessageBox.Show("Изменения сохранены");
            CloseWindow(true);
        }

        private void OnCancel(object parameter) { CloseWindow(false); }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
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