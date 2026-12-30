using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace HouseBuilder.ViewModels.DetailViewModels
{
    public class LightViewModel : DetailViewModel
    {
        public LightViewModel(Uri uri, string name)
            : base(uri, name)
        {
            DetailSelectorIcon = "house builder_Images/light_icon_toolbar.png";
        }

        internal override DetailViewModel Instance(Uri uri, string name)
        {
            return new LightViewModel(uri, name);
        }

        private WattageViewModel m_Wattage;
        public WattageViewModel Wattage
        {
            get
            {
                return m_Wattage;
            }
            set
            {
                if (m_Wattage == value)
                {
                    return;
                }
                m_Wattage = value;
                if (value != null)
                {
                    Cost = value.Cost;
                }
                NotifyPropertyChanged("Wattage");
            }
        }
    }
}
