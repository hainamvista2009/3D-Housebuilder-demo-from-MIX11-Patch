using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Shapes;
using Microsoft.Xna.Framework;
using A3D;

namespace RenderTest
{
    public class Camera : ICamera
    {
        public Matrix ViewTransform { get; set; } // View
        public Matrix ProjectionTransform { get; set; }

        private float aspectRatio;
        public float AspectRatio
        {
            get
            {
                return aspectRatio;
            }
            set
            {
                aspectRatio = value;
                ProjectionTransform = Matrix.CreatePerspectiveFieldOfView(1, aspectRatio, 0.1f, 1000.0f);
            }
        }

        Vector3 cameraPosition;
        Vector3 cameraLookAtTarget;
        Matrix orbitRotation;

        public Camera(float aspectRatio)
        {
            AspectRatio = aspectRatio;
            cameraPosition = new Vector3(0.0f, 0.0f, -20.0f);// new Vector3(0, 0, 1.5f);
            orbitRotation = Matrix.Identity;
            cameraLookAtTarget = new Vector3(0.0f, 0.0f, 0.0f);// Vector3.Zero;
            ViewTransform = Matrix.CreateLookAt(cameraPosition, cameraLookAtTarget, Vector3.Up);
        }

        public Vector3 Position
        {
            set
            {
                cameraPosition = value;

                Matrix world = Matrix.CreateTranslation(cameraPosition) * orbitRotation;
                ViewTransform = Matrix.CreateLookAt(world.Translation, cameraLookAtTarget, Vector3.Up);
            }
            get
            {
                return cameraPosition;
            }
        }

        public Matrix OrbitRotation
        {
            set
            {
                orbitRotation = value;

                Matrix world = Matrix.CreateTranslation(cameraPosition) * orbitRotation;
                ViewTransform = Matrix.CreateLookAt(world.Translation, cameraLookAtTarget, Vector3.Up);
            }
            get
            {
                return orbitRotation;
            }
        }
    }
}
