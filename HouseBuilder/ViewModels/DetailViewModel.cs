using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Shapes;
using Microsoft.Xna.Framework;
using A3D;
using Microsoft.Xna.Framework.Silverlight;
using Microsoft.Xna.Framework.Graphics;
using System.ComponentModel.DataAnnotations;

namespace HouseBuilder.ViewModels
{
    public class DetailViewModel : MeshViewModel, IConstructionListItem
    {
        public Microsoft.Xna.Framework.Matrix NormalOrientation { get; set; }

        private string m_DetailSelectorIcon = "house builder_Images/generic_icon_toolbar.png";
        public string DetailSelectorIcon
        {
            get
            {
                return m_DetailSelectorIcon;
            }
            set
            {
                if (m_DetailSelectorIcon == value)
                {
                    return;
                }
                m_DetailSelectorIcon = value;
                NotifyPropertyChanged("DetailSelectorIcon");
            }
        }

        private string m_Description;
        public string Description
        {
            get
            {
                return m_Description;
            }
            set
            {
                if (m_Description == value)
                {
                    return;
                }
                m_Description = value;
                NotifyPropertyChanged("Description");
            }
        }

        private double m_Scale = 0.5;
        private bool m_UpdateRealScale = true;
        public double Scale
        {
            get
            {
                return m_Scale;
            }
            set
            {
                if (m_Scale == value)
                {
                    return;
                }
                m_Scale = value;
                if (Model != null)
                {
                    Model.Scale = new Vector3((float)(value+0.5));
                }
                m_UpdateRealScale = false;
                TextInputScale = Math.Round(m_Scale, 2);
                m_UpdateRealScale = true;
                NotifyPropertyChanged("Scale");
            }
        }



        private double m_TextInputScale = 0.5;
        public double TextInputScale
        {
            get
            {
                return m_TextInputScale;
            }
            set
            {
                if (m_TextInputScale == value)
                {
                    return;
                }

                if (m_UpdateRealScale)
                {
                    if (value < 0.0)
                    {
                        throw new ValidationException("Scale too small.");
                    }
                    else if (value > 1.0)
                    {
                        throw new ValidationException("Scale too large.");
                    }
                }

                m_TextInputScale = value;
                if (m_UpdateRealScale)
                {
                    Scale = value;
                }
                NotifyPropertyChanged("TextInputScale");
            }
        }


        public DetailViewModel(Uri uri, string name)
            : base(uri, name)
        {
        }

        internal virtual DetailViewModel Instance(Uri uri, string name)
        {
            return new DetailViewModel(uri, name);
        }

        internal DetailViewModel Clone()
        {
            DetailViewModel copy = Instance(ModelUri, Name);// new DetailViewModel(ModelUri, Name);
            copy.Model = new ModelInstance(Model.Model);
            copy.Model.Tint = Model.Tint;
            copy.NormalOrientation = NormalOrientation;
            copy.Description = Description;
            copy.Scale = Scale;
            copy.Cost = Cost;
            copy.Quantity = Quantity;
            copy.Total = Total;
            copy.Model.Initialize(GraphicsDeviceManager.Current.GraphicsDevice);
            return copy;
        }

        #region IConstructionListItem Implementation
        public event EventHandler PriceChanged;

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
