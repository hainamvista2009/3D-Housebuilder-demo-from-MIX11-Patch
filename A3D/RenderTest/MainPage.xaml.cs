using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Microsoft.Xna.Framework.Graphics;
using System.Xml.Linq;
using A3D;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Silverlight;

namespace RenderTest
{
    public partial class MainPage : UserControl
    {
        Camera m_Camera;
        bool m_Loaded;
        private GraphicsDevice m_GraphicsDevice;

        //Texture2D m_NormalTexture;
        ModelInstance m_ModelInstance;

        public MainPage()
        {
            InitializeComponent();

            Viewport3D.SizeChanged += new SizeChangedEventHandler(MainPage_SizeChanged);
            Viewport3D.Loaded += new RoutedEventHandler(OnLoaded);
            Viewport3D.Draw += new EventHandler<DrawEventArgs>(OnDraw);

            m_Camera = new Camera((float)(Viewport3D.Width / Viewport3D.Height));

            //ContentManager.LoadBitmap(new Uri("Textures/08_normalmap.png", UriKind.Relative), delegate(Texture2D tex)
            //{
            //    m_NormalTexture = tex;
            //});
        }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!m_Loaded || !m_IsLoading)
            {
                m_IsLoading = true;
                WebClient client = new WebClient();
                client.DownloadStringCompleted += delegate(object s, DownloadStringCompletedEventArgs de)
                {
                    if (de.Error != null)
                    {
                        return;
                    }

                    XDocument doc = XDocument.Parse(de.Result);
                    Importer.Import(doc, delegate(Model model)
                    {
                        
                        m_ModelInstance = new ModelInstance(model);
                        m_ModelInstance.Initialize(GraphicsDeviceManager.Current.GraphicsDevice);

                        Dictionary<string, string> materialFilename = new Dictionary<string, string>
                            {
                                { "lambert27", "HouseLit/house5-initialShadingGroup-pCube1.png" },
                                { "lambert28", "HouseLit/house5-lambert25SG-polySurface2.png" },
                                { "lambert29", "HouseLit/house5-lambert26SG-polySurface2.png" },
                                { "lambert30", "HouseLit/house5-lambert24SG-polySurface1.png" },
                                { "lambert31", "HouseLit/house5-lambert24SG-polySurface3.png" },
                                { "lambert32", "HouseLit/house5-lambert25SG-polySurface4.png" },
                                { "lambert33", "HouseLit/house5-lambert26SG-polySurface4.png" },
                                { "lambert34", "HouseLit/house5-lambert25SG-polySurface5.png" },
                                { "lambert35", "HouseLit/house5-lambert26SG-polySurface5.png" },
                                { "lambert36", "HouseLit/house5-lambert24SG-polySurface6.png" },
                                { "lambert37", "HouseLit/pCubeShape27_color.png" }
                                //{ "phong3", "House/grass.jpg" },
                                //{ "roof", "House/roofTile.jpg" },
                                //{ "Walls", "House/siding.jpg" },
                                //{ "phong2", "House/door.jpg" },
                                //{ "stairs", "House/ConcreteTexture.jpg" }
                            };
                        foreach (Material mat in model.Materials)
                        {
                            string filename;
                            if (materialFilename.TryGetValue(mat.Name, out filename))
                            {
                                ContentManager.LoadBitmap(new Uri(filename, UriKind.RelativeOrAbsolute), mat, delegate(Texture2D tex, object udata)
                                {
                                    Material m = (Material)udata;
                                    m.Texture = tex;
                                });
                            }
                            else
                            {
                                Console.WriteLine("NEED MAT: " + mat.Name);
                                //throw new Exception("NO MATERIAL DEFINED");
                            }
                            //ContentManager.LoadBitmap(new Uri("Textures/08_normalmap.png", UriKind.Relative), delegate(Texture2D tex)
                            //{
                            //    m_NormalTexture = tex;
                            //});
                        }
                        m_Loaded = true;
                    });
                };

                client.DownloadStringAsync(new Uri("HouseLit/testTexturesLights.dae", UriKind.Relative));
            }
        }

        bool m_IsLoading = false;

        void OnDraw(object sender, DrawEventArgs e)
        {
          
            m_GraphicsDevice = e.GraphicsDevice;


            //if (m_NormalBitmap != null && m_NormalTexture == null)
            //{
            //    m_NormalTexture = ContentManager.LoadTexture(m_GraphicsDevice, m_NormalBitmap);
            //}

            Update();

            
            m_GraphicsDevice.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Microsoft.Xna.Framework.Color.Transparent, 1.0f, 0);
            

            if (m_Loaded)
            {
                //if (m_NormalTexture != null)
                //{
                //    m_GraphicsDevice.Textures[0] = m_NormalTexture;
                //}
                m_ModelInstance.Draw(m_GraphicsDevice, e.TotalTime, m_Camera);
            }

            e.InvalidateSurface();
        }

        // Camera orbit
        float orbitY = 0;
        float orbitX = 0;
        void Update()
        {
            // Zoom
            if (Keyboard.IsKeyDown(Key.Up))
                m_Camera.Position += new Vector3(0.0f, 0.0f, -1.0f);

            if (Keyboard.IsKeyDown(Key.Down))
                m_Camera.Position += new Vector3(0.0f, 0.0f, 1.0f);

            // Orbit
            if (Keyboard.IsKeyDown(Key.Right))
            {
                //orbitY += Microsoft.Xna.Framework.MathHelper.ToRadians(2);
                //m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(orbitY, orbitX, 0);
                m_ModelInstance.WorldTransform *= Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(Microsoft.Xna.Framework.MathHelper.ToRadians(2), 0, 0);
            }

            if (Keyboard.IsKeyDown(Key.Left))
            {
                //orbitY -= Microsoft.Xna.Framework.MathHelper.ToRadians(2);
                //m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(orbitY, orbitX, 0);
                m_ModelInstance.WorldTransform *= Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(Microsoft.Xna.Framework.MathHelper.ToRadians(-2), 0, 0);
            }

            if (Keyboard.IsKeyDown(Key.PageDown))
            {
                orbitX += MathHelper.ToRadians(2);
                MathHelper.Clamp(orbitX, MathHelper.ToRadians(-80), MathHelper.ToRadians(80));
                m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(orbitY, orbitX, 0);
            }

            if (Keyboard.IsKeyDown(Key.PageUp))
            {
                orbitX -= MathHelper.ToRadians(2);
                orbitX = MathHelper.Clamp(orbitX, MathHelper.ToRadians(-80), MathHelper.ToRadians(80));
                m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(orbitY, orbitX, 0);
            }

            //if (mouseMoveDelta.X != 0 || mouseMoveDelta.Y != 0)
            //{
            //    orbitX += MathHelper.ToRadians(4.0f * ((float)mouseMoveDelta.Y) / (float)h);
            //    orbitX = MathHelper.Clamp(orbitX, MathHelper.ToRadians(-80), MathHelper.ToRadians(80));

            //    orbitY += MathHelper.ToRadians(4.0f * ((float)mouseMoveDelta.X) / (float)w);
            //    m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(orbitY, orbitX, 0);
            //}
        }

        //
        // Keyboard
        //
        void OnKeyDown(object sender, KeyEventArgs e)
        {
            Keyboard.SetKeyDown(e.Key, true);
        }

        void OnKeyUp(object sender, KeyEventArgs e)
        {
            Keyboard.SetKeyDown(e.Key, false);
        }

        void MainPage_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            //Viewport3D.Width = ActualWidth;
            //Viewport3D.Height = ActualHeight;
            m_Camera.AspectRatio = (float)(Viewport3D.ActualWidth / Viewport3D.ActualHeight);
        }
    }
}
