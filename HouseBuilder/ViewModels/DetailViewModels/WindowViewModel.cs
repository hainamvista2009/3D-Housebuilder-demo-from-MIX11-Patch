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
    public class WindowViewModel: DetailViewModel
    {
        public WindowViewModel(Uri uri, string name)
            : base(uri, name)
        {
            DetailSelectorIcon = "house builder_Images/window_icon_toolbar.png";
        }

        internal override DetailViewModel Instance(Uri uri, string name)
        {
            return new WindowViewModel(uri, name)
            {
                MaterialType = MaterialType
            };
        }

        private MaterialTypeViewModel m_MaterialType;
        public MaterialTypeViewModel MaterialType
        {
            get
            {
                return m_MaterialType;
            }
            set
            {
                if (m_MaterialType == value)
                {
                    return;
                }
                m_MaterialType = value;
                if (value != null)
                {
                    Cost = value.Cost;
                }
                NotifyPropertyChanged("MaterialType");
            }
        }
    }
}
