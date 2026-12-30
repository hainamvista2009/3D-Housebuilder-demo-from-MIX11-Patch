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
    public class WattageViewModel : ViewModel
    {
        private int m_Watts;
        public int Watts
        {
            get
            {
                return m_Watts;
            }
            set
            {
                if (m_Watts == value)
                {
                    return;
                }
                m_Watts = value;
                NotifyPropertyChanged("Watts");
            }
        }



        private double m_Cost;
        public double Cost
        {
            get
            {
                return m_Cost;
            }
            set
            {
                if (m_Cost == value)
                {
                    return;
                }
                m_Cost = value;
                NotifyPropertyChanged("Cost");
            }
        }

    }
}
