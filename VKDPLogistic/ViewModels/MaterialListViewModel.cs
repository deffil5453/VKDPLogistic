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
    public class MaterialListViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private ObservableCollection<MaterialType> _materials;
        private MaterialType _selectedMaterial;

        public ObservableCollection<MaterialType> Materials { get { return _materials; } set { _materials = value; OnPropertyChanged("Materials"); } }
        public MaterialType SelectedMaterial { get { return _selectedMaterial; } set { _selectedMaterial = value; OnPropertyChanged("SelectedMaterial"); } }

        public ICommand LoadCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public MaterialListViewModel()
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
            Materials = new ObservableCollection<MaterialType>();
            foreach (MaterialType m in context.MaterialTypes) Materials.Add(m);
        }

        private void Add(object parameter)
        {
            var w = new Views.AddMaterialWindow(); w.DataContext = new AddMaterialViewModel();
            if (w.ShowDialog() == true) Load(null);
        }

        private void Edit(object parameter)
        {
            if (SelectedMaterial == null) { MessageBox.Show("Выберите материал"); return; }

            // ✅ Передаём сущность + контекст в редактор
            var w = new Views.EditMaterialWindow();
            w.DataContext = new EditMaterialViewModel(SelectedMaterial, context);

            if (w.ShowDialog() == true)
            {
                // ✅ Обновляем отображение коллекции
                Load(null);
                OnPropertyChanged("Materials");
            }
        }

        private void Delete(object parameter)
        {
            if (SelectedMaterial == null) { MessageBox.Show("Выберите материал"); return; }
            bool hasTrips = false;
            foreach (Trip t in context.Trips) { if (t.MaterialTypeId == SelectedMaterial.IdentificationNumber) { hasTrips = true; break; } }
            if (hasTrips) { MessageBox.Show("Нельзя удалить: материал используется в рейсах"); return; }
            context.MaterialTypes.Remove(SelectedMaterial);
            context.SaveChanges();
            Load(null);
            MessageBox.Show("Материал удалён");
        }
    }
}
