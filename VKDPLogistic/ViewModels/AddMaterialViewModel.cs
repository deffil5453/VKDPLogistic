using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using VKDPLogistic.Data;
using VKDPLogistic.Models;
using VKDPLogistic.ViewModels.Command;

namespace VKDPLogistic.ViewModels
{
    public class AddMaterialViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private ProgramDbContext context;
        private string _name;
        private string _unitOfMeasure;

        public string Name { get { return _name; } set { _name = value; OnPropertyChanged("Name"); } }
        public string UnitOfMeasure { get { return _unitOfMeasure; } set { _unitOfMeasure = value; OnPropertyChanged("UnitOfMeasure"); } }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public AddMaterialViewModel()
        {
            context = new ProgramDbContext();
            UnitOfMeasure = "т";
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

            MaterialType newMaterial = new MaterialType();
            newMaterial.Name = Name.Trim();
            newMaterial.UnitOfMeasure = UnitOfMeasure.Trim();

            context.MaterialTypes.Add(newMaterial);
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
                if (w is Views.AddMaterialWindow)
                {
                    w.DialogResult = result;
                    return;
                }
            }
        }
    }
}