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
    public class EditServiceTypeViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private ServiceType _editingServiceType;
        private string _name;
        private string _unitOfMeasure;
        private string _description;
        private int? _intervalKm;
        private int? _intervalMonths;

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged("Name");
                if (_editingServiceType != null) _editingServiceType.Name = value;
            }
        }
        public string UnitOfMeasure
        {
            get { return _unitOfMeasure; }
            set
            {
                _unitOfMeasure = value;
                OnPropertyChanged("UnitOfMeasure");
                if (_editingServiceType != null) _editingServiceType.UnitOfMeasure = value;
            }
        }
        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                OnPropertyChanged("Description");
                if (_editingServiceType != null) _editingServiceType.Description = value;
            }
        }
        public int? IntervalKm
        {
            get { return _intervalKm; }
            set
            {
                _intervalKm = value;
                OnPropertyChanged("IntervalKm");
                if (_editingServiceType != null) _editingServiceType.IntervalKm = value;
            }
        }
        public int? IntervalMonths
        {
            get { return _intervalMonths; }
            set
            {
                _intervalMonths = value;
                OnPropertyChanged("IntervalMonths");
                if (_editingServiceType != null) _editingServiceType.IntervalMonths = value;
            }
        }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditServiceTypeViewModel(ServiceType serviceTypeToEdit, ProgramDbContext sharedContext)
        {
            context = sharedContext;
            _editingServiceType = serviceTypeToEdit;

            // Заполняем поля (сработают сеттеры и обновят сущность)
            Name = _editingServiceType.Name;
            UnitOfMeasure = _editingServiceType.UnitOfMeasure;
            Description = _editingServiceType.Description;
            IntervalKm = _editingServiceType.IntervalKm;
            IntervalMonths = _editingServiceType.IntervalMonths;

            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (string.IsNullOrEmpty(Name))
            {
                MessageBox.Show("Введите наименование вида работ");
                return;
            }

            // Сущность уже обновлена через сеттеры, просто сохраняем
            context.SaveChanges();
            MessageBox.Show("Изменения сохранены");
            CloseWindow(true);
        }

        private void OnCancel(object parameter)
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool result)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.EditServiceTypeWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}
