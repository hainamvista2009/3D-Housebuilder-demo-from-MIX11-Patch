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
using System.IO;
using System.Runtime.Serialization;
using System.Collections;

namespace Pina
{
    class PinaParseError : Exception
    {
        public PinaParseError(string message, Exception innerException) : base(message, innerException)
        {

        }

        public PinaParseError(string message) : this(message, null)
        {

        }
    }

    class MissingAttribute : PinaParseError
    {
        public MissingAttribute(string attributeName, string elementName) : base(attributeName + " attribute missing from element " + elementName, null)
        {
        }
    }

    class InvalidAttribute : PinaParseError
    {
        public InvalidAttribute(string attributeName, string elementName) 
            : base(attributeName + " attribute invalid in element " + elementName, null)
        {
        }
    }

    class MissingChildElement : PinaParseError
    {
        public MissingChildElement(string childName, string parentName)
            : base(childName + " missing from parent element " + parentName, null)
        {

        }
    }

    class InvalidElementName : PinaParseError
    {
        public InvalidElementName(string elementName) 
            : base("Attempt to parse invalid " + elementName + " element")
        {

        }
    }

    class InvalidElementValue : PinaParseError
    {
        public InvalidElementValue(string elementName) 
            : base("Invalid " + elementName + " element value")
        {

        }
    }

    class AccessorNotSupported : PinaParseError
    {
        public AccessorNotSupported() 
            : base ("Accessor param name/type combination is not supported")
        {

        }
    }

    class GeometryTypeNotSupported : PinaParseError
    {
        public GeometryTypeNotSupported()
            : base ("Geometry Type is not supported")
        {

        }
    }

    class EffectNotSupported : PinaParseError
    {
        public EffectNotSupported()
            : base ("Effect type is not supported")
        {

        }
    }

    class ValueTypeNotSupported : PinaParseError
    {
        public ValueTypeNotSupported()
            : base("Value type is not supported")
        {

        }
    }

    class CannotTraverseP : PinaParseError
    {
        public CannotTraverseP()
            : base("Cannot traverse P")
        {

        }
    }
}
