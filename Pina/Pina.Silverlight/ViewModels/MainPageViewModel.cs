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
using System.ComponentModel;
using System.Collections.ObjectModel;
using Archetype.Geometry.Model;
using System.Windows.Browser;
using Archetype.Silverlight.Commands;

namespace Archetype.Geometry.ViewModels
{
    public class MainPageViewModel : ViewModel
    {
        private ObservableCollection<ModelFile> m_ModelFiles;
        public ObservableCollection<ModelFile> ModelFiles
        {
            get
            {
                return m_ModelFiles;
            }
            set
            {
                if (m_ModelFiles == value)
                {
                    return;
                }
                m_ModelFiles = value;
                NotifyPropertyChanged("ModelFiles");
            }
        }

        private ModelFile m_SelectedFile;
        public ModelFile SelectedFile
        {
            get
            {
                return m_SelectedFile;
            }
            set
            {
                if (m_SelectedFile == value)
                {
                    return;
                }
                m_SelectedFile = value;
                NotifyPropertyChanged("SelectedFile");
            }
        }

        private ICommand m_LoadSelected;
        public ICommand LoadSelected
        {
            get
            {
                return m_LoadSelected;
            }
            set
            {
                if (m_LoadSelected == value)
                {
                    return;
                }
                m_LoadSelected = value;
                NotifyPropertyChanged("LoadSelected");
            }
        }

        private bool m_IsLoading;
        public bool IsLoading
        {
            get
            {
                return m_IsLoading;
            }
            set
            {
                if (m_IsLoading == value)
                {
                    return;
                }
                m_IsLoading = value;
                NotifyPropertyChanged("IsLoading");
            }
        }

        private Pina.Document m_ColladaDocument;
        public Pina.Document ColladaDocument
        {
            get
            {
                return m_ColladaDocument;
            }
            set
            {
                if (m_ColladaDocument == value)
                {
                    return;
                }
                m_ColladaDocument = value;
                NotifyPropertyChanged("ColladaDocument");
            }
        }


        public MainPageViewModel()
        {
            LoadSelected = new DelegateCommand
            {
                ExecuteCommand = delegate()
                {
                    if (SelectedFile != null)
                    {
                        IsLoading = true;

                        WebClient docDownloader = new WebClient();

                        docDownloader.OpenReadCompleted += new OpenReadCompletedEventHandler(delegate(object sender, OpenReadCompletedEventArgs e)
                            {
                                if (e.Error != null)
                                {
                                    MessageBox.Show("Could not fetch model file: " + e.Error.ToString());
                                }
                                else
                                {
                                    XDocument doc = XDocument.Load(e.Result);

                                    ColladaDocument = new Pina.Document(doc);

                                    string s = doc.ToString();
                                }
                            });

                        docDownloader.OpenReadAsync(SelectedFile.Uri);

                        IsLoading = false;
                    }
                }
            };

            if (!DesignerProperties.IsInDesignTool)
            {
                string serverRoot = HtmlPage.Document.DocumentUri.ToString().Replace("/Archetype.GeometryTestPage.aspx", "");
                WebClient downloader = new WebClient();

                downloader.OpenReadCompleted += new OpenReadCompletedEventHandler(delegate(object sender, OpenReadCompletedEventArgs e)
                    {
                        if (e.Error != null)
                        {
                            MessageBox.Show("Could not download Models.xml: " + e.Error.ToString());
                        }
                        else
                        {
                            ObservableCollection<ModelFile> models = new ObservableCollection<ModelFile>();
                            XDocument doc = XDocument.Load(e.Result);
                            XElement root = doc.Element("MODELS");

                            foreach (XElement model in root.Elements("MODEL"))
                            {
                                string name = model.Attribute("name") == null ? null : model.Attribute("name").Value;
                                string url = model.Attribute("url") == null ? null : model.Attribute("url").Value;

                                if ((name == null) || (url == null))
                                {
                                    throw new Exception("Missing attribute on the model element");
                                }

                                models.Add(new ModelFile() { Name = name, Uri = new Uri(serverRoot + "/" + url, UriKind.Absolute) });
                            }

                            ModelFiles = models;

                            // RMM change me hack
                            SelectedFile = ModelFiles[0];
                            LoadSelected.Execute(null);
                        }
                    });
                downloader.OpenReadAsync(new Uri(serverRoot + "/Models.xml", UriKind.Absolute));
            }
        }
    }
}
