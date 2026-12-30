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
using Pina;

namespace Pina.Libraries.VisualSceneTypes
{
    public class LookAt : Transformation
    {
        public double[] Position { get; private set; }
        public double[] InterestPosition { get; private set; }
        public double[] UpVectorPosition { get; private set; }

        public override string ElementName
        {
            get
            {
                return "lookat";
            }
        }

        public LookAt(XElement root)
            : base(root)
        {
            string tmpStr;
            string[] tmpStrParsed;
            double tmpDouble1;
            double tmpDouble2;
            double tmpDouble3;

            tmpStr = root.Value;

            if (tmpStr == null)
            {
                throw new InvalidElementValue(ElementName);
            }

            tmpStrParsed = tmpStr.Split(' ');

            if (tmpStrParsed.Length != 9)
            {
                throw new InvalidElementValue(ElementName);
            }

            ParseValues(tmpStr, out tmpDouble1, out tmpDouble2, out tmpDouble3);
            Position = new double[] { tmpDouble1, tmpDouble2, tmpDouble3 };

            if ((!double.TryParse(tmpStrParsed[3], out tmpDouble1)) || (!double.TryParse(tmpStrParsed[4], out tmpDouble2)) || (!double.TryParse(tmpStrParsed[5], out tmpDouble3)))
            {
                throw new InvalidElementValue(ElementName);
            }

            InterestPosition = new double[] { tmpDouble1, tmpDouble2, tmpDouble3 };

            if ((!double.TryParse(tmpStrParsed[6], out tmpDouble1)) || (!double.TryParse(tmpStrParsed[7], out tmpDouble2)) || (!double.TryParse(tmpStrParsed[8], out tmpDouble3)))
            {
                throw new InvalidElementValue(ElementName);
            }

            UpVectorPosition = new double[] { tmpDouble1, tmpDouble2, tmpDouble3 };
        }
    }
}
