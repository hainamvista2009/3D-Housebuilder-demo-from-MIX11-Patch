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
using System.Collections.Generic;
using Pina.Libraries.GeometryTypes;
using System.Xml.Linq;
using System.Collections.ObjectModel;
using Pina.Libraries;
using Pina.Libraries.EffectTypes;

namespace Pina
{
    public class Library
    {
        public Dictionary<string, GeometryBase> Geometries { get; private set; }
        public Dictionary<string, Camera> Cameras { get; private set; }
        public Dictionary<string, Material> Materials { get; private set; }
        public Dictionary<string, Effect> Effects { get; private set; }
        public Dictionary<string, VisualScene> VisualScenes { get; private set; }
        public Dictionary<string, Pina.Libraries.Image> Images { get; private set; }

        public Library(XElement root)
        {
            // Add the geometries to the library
            var geometriesXml = root.Element(Xml.NS + "library_geometries");

            if (geometriesXml != null)
            {
                foreach (var geometryXml in geometriesXml.Elements(Xml.NS + "geometry"))
                {
                    GeometryBase geometry;

                    if (geometryXml.Element(Xml.NS + "mesh") != null)
                    {
                        geometry = new Mesh(geometryXml);
                    }
                    else
                    {
                        geometry = new GeometryBase(geometriesXml);
                    }

                    if (Geometries == null)
                    {
                        Geometries = new Dictionary<string, GeometryBase>();
                    }

                    Geometries.Add(geometry.Id, geometry);
                }
            }

            // Add the cameras to the library
            var camerasXml = root.Element(Xml.NS + "library_cameras");

            if (camerasXml != null)
            {
                foreach (var cameraXml in camerasXml.Elements(Xml.NS + "camera"))
                {
                    Camera camera = new Camera(cameraXml);

                    if (Cameras == null)
                    {
                        Cameras = new Dictionary<string, Camera>();
                    }

                    Cameras.Add(camera.Id, camera);
                }
            }

            // Add the materials to the library

            var materialsXml = root.Element(Xml.NS + "library_materials");

            if (materialsXml != null)
            {
                foreach (var materialXml in materialsXml.Elements(Xml.NS + "material"))
                {
                    Material material = new Material(materialXml);

                    if (Materials == null)
                    {
                        Materials = new Dictionary<string, Material>();
                    }

                    Materials.Add(material.Id, material);
                }
            }

            // Add the effects to the library

            var effectsXml = root.Element(Xml.NS + "library_effects");

            if (effectsXml != null)
            {
                foreach (var effectXml in effectsXml.Elements(Xml.NS + "effect"))
                {
                    Effect.EffectTypes effectType = Effect.GetEffectType(effectXml);

                    if (Effects == null)
                    {
                        Effects = new Dictionary<string, Effect>();
                    }

                    switch (effectType)
                    {
                        case Effect.EffectTypes.Blinn:
                            {
                                BlinnEffect effect = new BlinnEffect(effectXml);
                                Effects.Add(effect.Id, effect);
                                break;
                            }
                        case Effect.EffectTypes.Phong:
                            {
                                PhongEffect effect = new PhongEffect(effectXml);
                                Effects.Add(effect.Id, effect);
                                break;
                            }
                        case Effect.EffectTypes.Lambert:
                            {
                                LambertEffect effect = new LambertEffect(effectXml);
                                Effects.Add(effect.Id, effect);
                                break;
                            }
                        case Effect.EffectTypes.Constant:
                            {
                                ConstantEffect effect = new ConstantEffect(effectXml);
                                Effects.Add(effect.Id, effect);
                                break;
                            }
                        default:
                            {
                                throw new EffectNotSupported();
                            }
                    }
                }
            }

            // Add the visual scenes to the library

            var visualScenesXml = root.Element(Xml.NS + "library_visual_scenes");

            if (visualScenesXml != null)
            {
                foreach (var visualSceneXml in visualScenesXml.Elements(Xml.NS + "visual_scene"))
                {
                    VisualScene visualScene = new VisualScene(visualSceneXml);

                    if (VisualScenes == null)
                    {
                        VisualScenes = new Dictionary<string, VisualScene>();
                    }

                    VisualScenes.Add(visualScene.Id, visualScene);
                }
            }

            // Add the images to the libary

            var imagesXml = root.Element(Xml.NS + "library_images");

            if (imagesXml != null)
            {
                foreach (var imageXml in imagesXml.Elements(Xml.NS + "image"))
                {
                    Pina.Libraries.Image image = new Libraries.Image(imageXml);

                    if (Images == null)
                    {
                        Images = new Dictionary<string, Libraries.Image>();
                    }

                    Images.Add(image.Id, image);
                }
            }
        }
    }
}
