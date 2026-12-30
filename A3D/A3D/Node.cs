using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Shapes;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace A3D
{
    public class Node
    {
        public Matrix Transformation { get; internal set; }
        public Mesh[] Meshes { get; internal set; }
        public string Name { get; internal set; }
        public Node[] Children { get; internal set; }
        public Node Parent { get; internal set; }
    }
}
