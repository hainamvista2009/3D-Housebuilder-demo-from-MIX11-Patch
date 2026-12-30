using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;

namespace MeshMender
{
    public class Triangle
    {
        public const uint NO_GROUP = 0xFFFFFFFF;

        public long[] Indices = new long[3];

        public Vector3 Normal = new Vector3();
        public Vector3 Tangent = new Vector3();
        public Vector3 Binormal = new Vector3();

        public bool Handled;
        public long Group;
        public long MyID;

        public void Reset()
        {
            Handled = false;
            Group = NO_GROUP;
        }
    }
}
