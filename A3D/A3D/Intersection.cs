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
using Microsoft.Xna.Framework;

namespace A3D
{
    public class Intersection
    {
        const float Epsilon = 0.00000001f;

        public enum RayTriangleIntersection
        {
            Degenerate,
            Disjoint,
            Intersect,
            SamePlane
        }

        static public RayTriangleIntersection IntersectRayTriangle(Ray ray, Vector3 v0, Vector3 v1, Vector3 v2, out Vector3 intersection, out Vector3 normal)
        {
            Vector3 u = v1 - v0;
            Vector3 v = v2 - v0;
            normal = Vector3.Cross(u, v);

            intersection = Vector3.Zero;

            if (normal == Vector3.Zero)
            {
                return RayTriangleIntersection.Degenerate;
            }

            Vector3 w0 = ray.Position - v0;
            float a = -Vector3.Dot(normal, w0);
            float b = Vector3.Dot(normal, ray.Direction);
            if (Math.Abs(b) < Epsilon) // parallel
            {
                if (a == 0)
                {
                    return RayTriangleIntersection.SamePlane;
                }
                else
                {
                    return RayTriangleIntersection.Disjoint;
                }
            }
            float r = a / b;
            if (r < 0.0f)
            {
                return RayTriangleIntersection.Disjoint;
            }

            intersection = ray.Position + r * ray.Direction;

            // check if intersection point is inside the triangle.

            float uu = Vector3.Dot(u, u);
            float uv = Vector3.Dot(u, v);
            float vv = Vector3.Dot(v, v);
            Vector3 w = intersection - v0;
            float wu = Vector3.Dot(w, u);
            float wv = Vector3.Dot(w, v);
            float D = uv*uv - uu*vv;

            float s = (uv * wv - vv * wu) / D;
            if (s < 0.0f || s > 1.0f)
            {
                return RayTriangleIntersection.Disjoint;
            }
            float t = (uv * wu - uu * wv) / D;
            if (t < 0.0f || (s+t) > 1.0f)
            {
                return RayTriangleIntersection.Disjoint;
            }

            return RayTriangleIntersection.Intersect;
        }
    }
}
