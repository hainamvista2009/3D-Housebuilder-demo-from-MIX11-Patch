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

namespace A3D
{
    public class Surface
    {
        internal int MinVertexIndex;
        internal int PrimitiveCount;
        internal int StartIndex;
        internal int NumVertices;
        internal int VertexOffset;

        internal int MaterialIdx;
    }
}
