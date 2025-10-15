using Gaia.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gaia.Models
{
    public class Capteur : MainViewModel
    {
        private double valeur;
        public double Valeur
        {
            get => valeur;
            set
            {
                valeur = value;
                OnPropertyChanged(nameof(Valeur));
            }
        }

        private string unite;
        public string Unite
        {
            get => unite;
            set
            {
                unite = value;
                OnPropertyChanged(nameof(Unite));
            }
        }

        private DateTime datemesure;
        public DateTime DateMesure
        {
            get => datemesure;
            set
            {
                datemesure = value;
                OnPropertyChanged(nameof(DateMesure));
            }
        }

        private TypeCapteur type;
        public TypeCapteur Type
        {
            get => type;
            set
            {
                type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

    }
}
