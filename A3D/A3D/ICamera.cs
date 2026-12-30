using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Shapes;
using Microsoft.Xna.Framework;

namespace A3D
{
    public interface ICamera
    {
        Matrix ViewTransform { get; }
        Matrix InverseViewTransform { get; }
        Matrix ProjectionTransform{ get; }

        float AspectRatio { get; set; }
    }
}
