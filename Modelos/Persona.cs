using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataBinding_PELP.Modelos
{
    public class Persona : INotifyPropertyChanged
    {
        private string nombre;
        private string numCel;
        private string direccion;

        public string Nombre
        {
            get => nombre;
            set
            {
                nombre = value;
                OnPropertyChanged();
            }
        }
        public string NumCel
        {
            get => numCel;
            set
            {
                numCel = value;
                OnPropertyChanged();
            }
        }
        public string Direccion
        {
            get => direccion;
            set
            {
                direccion = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
