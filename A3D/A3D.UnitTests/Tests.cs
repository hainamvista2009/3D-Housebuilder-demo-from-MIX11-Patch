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
using Microsoft.Silverlight.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Xml.Linq;

namespace A3D.UnitTests
{
    [TestClass]
    public class Tests
    {
        [TestMethod]
        [Description("this is a description")]
        public void TestMethod1()
        {
            XDocument doc = XDocument.Load("Meshes/WindowLightStudio.dae");
            Importer.Import(doc, delegate(Model model)
            {
                Console.WriteLine("HERE");
            });

            //Assert.AreEqual(1, 1, "blah failed oh sad!");
        }
    }
}