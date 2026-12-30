using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using System.Diagnostics;

namespace MeshMender
{
    public class MeshMender
    {
        float MinNormalsCreaseCosAngle;
        float MinTangentsCreaseCosAngle;
        float MinBinormalsCreaseCosAngle;
        float WeightNormalsByArea;
        bool m_RespectExistingSplits;
        long m_originalNumVerts;
        IList<Triangle> m_Triangles = new List<Triangle>();

        Dictionary<Vector3, IList<long>> m_VertexChildrenMap = new Dictionary<Vector3, IList<long>>();

        public MeshMender()
        {
            MinNormalsCreaseCosAngle = 0.3f;
            MinTangentsCreaseCosAngle = 0.0f;
            MinBinormalsCreaseCosAngle = 0.0f;
            WeightNormalsByArea = 0.0f;
            m_RespectExistingSplits = false;
        }

        ~MeshMender()
        {
        }

        public bool Mend(IList<Vertex> theVerts, IList<int> theIndices, IList<int> mappingNewToOldVert, float minNormalsCreaseCosAngle = 0.0f, float minTangentsCreaseCosAngle = 0.0f, float minBinormalsCreaseCosAngle = 0.0f, float weightNormalsByArea = 1.0f, bool computeNormals = true, bool respectExistingSplits = false, bool fixCylindricalWrapping = false)
        {
            MinNormalsCreaseCosAngle = minNormalsCreaseCosAngle;
            MinTangentsCreaseCosAngle = minTangentsCreaseCosAngle;
            MinBinormalsCreaseCosAngle = minBinormalsCreaseCosAngle;
            WeightNormalsByArea = weightNormalsByArea;
            m_RespectExistingSplits = respectExistingSplits;

            //fix cylindrical should happen before we do any other calculations
            if (fixCylindricalWrapping)
            {
                FixCylindricalWrapping(theVerts, theIndices, mappingNewToOldVert);
            }

            SetUpData(theVerts, theIndices, mappingNewToOldVert, computeNormals);

            //for each unique position
            foreach (KeyValuePair<Vector3, IList<long>> entry in m_VertexChildrenMap)
            {
                Vector3 workingPosition = entry.Key;
                IList<long> possibleNeighbors = entry.Value;
                if (computeNormals)
                {
                    ProcessNormals(possibleNeighbors, theVerts, mappingNewToOldVert, workingPosition);
                }
                ProcessTangents(possibleNeighbors, theVerts, mappingNewToOldVert, workingPosition);
                ProcessBinormals(possibleNeighbors, theVerts, mappingNewToOldVert, workingPosition);
            }

            UpdateTheIndicesWithFinalIndices(theIndices);
            OrthogonalizeTangentsAndBinormals(theVerts);

            return true;
        }

        private void OrthogonalizeTangentsAndBinormals(IList<Vertex> theVerts)
        {
            //put our tangents and binormals through the final orthogonalization
            //with the final processed normals
            int len = theVerts.Count;
            for (int i = 0; i < len; ++i)
            {
                //Debug.Assert(theVerts[i].Normal.Length() > 0.00001f, "found zero length normal when calculating tangent basis!, if you are not using mesh mender to compute normals, you must still pass in valid normals to be used when calculating tangents and binormals.");

                //now with T and B and N we can get from tangent space to object space
                //but we want to go the other way, so we need the inverse
                //of the T, B,N matrix
                //we can use the Gram-Schmidt algorithm to find the newTangent and the newBinormal
                //newT = T - (N dot T)N
                //newB = B - (N dot B)N - (newT dot B)newT

                //NOTE: this should maybe happen with the final smoothed N, T, and B
                //will try it here and see what the results look like

                Vector3 tmpTan = theVerts[i].Tangent;
                Vector3 tmpNorm = theVerts[i].Normal;
                Vector3 tmpBin = theVerts[i].Binormal;


                Vector3 newT = tmpTan - (Vector3.Dot(tmpNorm, tmpTan) * tmpNorm);
                Vector3 newB = tmpBin - (Vector3.Dot(tmpNorm, tmpBin) * tmpNorm)
                                    - (Vector3.Dot(newT, tmpBin) * newT);

                Vector3.Normalize(ref newT, out theVerts[i].Tangent);
                Vector3.Normalize(ref newB, out theVerts[i].Binormal);

                //this is where we can do a final check for zero length vectors
                //and set them to something appropriate
                float lenTan = theVerts[i].Tangent.Length();
                float lenBin = theVerts[i].Binormal.Length();

                if ((lenTan <= 0.001f) || (lenBin <= 0.001f)) //should be approx 1.0f
                {
                    //the tangent space is ill defined at this vertex
                    //so we can generate a valid one based on the normal vector,
                    //which I'm assuming is valid!

                    if (lenTan > 0.5f)
                    {
                        //the tangent is valid, so we can just use that
                        //to calculate the binormal
                        Vector3.Cross(ref theVerts[i].Normal, ref theVerts[i].Tangent, out theVerts[i].Binormal);
                        //D3DXVec3Cross(&(theVerts[i].binormal), &(theVerts[i].normal), &(theVerts[i].tangent) );

                    }
                    else if (lenBin > 0.5)
                    {
                        //the binormal is good and we can use it to calculate
                        //the tangent
                        Vector3.Cross(ref theVerts[i].Binormal, ref theVerts[i].Normal, out theVerts[i].Tangent);
                        //D3DXVec3Cross(&(theVerts[i].tangent), &(theVerts[i].binormal), &(theVerts[i].normal) );
                    }
                    else
                    {
                        //both vectors are invalid, so we should create something
                        //that is at least valid if not correct
                        Vector3 xAxis = new Vector3(1.0f, 0.0f, 0.0f);
                        Vector3 yAxis = new Vector3(0.0f, 1.0f, 0.0f);
                        //I'm checking two possible axis, because the normal could be one of them,
                        //and we want to chose a different one to start making our valid basis.
                        //I can find out which is further away from it by checking the dot product
                        Vector3 startAxis;


                        if (Vector3.Dot(xAxis, theVerts[i].Normal) < Vector3.Dot(yAxis, theVerts[i].Normal))
                        //if( D3DXVec3Dot(&xAxis, &(theVerts[i].normal) )  <  D3DXVec3Dot(&yAxis, &(theVerts[i].normal) ) )
                        {
                            //the xAxis is more different than the yAxis when compared to the normal
                            startAxis = xAxis;
                        }
                        else
                        {
                            //the yAxis is more different than the xAxis when compared to the normal
                            startAxis = yAxis;
                        }

                        Vector3.Cross(ref theVerts[i].Normal, ref startAxis, out theVerts[i].Tangent);
                        Vector3.Cross(ref theVerts[i].Normal, ref theVerts[i].Tangent, out theVerts[i].Binormal);
                        //D3DXVec3Cross(&(theVerts[i].tangent), &(theVerts[i].normal), &startAxis );
                        //D3DXVec3Cross(&(theVerts[i].binormal), &(theVerts[i].normal), &(theVerts[i].tangent) );

                    }
                }
                else
                {
                    //one final sanity check, make sure that they tangent and binormal are different enough
                    if (Vector3.Dot(theVerts[i].Binormal, theVerts[i].Tangent) > 0.999f)
                    {
                        //then they are too similar lets make them more different
                        //D3DXVec3Cross(&(theVerts[i].binormal), &(theVerts[i].normal), &(theVerts[i].tangent) );
                        Vector3.Cross(ref theVerts[i].Normal, ref theVerts[i].Tangent, out theVerts[i].Binormal);
                    }

                }

            }
        }

        private void UpdateTheIndicesWithFinalIndices(IList<int> theIndices)
        {
            //theIndices is assumed to be filled with a copy of the in Indices.

            Debug.Assert(((theIndices.Count / 3) == m_Triangles.Count), "invalid number of tris, or indices.");
            //Note that we do not change the number or the order of indices at all,
            //so we just need to copy the triangles indices to the output.
            int oIndex = 0;

            for (int i = 0; i < m_Triangles.Count; ++i)
            {
                theIndices[oIndex + 0] = (int)m_Triangles[i].Indices[0];
                theIndices[oIndex + 1] = (int)m_Triangles[i].Indices[1];
                theIndices[oIndex + 2] = (int)m_Triangles[i].Indices[2];
                oIndex += 3;
            }
        }

        private void ProcessBinormals(IList<long> possibleNeighbors, IList<Vertex> theVerts, IList<int> mappingNewToOldVert, Vector3 workingPosition)
        {
            IList<IList<long>> neighborGroups =  new List<IList<long>>();//a fresh group for each pass


		    //reset each triangle to prepare for smoothing group building
		    int i;
		    for(i =0; i < possibleNeighbors.Count; ++i )
		    {
			    m_Triangles[ (int)possibleNeighbors[i] ].Reset();
		    }

		    //now start building groups
		    CanSmoothBinormalsChecker canSmoothBinormalsChecker = new CanSmoothBinormalsChecker();
		    for(i =0; i < possibleNeighbors.Count; ++i )
		    {
			    Triangle currTri = m_Triangles[ (int)possibleNeighbors[i] ];
			    Debug.Assert(currTri != null);
			    if(!currTri.Handled)
			    {
				    BuildGroups(ref currTri, ref possibleNeighbors, 
							    ref neighborGroups, ref theVerts,
							    canSmoothBinormalsChecker ,MinBinormalsCreaseCosAngle );
			    }
		    }

		    IList<Vector3> groupBinormalVectors = new List<Vector3>();
		
		    for(i=0; i<neighborGroups.Count; ++i)
		    {
			    Vector3 gbinormal = new Vector3(0,0,0);
			    for(int t = 0; t < neighborGroups[i].Count; ++t)//for each triangle in the group, 
			    {
				    long tID = neighborGroups[i][t];
				    gbinormal+=  m_Triangles[(int)tID].Binormal;
			    }
			    Vector3.Normalize( ref gbinormal, out gbinormal );
			    groupBinormalVectors.Add(gbinormal);
		    }
		
		    //next step, ensure that triangles in different groups are not
		    //sharing vertices. and give the shared vertex their new group vector
		    IList<long> otherGroupsIndices = new List<long>();
		    for( i = 0; i < neighborGroups.Count; ++i )
		    {
			    IList<long> curGroup = neighborGroups[ i ];
                IList<long> thisGroupIndices = new List<long>();

			    for( int t = 0; t < curGroup.Count; ++t ) //for each tri
			    {
				    long tID = curGroup[ t ];
				    for(int indx = 0; indx < 3 ; ++indx)//for each vert in that tri
				    {
					    //if it is at the positions in question
					    if( theVerts[ (int)m_Triangles[(int)tID].Indices[indx] ].Position  == workingPosition)
					    {
						    //see if another group is already using this vert
                            if(otherGroupsIndices.Contains( m_Triangles[(int)tID].Indices[indx] ))
						    //if(otherGroupsIndices.find( m_Triangles[tID].indices[indx] ) != otherGroupsIndices.end() )
						    {
							    //then we need to make a new vertex
							    Vertex ov;
							    ov = theVerts[ (int)m_Triangles[(int)tID].Indices[indx] ];
							    ov.Binormal = groupBinormalVectors[i];
							    long oldIndex = m_Triangles[(int)tID].Indices[indx];
							    long newIndex = theVerts.Count;
							    theVerts.Add(ov);
							    AppendToMapping( oldIndex , m_originalNumVerts , mappingNewToOldVert);
							    UpdateIndices(oldIndex,newIndex,curGroup);
						    }
						    else
						    {
							    //otherwise, just update it with the new vector
							    theVerts[ (int)m_Triangles[(int)tID].Indices[indx] ].Binormal = groupBinormalVectors[i];
						    }

						    //store that we have used this index, so other groups can check
						    thisGroupIndices.Add(m_Triangles[(int)tID].Indices[indx]);
					    }
				    }
				
			    }
			
                foreach(long item in thisGroupIndices)
                {
                    otherGroupsIndices.Add(item);
                }
                //for(std::set<size_t>::iterator it = thisGroupIndices.begin(); it!= thisGroupIndices.end() ; ++it)
                //{
                //    otherGroupsIndices.insert(*it);
                //}

		    }
        }

        private void ProcessTangents(IList<long> possibleNeighbors, IList<Vertex> theVerts, IList<int> mappingNewToOldVert, Vector3 workingPosition)
        {
            IList<IList<long>> neighborGroups = new List<IList<long>>();//a fresh group for each pass

            //reset each triangle to prepare for smoothing group building
            int i;
            for (i = 0; i < possibleNeighbors.Count; ++i)
            {
                m_Triangles[(int)possibleNeighbors[i]].Reset();
            }

            //now start building groups
            CanSmoothTangentsChecker canSmoothTangentsChecker = new CanSmoothTangentsChecker();
            for (i = 0; i < possibleNeighbors.Count; ++i)
            {
                Triangle currTri = m_Triangles[(int)possibleNeighbors[i]];
                Debug.Assert(currTri != null);
                if (!currTri.Handled)
                {
                    BuildGroups(ref currTri, ref possibleNeighbors,
                                ref neighborGroups, ref theVerts,
                                canSmoothTangentsChecker, MinTangentsCreaseCosAngle);
                }
            }

            List<Vector3> groupTangentVectors = new List<Vector3>();

            for (i = 0; i < neighborGroups.Count; ++i)
            {
                Vector3 gtang = new Vector3(0, 0, 0);
                for (int t = 0; t < neighborGroups[i].Count; ++t)//for each triangle in the group, 
                {
                    long tID = neighborGroups[i][t];
                    gtang += m_Triangles[(int)tID].Tangent;
                }
                Vector3.Normalize(ref gtang, out gtang);
                groupTangentVectors.Add(gtang);
            }

            //next step, ensure that triangles in different groups are not
            //sharing vertices. and give the shared vertex their new group vector
            List<long> otherGroupsIndices = new List<long>();
            for (i = 0; i < neighborGroups.Count; ++i)
            {
                IList<long> curGroup = neighborGroups[i];
                List<long> thisGroupIndices = new List<long>();

                for (int t = 0; t < curGroup.Count; ++t) //for each tri
                {
                    long tID = curGroup[t];
                    for (int indx = 0; indx < 3; indx++)//for each vert in that tri
                    {
                        //if it is at the positions in question
                        if (theVerts[(int)m_Triangles[(int)tID].Indices[indx]].Position == workingPosition)
                        {
                            //see if another group is already using this vert
                            if (otherGroupsIndices.Contains(m_Triangles[(int)tID].Indices[indx]))
                            //if(otherGroupsIndices.find( m_Triangles[tID].indices[indx] ) != otherGroupsIndices.end() )
                            {
                                //then we need to make a new vertex
                                Vertex ov = theVerts[(int)m_Triangles[(int)tID].Indices[indx]];
                                ov.Tangent = groupTangentVectors[i];
                                long oldIndex = m_Triangles[(int)tID].Indices[indx];
                                long newIndex = theVerts.Count;
                                theVerts.Add(ov);
                                AppendToMapping(oldIndex, m_originalNumVerts, mappingNewToOldVert);
                                UpdateIndices(oldIndex, newIndex, curGroup);
                            }
                            else
                            {
                                //otherwise, just update it with the new vector
                                theVerts[(int)m_Triangles[(int)tID].Indices[indx]].Tangent = groupTangentVectors[i];
                            }

                            //store that we have used this index, so other groups can check
                            thisGroupIndices.Add(m_Triangles[(int)tID].Indices[indx]);
                        }
                    }

                }

                foreach (long item in thisGroupIndices)
                {
                    otherGroupsIndices.Add(item);
                }
                //for(std::set<size_t>::iterator it = thisGroupIndices.begin(); it!= thisGroupIndices.end() ; ++it)
                //{
                //    otherGroupsIndices.insert(*it);
                //}
            }


        }

        private void FixCylindricalWrapping(IList<Vertex> theVerts, IList<int> theIndices, IList<int> mappingNewToOldVert)
        {
            //when using cylindrical texture coordinate generation,
            //you can end up with triangles that have <s,t> coordinates like
            // <0,0.9> -------------> <0,0>
            // and
            // <0,0.9> -------------> <0,0.1>
            //this will cause the texture to be mapped from 0.9 back to 0.0 or 0.1 when
            //what you really want it to do is 
            //wrap arround to 1.0, then start from 0.0 again.
            //to fix this, we can duplicate a vertex and add 1.0 to the wrapped texture coordinate
            //we need to do this for both the S and the T directions.

            long index;
            for (index = 0; index < theIndices.Count; index += 3)
            {
                //for each triangle
                List<int> alreadyDuped = new List<int>();


                for (int begin = 0; begin < 3; ++begin)
                {
                    int end = begin + 1;
                    if (begin == 2)
                    {
                        end = 0;
                    }
                    //for each   begin -> end   edge

                    float sBegin = theVerts[(int)(theIndices[(int)(index + begin)])].UV.X;
                    float sEnd = theVerts[(int)(theIndices[(int)(index + end)])].UV.Y;

                    if (sBegin <= 1.0f && sEnd <= 1.0f && sBegin >= 0.0f && sEnd >= 0.0f)
                    {
                        //we only handle coordinates between 0 and 1 for the cylindrical wrappign fix
                        if (Math.Abs(sBegin - sEnd) > 0.5f)
                        {
                            int theOneToDupe = begin;
                            //we have some wrapping going on.
                            if (sBegin > sEnd)
                            {
                                theOneToDupe = end;
                            }

                            if (!alreadyDuped.Contains(theOneToDupe))
                            {
                                long oldIndex = theIndices[(int)(index + theOneToDupe)];
                                Vertex theDupe = theVerts[(int)(oldIndex)];
                                alreadyDuped.Add(theOneToDupe);
                                theDupe.UV.X += 1.0f;
                                theIndices[(int)(index + theOneToDupe)] = (int)theVerts.Count;
                                theVerts.Add(theDupe);
                                AppendToMapping( oldIndex , m_originalNumVerts , mappingNewToOldVert);
                            }
                            else
                            {
                                theVerts[(int)(theIndices[(int)(index + theOneToDupe)])].UV.X += 1.0f;
                            }
                        }
                    }



                    float tBegin = theVerts[(int)(theIndices[(int)(index + begin)])].UV.Y;
                    float tEnd = theVerts[(int)(theIndices[(int)(index + end)])].UV.Y;

                    if (tBegin <= 1.0f && tEnd <= 1.0f && tBegin >= 0.0f && tEnd >= 0.0f)
                    {
                        //we only handle coordinates between 0 and 1 for the cylindrical wrappign fix
                        if (Math.Abs(tBegin - tEnd) > 0.5f)
                        {
                            int theOneToDupe = begin;
                            //we have some wrapping going on.
                            if (tBegin > tEnd)
                            {
                                theOneToDupe = end;
                            }
                            if (!alreadyDuped.Contains(theOneToDupe))
                            {
                                long oldIndex = theIndices[(int)(index + theOneToDupe)];
                                Vertex theDupe = theVerts[(int)(oldIndex)];
                                alreadyDuped.Add(theOneToDupe);
                                theDupe.UV.Y += 1.0f;
                                theIndices[(int)(index + theOneToDupe)] = (int)theVerts.Count;
                                theVerts.Add(theDupe);
                                AppendToMapping( oldIndex , m_originalNumVerts , mappingNewToOldVert);
                            }
                            else
                            {
                                theVerts[(int)(theIndices[(int)(index + theOneToDupe)])].UV.Y += 1.0f;
                            }
                        }
                    }


                }
            }

        }

        private void AppendToMapping(
                        long oldIndex,
						long originalNumVerts,
						IList<int> mappingNewToOldVert)
        {
	        if( oldIndex >= originalNumVerts )
	        {
		        //then this is a newer vertex we are mapping to another vertex we created in meshmender.
		        //we need to find the original old vertex index to map to.
		        // so we can just use the mapping
	
		        //that is to say, just keep the same mapping for this new one.
		        int originalVertIndex = mappingNewToOldVert[(int)oldIndex];
		        Debug.Assert( originalVertIndex < originalNumVerts );
		
		        mappingNewToOldVert.Add( originalVertIndex ); 
	        }
	        else
	        {
		        //this is mapping to an original vertex
		        mappingNewToOldVert.Add( (int)oldIndex );
	        }
        }

        private void SetUpData(
				  IList< Vertex >    theVerts,
				  IList< int > theIndices,
				  IList< int > mappingNewToOldVert,
				  bool computeNormals)
        {
	        Debug.Assert( ((theIndices.Count%3 )== 0), "expected the indices to be a multiple of 3");
	        int i;

	        //initialize the mapping
            for (i = 0; i < theVerts.Count; ++i)
            {
                mappingNewToOldVert.Add((int)i);
            }
	        m_originalNumVerts = theVerts.Count;

	        //set up our triangles
	        for(i = 0; i < theIndices.Count; i += 3)
	        {
		        Triangle t = new Triangle();

		        t.Indices[0] = theIndices[i+0];
                t.Indices[1] = theIndices[i + 1];
                t.Indices[2] = theIndices[i + 2];

		        //set up bin, norm, and tan
		        SetUpFaceVectors(ref t, theVerts, computeNormals);
		
		        t.MyID = m_Triangles.Count;//set id, to my index into m_Triangles
		        m_Triangles.Add(t);
	        }

	        //build vertex position/traingle pairings.
	        //we use the position and not the actual vertex, because there may
	        //be multiple coppies of the same vertex for textureing
	        //but we don't want that to 
	        //effect our decisions about normal smoothing.  
	        //note: maybe this should be an option, the position thing.
            for (i = 0; i < m_Triangles.Count; ++i)
            {

                for (long indx = 0; indx < 3; ++indx)
                {
                    Vector3 v = theVerts[(int)m_Triangles[i].Indices[indx]].Position;
                    IList<long> triangleList;
                    if (m_VertexChildrenMap.TryGetValue(v, out triangleList))
                    {
                        triangleList.Add((long)i);
                    }
                    else
                    {
                        m_VertexChildrenMap[v] = new List<long>
                        {
                            (long)i
                        };
                        
                    }
                }
            }
        }

        //sets up the normal, binormal, and tangent for a triangle
        //assumes the triangle indices are set to match whats in the verts
        private void SetUpFaceVectors(ref Triangle t, IList< Vertex >verts, bool computeNormals)
        {

	        if(computeNormals)
	        {
                Vector3 edge0 = verts[(int)t.Indices[1]].Position - verts[(int)t.Indices[0]].Position;
                Vector3 edge1 = verts[(int)t.Indices[2]].Position - verts[(int)t.Indices[0]].Position;


                Vector3.Cross(ref edge0, ref edge1, out t.Normal);

		        if( WeightNormalsByArea < 1.0f )
		        {
			        
			        Vector3 normalizedNorm;
                    Vector3.Normalize(ref t.Normal, out normalizedNorm);
			        
			        Vector3 finalNorm = (normalizedNorm * (1.0f - WeightNormalsByArea)) + (t.Normal * WeightNormalsByArea);
			        t.Normal = finalNorm;
		        }

	        }
	        //need to set up tangents, and binormals here
	        GetGradients(  verts[ (int)t.Indices[0] ],
                           verts[(int)t.Indices[1]],
                           verts[(int)t.Indices[2]],
                           ref t.Tangent,
                           ref t.Binormal);
        }

        
        private void GetGradients( Vertex v0,
                                       Vertex v1,
                                       Vertex v2,
                                       ref Vector3 tangent,
                                       ref Vector3 binormal)
        {
	        //using Eric Lengyel's approach with a few modifications
	        //from Mathematics for 3D Game Programmming and Computer Graphics
	        // want to be able to trasform a vector in Object Space to Tangent Space
	        // such that the x-axis cooresponds to the 's' direction and the
	        // y-axis corresponds to the 't' direction, and the z-axis corresponds
	        // to <0,0,1>, straight up out of the texture map

	        //let P = v1 - v0
            Vector3 P = v1.Position - v0.Position;
	        //let Q = v2 - v0
            Vector3 Q = v2.Position - v0.Position;
            float s1 = v1.UV.X - v0.UV.X;
            float t1 = v1.UV.Y - v0.UV.Y;
            float s2 = v2.UV.X - v0.UV.X;
            float t2 = v2.UV.Y - v0.UV.Y;


	        //we need to solve the equation
	        // P = s1*T + t1*B
	        // Q = s2*T + t2*B
	        // for T and B


	        //this is a linear system with six unknowns and six equatinos, for TxTyTz BxByBz
	        //[px,py,pz] = [s1,t1] * [Tx,Ty,Tz]
	        // qx,qy,qz     s2,t2     Bx,By,Bz

	        //multiplying both sides by the inverse of the s,t matrix gives
	        //[Tx,Ty,Tz] = 1/(s1t2-s2t1) *  [t2,-t1] * [px,py,pz]
	        // Bx,By,Bz                      -s2,s1	    qx,qy,qz  

	        //solve this for the unormalized T and B to get from tangent to object space

	
	        float tmp = 0.0f;
	        if(Math.Abs(s1*t2 - s2*t1) <= 0.0001f)
	        {
		        tmp = 1.0f;
	        }
	        else
	        {
		        tmp = 1.0f/(s1*t2 - s2*t1 );
	        }
	
	        tangent.X = (t2*P.X - t1*Q.X);
	        tangent.Y = (t2*P.Y - t1*Q.Y);
	        tangent.Z = (t2*P.Z - t1*Q.Z);
	
	        tangent = tmp * tangent;

	        binormal.X = (s1*Q.X - s2*P.X);
	        binormal.Y = (s1*Q.Y - s2*P.Y);
	        binormal.Z = (s1*Q.Z - s2*P.Z);

	        binormal = tmp * binormal;



	        //after these vectors are smoothed together,
	        //they must be again orthogonalized with the final normals
	        // see OrthogonalizeTangentsAndBinormals

        }

        private void ProcessNormals(IList<long> possibleNeighbors,
                                IList<Vertex> theVerts,
                                IList<int> mappingNewToOldVert,
                                Vector3 workingPosition)
        {
            IList<IList<long>> neighborGroups = new List<IList<long>>();//a fresh group for each pass
            //NeighborGroupList neighborGroups;

            int i;
            //reset each triangle to prepare for smoothing group building
            for (i = 0; i < possibleNeighbors.Count; ++i)
            {
                m_Triangles[(int)possibleNeighbors[i]].Reset();
            }

            //now start building groups
            CanSmoothNormalsChecker canSmoothNormalsChecker = new CanSmoothNormalsChecker();
            
            for (i = 0; i < possibleNeighbors.Count; ++i)
            {
                Triangle currTri = (m_Triangles[(int)possibleNeighbors[i]]);
                Debug.Assert(currTri != null);
                if (!currTri.Handled)
                {
                    BuildGroups(ref currTri, ref possibleNeighbors,
                                ref neighborGroups, ref theVerts,
                                canSmoothNormalsChecker, MinNormalsCreaseCosAngle);
                }
            }


            List<Vector3> groupNormalVectors = new List<Vector3>();

            for (i = 0; i < neighborGroups.Count; ++i)
            {
                //for each group, calculate the group normal
                IList<long> curGroup = neighborGroups[i];
                Vector3 gnorm = new Vector3(0.0f, 0.0f, 0.0f);

                Debug.Assert(curGroup.Count != 0, "should not be a zero group here.");
                for (int t = 0; t < curGroup.Count; ++t)//for each triangle in the group, 
                {
                    long tID = curGroup[t];
                    gnorm += m_Triangles[(int)tID].Normal;
                }
                Vector3.Normalize(ref gnorm, out gnorm);
                //Vec3Normalize( &gnorm, &gnorm );
                groupNormalVectors.Add(gnorm);
            }


            //next step, ensure that triangles in different groups are not
            //sharing vertices. and give the shared vertex their new group vector
            List<long> otherGroupsIndices = new List<long>();
            //std::set<size_t> otherGroupsIndices;
            for (i = 0; i < neighborGroups.Count; ++i)
            {
                IList<long> curGroup = neighborGroups[i];
                List<long> thisGroupIndices = new List<long>();

                for (int t = 0; t < curGroup.Count; ++t) //for each tri
                {
                    long tID = curGroup[t];
                    for (int indx = 0; indx < 3; ++indx)//for each vert in that tri
                    {
                        //if it is at the positions in question
                        if (theVerts[(int)m_Triangles[(int)tID].Indices[indx]].Position == workingPosition)
                        {
                            //see if another group is already using this vert
                            //if(otherGroupsIndices.find( m_Triangles[tID].indices[indx] ) != otherGroupsIndices.end() )
                            if (otherGroupsIndices.Contains(m_Triangles[(int)tID].Indices[indx]))
                            {
                                //then we need to make a new vertex
                                Vertex ov = theVerts[(int)m_Triangles[(int)tID].Indices[indx]];
                                ov.Normal = groupNormalVectors[i];
                                long oldIndex = m_Triangles[(int)tID].Indices[indx];
                                long newIndex = theVerts.Count;
                                theVerts.Add(ov);
                                AppendToMapping(oldIndex, m_originalNumVerts, mappingNewToOldVert);
                                UpdateIndices(oldIndex, newIndex, curGroup);
                            }
                            else
                            {
                                //otherwise, just update it with the new vector
                                theVerts[(int)m_Triangles[(int)tID].Indices[indx]].Normal = groupNormalVectors[i];
                            }

                            //store that we have used this index, so other groups can check
                            thisGroupIndices.Add(m_Triangles[(int)tID].Indices[indx]);
                        }
                    }

                }

                foreach (long idx in thisGroupIndices)
                {
                    otherGroupsIndices.Add(idx);
                }
                //for(std::set<size_t>::iterator it = thisGroupIndices.begin(); it!= thisGroupIndices.end() ; ++it)
                //{
                //    otherGroupsIndices.insert(*it);
                //}

            }

        }

        private void UpdateIndices(long oldIndex , long newIndex, IList<long> curGroup)
        {
           //make any triangle that used the oldIndex use the newIndex instead

	        for( int t = 0; t < curGroup.Count; ++t )
	        {
		        long tID = curGroup[ t ];
		        for(int indx = 0 ; indx < 3 ; ++indx)
		        {
			        if(m_Triangles[(int)tID].Indices[indx] == oldIndex)
			        {
                        m_Triangles[(int)tID].Indices[indx] = newIndex;
			        }
		        }
	        }

        }

        private void BuildGroups( ref Triangle tri, //the tri of interest
								ref IList<long> possibleNeighbors, //all tris arround a vertex
								ref IList<IList<long>> neighborGroups, //the neighbor groups to be updated
								ref IList< Vertex > theVerts,
								CanSmoothChecker smoothChecker,
								float minCreaseAngle)
        {
            if ((tri == null) || (tri.Handled))
            {
                return;
            }

            Triangle neighbor1 = null;
	        Triangle neighbor2 = null;

	        FindNeighbors(tri, possibleNeighbors, out neighbor1, out neighbor2, theVerts);
	
	        //see if I can join my first neighbors group
            if (neighbor1 != null && (neighbor1.Group != Triangle.NO_GROUP))
	        {
		        if( smoothChecker.CanSmooth(tri,neighbor1, minCreaseAngle) )
		        {
			        neighborGroups[(int)neighbor1.Group].Add(tri.MyID);
			        tri.Group = neighbor1.Group;
		        }
	        }

	        //see if I can join my second neighbors group
            if (neighbor2 != null && (neighbor2.Group != Triangle.NO_GROUP))
	        {
		        if( smoothChecker.CanSmooth(tri,neighbor2, minCreaseAngle) )
		        {
			        neighborGroups[(int)neighbor2.Group].Add(tri.MyID);
			        tri.Group = neighbor2.Group;
		        }
	        }
	        //I either couldn't join, or they weren't in a group, so I think I'll
	        //just go and start my own group...right here we go.
            if (tri.Group == Triangle.NO_GROUP)
	        {
                tri.Group = neighborGroups.Count;
		        neighborGroups.Add( new List<long> { tri.MyID } );

	        }
            Debug.Assert((tri.Group != Triangle.NO_GROUP), "error!: tri should have a group set");
	        tri.Handled = true;

	        //continue growing our group with each neighbor.
	        BuildGroups(ref neighbor1, ref possibleNeighbors, ref neighborGroups, ref theVerts, smoothChecker, minCreaseAngle);
            BuildGroups(ref neighbor2, ref possibleNeighbors, ref neighborGroups, ref theVerts, smoothChecker, minCreaseAngle);
        }

        private void FindNeighbors(Triangle tri, IList<long> possibleNeighbors, out Triangle neighbor1, out Triangle neighbor2, IList<Vertex> theVerts)
        {
            neighbor1 = null;
            neighbor2 = null;

            List<Triangle> theNeighbors = new List<Triangle>();

            for(int n = 0; n < possibleNeighbors.Count; ++n)
            {
                long tID = possibleNeighbors[n];
                Triangle possible = m_Triangles[(int)tID];
                if(possible != tri ) //check for myself
                {
                    if( SharesEdge(tri, possible, theVerts)  )
                    {
                        theNeighbors.Add(possible);  
                    }
                }
            }

            if (theNeighbors.Count > 0)
            {
                neighbor1 = theNeighbors[0];
            }
            if (theNeighbors.Count > 1)
            {
                neighbor2 = theNeighbors[1];
            }
        }

        private bool TriHasEdge(long p0,
							long p1,
							long triA,
							long triB,
							long triC)
        {
	        if ( ( ( p0 == triB ) && ( p1 == triA ) ) ||
	             ( ( p0 == triA ) && ( p1 == triB ) ) )
	        {
		        return true;
	        }

	        if ( ( ( p0 == triB ) && ( p1 == triC ) ) ||
	             ( ( p0 == triC ) && ( p1 == triB ) ) )
	        {
		        return true;
	        }

	        if ( ( ( p0 == triC ) && ( p1 == triA ) ) ||
	             ( ( p0 == triA ) && ( p1 == triC ) ) )
	        {
		        return true;
	        }
	        return false;
        }

        private bool TriHasEdge(Vector3 p0,
							        Vector3 p1,
							        Vector3 triA,
							        Vector3 triB,
							        Vector3 triC)
        {
	        if ( ( ( p0 == triB ) && ( p1 == triA ) ) ||
	             ( ( p0 == triA ) && ( p1 == triB ) ) )
	        {
		        return true;
	        }

	        if ( ( ( p0 == triB ) && ( p1 == triC ) ) ||
	             ( ( p0 == triC ) && ( p1 == triB ) ) )
	        {
		        return true;
	        }

	        if ( ( ( p0 == triC ) && ( p1 == triA ) ) ||
	             ( ( p0 == triA ) && ( p1 == triC ) ) )
	        {
		        return true;
	        }
	        return false;
        }

        private bool SharesEdgeRespectSplits(	Triangle triA, 
									        Triangle triB,
				        IList< Vertex > theVerts)
        {
	        Debug.Assert(triA != null && triB != null, "invalid data passed to SharesEdgeNoSplit");
	        //here we want to compare based solely on indices.

	        long a1 = triA.Indices[0];
	        long b1 = triA.Indices[1];
	        long c1 = triA.Indices[2];

	        long a2 = triB.Indices[0];
	        long b2 = triB.Indices[1];
	        long c2 = triB.Indices[2];

	        //edge B1->A1
	        if( TriHasEdge(b1,a1,a2,b2,c2)  )
            {
		        return true;
            }

	        //edge A1->C1
	        if( TriHasEdge(a1,c1,a2,b2,c2)  )
            {
		        return true;
            }
	
	        //edge C1->B1
	        if( TriHasEdge(c1,b1,a2,b2,c2)  )
            {
		        return true;
            }

	        return false;
        }

        private bool SharesEdge(Triangle triA,
                                            Triangle triB,
                        IList<Vertex> theVerts)
        {
	         Debug.Assert(triA != null && triB != null, "invalid data passed to SharesEdge");

	        //check based on position not on indices, because there may be splits
	        //we don't care about. unless the user has told us they care about those
	        //splits
	        if(m_RespectExistingSplits)
	        {
		        return SharesEdgeRespectSplits(triA, triB, theVerts);
	        }

            Vector3 a1 = theVerts[(int)triA.Indices[0]].Position;
            Vector3 b1 = theVerts[(int)triA.Indices[1]].Position;
            Vector3 c1 = theVerts[(int)triA.Indices[2]].Position;

            Vector3 a2 = theVerts[(int)triB.Indices[0]].Position;
            Vector3 b2 = theVerts[(int)triB.Indices[1]].Position;
            Vector3 c2 = theVerts[(int)triB.Indices[2]].Position;

	        //edge B1->A1
            if (TriHasEdge(b1, a1, a2, b2, c2))
            {
                return true;
            }

	        //edge A1->C1
            if (TriHasEdge(a1, c1, a2, b2, c2))
            {
                return true;
            }
	
	        //edge C1->B1
            if (TriHasEdge(c1, b1, a2, b2, c2))
            {
                return true;
            }
	
	        return false;
        }

    }
}
