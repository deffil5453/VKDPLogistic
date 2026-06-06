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
    public class ServiceTypeListViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private ObservableCollection<ServiceType> _serviceTypes;
        private ServiceType _selectedServiceType;

        public ObservableCollection<ServiceType> ServiceTypes
        {
            get { return _serviceTypes; }
            set { _serviceTypes = value; OnPropertyChanged("ServiceTypes"); }
        }

        public ServiceType SelectedServiceType
        {
            get { return _selectedServiceType; }
            set { _selectedServiceType = value; OnPropertyChanged("SelectedServiceType"); }
        }

        public ICommand LoadCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public ServiceTypeListViewModel()
        {
            context = new ProgramDbContext();
            LoadCommand = new ProgramCommand(Load);
            AddCommand = new ProgramCommand(Add);
            EditCommand = new ProgramCommand(Edit);
            DeleteCommand = new ProgramCommand(Delete);
            Load(null);
        }

        private void Load(object parameter)
        {
            ServiceTypes = new ObservableCollection<ServiceType>();
            foreach (ServiceType s in context.ServiceTypes)
            {
                ServiceTypes.Add(s);
            }
        }

        private void Add(object parameter)
        {
            var window = new Views.AddServiceTypeWindow();
            window.DataContext = new AddServiceTypeViewModel();
            bool? result = window.ShowDialog();
            if (result == true) Load(null);
        }

        private void Edit(object parameter)
        {
            if (SelectedServiceType == null)
            {
                MessageBox.Show("Выберите вид работ для редактирования");
                return;
            }

            // ✅ Передаём сущность + контекст в редактор
            var window = new Views.EditServiceTypeWindow();
            window.DataContext = new EditServiceTypeViewModel(SelectedServiceType, context);
            bool? result = window.ShowDialog();

            // ✅ Обновляем таблицу после редактирования
            if (result == true)
            {
                OnPropertyChanged("ServiceTypes");
            }
        }

        private void Delete(object parameter)
        {
            if (SelectedServiceType == null)
            {
                MessageBox.Show("Выберите вид работ для удаления");
                return;
            }

            // Проверка: нельзя удалить, если вид работ используется в записях ТО
            bool isUsed = false;
            foreach (MaintenanceRecord rec in context.MaintenanceRecords)
            {
                if (rec.ServiceTypeId == SelectedServiceType.IdentificationNumber)
                {
                    isUsed = true;
                    break;
                }
            }

            if (isUsed == true)
            {
                MessageBox.Show("Нельзя удалить: вид работ используется в записях о ТО");
                return;
            }

            context.ServiceTypes.Remove(SelectedServiceType);
            context.SaveChanges();
            Load(null);
            MessageBox.Show("Вид работ удалён из справочника");
        }
    }
}
