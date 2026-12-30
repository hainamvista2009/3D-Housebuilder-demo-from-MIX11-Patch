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

namespace HouseBuilder.Controls
{
    public class Viewport3D : UserControl
    {
        DrawingSurface m_Surface;

        public Viewport3D()
        {
            Content = m_Surface = new DrawingSurface();
        }

        public DrawingSurface DrawingSurface
        {
            get
            {
                return m_Surface;
            }
        }
    }
}
