using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;

namespace MeshMender
{
    public abstract class CanSmoothChecker
    {
        abstract public bool CanSmooth(Triangle t1, Triangle t2, float minCreaseAngle);
    }

    public class CanSmoothNormalsChecker : CanSmoothChecker
    {
        public override bool CanSmooth(Triangle t1, Triangle t2, float minCreaseAngle)
        {
            //for checking the angle, we want these to be normalized,
            //they may not be for whatever reason
            Vector3 tmp1;
            Vector3 tmp2;
            Vector3.Normalize(ref t1.Normal, out tmp1);
            Vector3.Normalize(ref t2.Normal, out tmp2);

            if (Vector3.Dot(tmp1, tmp2) >= minCreaseAngle)
            {
                return true;
            }
            else if ((tmp1 == new Vector3(0, 0, 0)) && (tmp2 == new Vector3(0, 0, 0)))
            {
                // check for them both being null, then they are 
                // welcome to smooth no matter what the minCreaseAngle is
                return true;
            }
            return false;
        }
    }

    public class CanSmoothTangentsChecker : CanSmoothChecker
    {
        public override bool CanSmooth(Triangle t1, Triangle t2, float minCreaseAngle)
        {
            //for checking the angle, we want these to be normalized,
            //they may not be for whatever reason
            Vector3 tmp1;
            Vector3 tmp2;
            Vector3.Normalize(ref t1.Tangent, out tmp1);
            Vector3.Normalize(ref t2.Tangent, out tmp2);

            if (Vector3.Dot(tmp1, tmp2) >= minCreaseAngle)
            {
                return true;
            }
            else if ((tmp1 == new Vector3(0, 0, 0)) && (tmp2 == new Vector3(0, 0, 0)))
            {
                // check for them both being null, then they are 
                // welcome to smooth no matter what the minCreaseAngle is
                return true;
            }
            return false;
        }
    }

    public class CanSmoothBinormalsChecker : CanSmoothChecker
    {
        public override bool CanSmooth(Triangle t1, Triangle t2, float minCreaseAngle)
        {
            //for checking the angle, we want these to be normalized,
            //they may not be for whatever reason
            Vector3 tmp1;
            Vector3 tmp2;
            Vector3.Normalize(ref t1.Binormal, out tmp1);
            Vector3.Normalize(ref t2.Binormal, out tmp2);

            if (Vector3.Dot(tmp1, tmp2) >= minCreaseAngle)
            {
                return true;
            }
            else if ((tmp1 == new Vector3(0, 0, 0)) && (tmp2 == new Vector3(0, 0, 0)))
            {
                // check for them both being null, then they are 
                // welcome to smooth no matter what the minCreaseAngle is
                return true;
            }
            return false;
        }
    }
}
