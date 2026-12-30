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

namespace HouseBuilder
{
    public class Keyboard
    {
        static bool[] keyState = new bool[256];

        public static bool IsKeyDown(Key key)
        {
            return keyState[(int)key];
        }

        public static void SetKeyDown(Key key, bool down)
        {
            keyState[(int)key] = down;
        }
    }
}
