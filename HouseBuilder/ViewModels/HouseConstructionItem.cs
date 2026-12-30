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

namespace HouseBuilder.ViewModels
{
    public class HouseConstructionItem : ViewModel, IConstructionListItem
    {

        #region IConstructionListItem Implementation
        public event EventHandler PriceChanged;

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
                UpdateTotal();
                NotifyPropertyChanged("Cost");
            }
        }



        private int m_Quantity = 1;
        public int Quantity
        {
            get
            {
                return m_Quantity;
            }
            set
            {
                if (m_Quantity == value)
                {
                    return;
                }
                m_Quantity = value;
                UpdateTotal();
                NotifyPropertyChanged("Quantity");
            }
        }



        private double m_Total;
        public double Total
        {
            get
            {
                return m_Total;
            }
            private set
            {
                if (m_Total == value)
                {
                    return;
                }
                m_Total = value;
                NotifyPropertyChanged("Total");

                if (PriceChanged != null)
                {
                    PriceChanged(this, null);
                }
            }
        }


        void UpdateTotal()
        {
            Total = Cost * Quantity;
        }

        private int m_ListIndex;
        public int ListIndex
        {
            get
            {
                return m_ListIndex;
            }
            set
            {
                if (m_ListIndex == value)
                {
                    return;
                }
                m_ListIndex = value;
                NotifyPropertyChanged("ListIndex");
            }
        }

        #endregion
    }
}
