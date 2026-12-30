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
    public class DetailWithMaterialViewModel : DetailViewModel
    {
        public DetailWithMaterialViewModel(Uri uri, string name)
            : base(uri, name)
        {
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
                NotifyPropertyChanged("MaterialType");
            }
        }

    }
}
