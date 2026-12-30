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
using System.Xml.Linq;

namespace Pina.Libraries.VisualSceneTypes
{
    public class Matrix : Transformation
    {
        public override string ElementName
        {
            get
            {
                return "matrix";
            }
        }
        public double[] Values { get; private set; }

        public Matrix(XElement root)
            : base(root)
        {
            string tmpStr;
            string[] tmpStrParsed;
            double tmpDouble;

            tmpStr = root.Value;

            if (tmpStr == null)
            {
                throw new InvalidElementValue(ElementName);
            }

            tmpStrParsed = tmpStr.Split(' ');

            if (tmpStrParsed.Length != 16)
            {
                throw new InvalidElementValue(ElementName);
            }

            Values = new double[16];
            for (int i = 0; i < 16; i++)
            {
                if (!double.TryParse(tmpStrParsed[i], out tmpDouble))
                {
                    throw new InvalidElementValue(ElementName);
                }

                Values[i] = tmpDouble;
            }
        }
    }
}
