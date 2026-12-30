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
using System.ComponentModel;

namespace Archetype.Geometry.Model
{
    public class ModelFile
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

        private Uri m_Uri;
        public Uri Uri
        {
            get
            {
                return m_Uri;
            }
            set
            {
                if (m_Uri == value)
                {
                    return;
                }
                m_Uri = value;
                NotifyPropertyChanged("Uri");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
