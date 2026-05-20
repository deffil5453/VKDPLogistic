using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class EditMaterialViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private MaterialType _editingMaterial;
        private string _name;
        private string _unitOfMeasure;

        public string Name { get { return _name; } set { _name = value; OnPropertyChanged("Name"); } }
        public string UnitOfMeasure { get { return _unitOfMeasure; } set { _unitOfMeasure = value; OnPropertyChanged("UnitOfMeasure"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditMaterialViewModel(MaterialType materialToEdit)
        {
            context = new ProgramDbContext();
            _editingMaterial = materialToEdit;
            Name = _editingMaterial.Name;
            UnitOfMeasure = _editingMaterial.UnitOfMeasure;
            SaveCommand = new ProgramCommand(OnSave);
            CancelCommand = new ProgramCommand(OnCancel);
        }

        private void OnSave(object parameter)
        {
            if (string.IsNullOrEmpty(Name))
            {
                MessageBox.Show("Введите наименование материала");
                return;
            }

            _editingMaterial.Name = Name.Trim();
            _editingMaterial.UnitOfMeasure = UnitOfMeasure.Trim();

            context.Update(_editingMaterial);
            context.SaveChanges();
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
                if (w is Views.EditMaterialWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}