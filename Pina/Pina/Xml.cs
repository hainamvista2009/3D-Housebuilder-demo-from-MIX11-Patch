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
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;

namespace Pina
{
    public static class Xml
    {
        private static Regex timeZoneRegex = new Regex("UT|EST|EDT|CST|CDT|MST|MDT|PST|PDT", RegexOptions.None);
        private static Match timeZoneMatch;

        public static XNamespace NS
        { 
            get 
            { 
                return "http://www.collada.org/2005/11/COLLADASchema";
            }
        }

        public static Dictionary<string, string> zones = new Dictionary<string, string>()
        {
            {"UT", "+0000"    },
            {"EST", "-0500"   },
            {"EDT", "-0400"   },
            {"CST", "-0600"   },
            {"CDT", "-0500"   },
            {"MST", "-0700"   },
            {"MDT", "-0600"   },
            {"PST", "-0800"   },
            {"PDT", "-0700"   },
        };


        // http://www.w3.org/TR/xmlschema-2/#dateTime

        public static DateTime ParseDate(string date)
        {
            // does this date use time zone names from RFC822?
            timeZoneMatch = timeZoneRegex.Match(date, date.Length - 3);

            // if time zone name found, replace with offset numbers
            //   since DateTime cannot parse these
            if (timeZoneMatch.Value.Length > 0)
                date = date.Replace(timeZoneMatch.Value
                    , zones[timeZoneMatch.Value].ToString());

            try
            {
                // try standard date formats first
                return DateTime.Parse(date
                    , CultureInfo.InvariantCulture
                    , DateTimeStyles.AdjustToUniversal);
            }
            catch (FormatException)
            {
                // Universal time should always be stored
                // so it can be displayed properly in any time zone
                return DateTime.UtcNow;
            }
        }
    }
}
