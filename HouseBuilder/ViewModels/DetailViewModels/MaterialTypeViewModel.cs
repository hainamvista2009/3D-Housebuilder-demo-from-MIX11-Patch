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
    public class MaterialTypeViewModel : ViewModel
    {
        private string m_Name;
        public string Name
        {
            get
            {
                return m_Name;
            }
            set
            {
                if (m_Name == value)
                {
                    return;
                }
                m_Name = value;
                NotifyPropertyChanged("Name");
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

        public override string ToString()
        {
            return Name ?? base.ToString();
        }

    }
}
