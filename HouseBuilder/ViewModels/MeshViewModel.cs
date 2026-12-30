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
using A3D;
using System.Xml.Linq;
using Microsoft.Xna.Framework.Silverlight;
using Microsoft.Xna.Framework.Graphics;
using System.Threading;

namespace HouseBuilder.ViewModels
{
    public class MeshViewModel : ViewModel
    {
        public Uri ModelUri { get; protected set; }
        public string Name { get; protected set; }
        public ModelInstance Model { get; protected set; }

        private bool m_IsLoading = false;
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

        private Nullable<double> m_LoadProgress = null;
        public Nullable<double> LoadProgress
        {
            get
            {
                return m_LoadProgress;
            }
            set
            {
                if (m_LoadProgress == value)
                {
                    return;
                }
                m_LoadProgress = value;
                NotifyPropertyChanged("LoadProgress");
            }
        }

        private string m_LoadingMessage = null;
        public string LoadingMessage
        {
            get
            {
                return m_LoadingMessage;
            }
            set
            {
                if (m_LoadingMessage == value)
                {
                    return;
                }
                m_LoadingMessage = value;
                NotifyPropertyChanged("LoadingMessage");
            }
        }


        public MeshViewModel(Uri uri, string name)
        {
            ModelUri = uri;
            Name = name;
        }

        public void Load()
        {
            if (IsLoading || Model != null)
            {
                return;
            }

            IsLoading = true;

            LoadingMessage = "Downloading model.";
            LoadProgress = null;

            WebClient client = new WebClient();
            client.DownloadStringCompleted += delegate(object s, DownloadStringCompletedEventArgs de)
            {
                if (de.Error != null)
                {
                    LoadingMessage = "An error occured: " + de.Error.Message;
                    return;
                }

                LoadingMessage = "Processing model.";
                LoadProgress = null;

                XDocument doc = XDocument.Parse(de.Result);

                // Run the importer in a separate thread.
                Thread thread = new Thread(delegate()
                    {
                        Importer.Import(ModelUri, doc, delegate(Model model)
                        {
                            // Synch back to UI thread when done importing.
                            Deployment.Current.Dispatcher.BeginInvoke(delegate()
                            {
                                ModelInstance instance = new ModelInstance(model);
                                instance.Initialize(GraphicsDeviceManager.Current.GraphicsDevice);

                                LoadingMessage = "Downloading materials.";
                                int materialsToLoad = 0;
                                int materialsLoaded = 0;
                                foreach (Material mat in model.Materials)
                                {
                                    if (mat.DiffuseFilename != null)
                                    {
                                        materialsToLoad++;

                                        ContentManager.LoadBitmap(new Uri(mat.DiffuseFilename, UriKind.RelativeOrAbsolute), mat, delegate(Texture2D tex, object udata)
                                        {
                                            materialsLoaded++;
                                            LoadProgress = materialsLoaded / (double)materialsToLoad;

                                            Material m = (Material)udata;
                                            m.Texture = tex;

                                            // Complete the load cycle.
                                            if (LoadProgress == 1)
                                            {
                                                IsLoading = false;
                                                LoadProgress = null;
                                                Model = instance;
                                            }
                                        });
                                    }
                                }
                            });
                        });
                    });

                thread.Start();
            };

            client.DownloadProgressChanged += delegate(object sender, DownloadProgressChangedEventArgs e)
            {
                Deployment.Current.Dispatcher.BeginInvoke(delegate()
                {
                    LoadProgress = e.BytesReceived / (double)e.TotalBytesToReceive;
                });
            };

            client.DownloadStringAsync(ModelUri);

        }

        public override string ToString()
        {
            return Name ?? base.ToString();
        }

    }
}
