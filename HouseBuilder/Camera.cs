using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

using Microsoft.Xna.Framework;
using A3D;
using System.Diagnostics;

namespace HouseBuilder
{
    public class Camera : ICamera
    {
        private Matrix m_ViewTransform;
        private Matrix m_InverseViewTransform;
        public Matrix ViewTransform 
        {
            get 
            {
                return m_ViewTransform; 
            }
            set
            {
                m_ViewTransform = value;
                m_InverseViewTransform = Matrix.Invert(value);
            }
        }

        public Matrix InverseViewTransform
        {
            get
            {
                return m_InverseViewTransform;
            }
        }

        public Matrix ProjectionTransform { get; set; }

        private float m_AspectRatio;
        public float AspectRatio
        {
            get
            {
                return m_AspectRatio;
            }
            set
            {
                m_AspectRatio = value;
                ProjectionTransform = Matrix.CreatePerspectiveFieldOfView(1, m_AspectRatio, m_Near, m_Far);
            }
        }

        private float m_Near = 0.1f;
        public float Near
        {
            get
            {
                return m_Near;
            }
            set
            {
                m_Near = value;
                ProjectionTransform = Matrix.CreatePerspectiveFieldOfView(1, m_AspectRatio, m_Near, m_Far);
            }
        }

        private float m_Far = 1000.0f;
        public float Far
        {
            get
            {
                return m_Far;
            }
            set
            {
                m_Far = value;
                ProjectionTransform = Matrix.CreatePerspectiveFieldOfView(1, m_AspectRatio, m_Near, m_Far);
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

        public Nullable<Vector3> WorldToScreen(Vector3 worldPoint, Vector2 screenSize)
        {
            Vector4 worldPoint4 = new Vector4(worldPoint, 1);
            Vector4 temp = Vector4.Transform(worldPoint4, ViewTransform);
            temp = Vector4.Transform(temp, ProjectionTransform);

            if (temp.W == 0)
            {
                return null;
            }
            temp.X = temp.X / temp.W;
            temp.Y = temp.Y / temp.W;
            temp.Z = temp.Z / temp.W;


            temp.X = temp.X * 0.5f + 0.5f;
            temp.Y = temp.Y * 0.5f + 0.5f;
            temp.Z = temp.Z * 0.5f + 0.5f;

            temp.X = temp.X * screenSize.X;
            temp.Y = temp.Y * screenSize.Y;
            return new Vector3(temp.X, screenSize.Y - temp.Y, temp.Z);

        }

        public Nullable<Vector3> ScreenToWorld(Vector3 screenPoint, Vector2 screenSize)
        {
            Vector3 position = new Vector3();
            position.X = (((screenPoint.X) / (screenSize.X)) * 2f) - 1f;
            position.Y = -((((screenPoint.Y) / (screenSize.Y)) * 2f) - 1f);
            position.Z = (screenPoint.Z - m_Near) / (m_Far - m_Near);

            Vector4 screen = new Vector4(position, 1f);
            Vector4 project = Vector4.Transform(screen, Matrix.Invert(ProjectionTransform));
            Vector4 view = Vector4.Transform(project, Matrix.Invert(ViewTransform));

            Vector3 uv3 = new Vector3(view.X, view.Y, view.Z);
            if (view.W == 0)
            {
                return null;
            }
            uv3 = uv3 / view.W;

            return uv3;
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

        public Vector3 TargetPosition
        {
            set
            {
                cameraLookAtTarget = value;

                Matrix world = Matrix.CreateTranslation(cameraPosition) * orbitRotation;
                ViewTransform = Matrix.CreateLookAt(world.Translation, cameraLookAtTarget, Vector3.Up);
            }
            get
            {
                return cameraLookAtTarget;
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
