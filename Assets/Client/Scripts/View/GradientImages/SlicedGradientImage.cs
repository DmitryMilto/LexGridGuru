using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Client.View.GradientImages
{
    public class SlicedGradientImage : Image
    {
        static readonly List<Vector3Int> triangles = new();
        static readonly List<UIVertex> vertices = new();
        
        [SerializeField]
        protected Slice[] _slices;
        public Slice[] Slices => _slices;
        
        
        public void RebuildMesh()
        {
            SetVerticesDirty();
            // Rebuild(CanvasUpdate.PreRender);
        }

        
        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            base.OnPopulateMesh(toFill);
            
            if(_slices.Length < 1) return;

            triangles.Clear();
            vertices.Clear();
            
            switch (type)
            {
                case Type.Simple:
                    if (!useSpriteMesh)
                        triangles.AddRange(new[]{new Vector3Int(0, 1, 2), new Vector3Int(2, 3, 0)});
                    else
                    {
                        UInt16[] spriteTriangles = sprite.triangles;
                        for (int i = 0; i < spriteTriangles.Length; i += 3)
                        {
                            triangles.Add(new Vector3Int(spriteTriangles[i + 0], spriteTriangles[i + 1], spriteTriangles[i + 2]));
                        }
                    }

                    break;
                case Type.Sliced: //these 3 use AddQuad to fill in the mesh
                case Type.Tiled:
                case Type.Filled:
                    for (int i = 0; i < toFill.currentVertCount; i += 4)
                    {
                        triangles.Add(new Vector3Int(i, i + 1, i + 2));
                        triangles.Add(new Vector3Int(i + 2, i + 3, i));
                    }
                    break;
            }
            for (int i = 0; i < toFill.currentVertCount; i++)
            {
                UIVertex vert = new UIVertex();
                toFill.PopulateUIVertex(ref vert, i);
                vertices.Add(vert);
            }

            foreach (var slice in _slices)
            {
                AddSlice(slice);
            }

            if (vertices.Count > toFill.currentVertCount)
            {
                toFill.Clear();
                foreach (var vert in vertices)
                {
                    toFill.AddVert(vert);
                }
                foreach (var tri in triangles)
                {
                    toFill.AddTriangle(tri.x, tri.y, tri.z);
                }
            }
            triangles.Clear();
            vertices.Clear();
        }

        private void AddSlice(Slice slice)
        {
            //  sorted list of lines that were already checked for intersection;
            //  int LINE = (min(vertex1, vertex2) << 4) | max(vertex1, vertex2) 
            List<int> ignoreLines = new(); 


            for (int curTriangleInd = 0; curTriangleInd < triangles.Count; curTriangleInd++)
            {
                var tri = triangles[curTriangleInd];
                for (int lineInd = 0; lineInd < 3; lineInd++)
                {
                    int index1 = tri[lineInd];
                    int index2 = tri[(lineInd + 1) % 3];
                    if(IsLineToBeIgnored(index1, index2)) continue;
                    var intersection = GetLineIntersection(index1, index2, slice);
                    if (intersection == null)
                    {
                        AddIgnoreLine(index1, index2);
                        continue;
                    }
                    

                    int index3 = tri[(lineInd + 2) % 3];
                    var newVertexInd = vertices.Count;
                    bool createNewVertex = true;
                    // for (int vertInd = 0; vertInd < vertices.Count; vertInd++)
                    // {
                    //     if(vertInd == index1 || vertInd == index2 || vertInd == index3) continue;
                    //     if ((vertices[vertInd].position - intersection.Value).sqrMagnitude < 2f)
                    //     {
                    //         createNewVertex = false;
                    //         newVertexInd = vertInd;
                    //         break;
                    //     }
                    // }

                    if (createNewVertex)
                    {
                        Vector2 newVertUvCoords = Vector2.Lerp(vertices[index1].uv0, vertices[index2].uv0, intersection.Value.z);
                        vertices.Add(new UIVertex()
                        {
                            color = slice.LineColor,
                            position = intersection.Value,
                            uv0 = newVertUvCoords,
                            // tangent = vertices[0].tangent,
                            // normal = vertices[0].normal,
                        });
                    }

                    triangles[curTriangleInd] = new Vector3Int(index3, index1, newVertexInd); //sliced triangle is overriden
                    triangles.Add(new Vector3Int(newVertexInd, index2, index3));
                    curTriangleInd --; //check the new triangles too
                    
                    AddIgnoreLine(index1, newVertexInd);
                    AddIgnoreLine(index2, newVertexInd);
                    
                    break;
                }
            }

            ColorVertices();

            return;
            void ColorVertices()
            {
                float inverseSpillDistance = 1f/ slice.ColorSpillSize;
                for (int i = 0; i < vertices.Count; i++)
                {
                    var vertex = vertices[i];
                    var vertexProjectOnLineY = slice.Angle * vertex.position.x + slice.Position;
                    if (Mathf.Abs(vertexProjectOnLineY - vertex.position.y) < 0.1)
                    {
                        vertex.color = slice.LineColor;
                        continue;
                    }
                
                    float distance = (vertexProjectOnLineY - vertex.position.y) * InvSqrt(slice.Angle * slice.Angle + 1);
                    if (distance > 0 == slice.SeparatedAreaDirection)
                    {
                        if(Mathf.Abs(distance) < slice.ColorSpillSize)
                            vertex.color = Color.Lerp(slice.LineColor, vertex.color, Mathf.Abs(distance) * inverseSpillDistance);
                    }
                    else
                    {
                        vertex.color = Color.Lerp(slice.LineColor, slice.SeparatedAreaColor, Mathf.Abs(distance) * inverseSpillDistance);
                    }
                    vertices[i] = vertex;
                }
            }
            
            bool IsLineToBeIgnored(int vertex1, int vertex2)
            {
                vertex1 = GetLineHash(vertex1, vertex2);
                return ignoreLines.BinarySearch(vertex1) >= 0;
            }

            void AddIgnoreLine(int vertex1, int vertex2)
            {
                vertex1 = GetLineHash(vertex1, vertex2);
                for (int i = 0; i < ignoreLines.Count; i++) //TODO: binary search
                {
                    if (ignoreLines[i] <= vertex1) continue;
                    ignoreLines.Insert(i, vertex1);
                    return;
                }
                ignoreLines.Add(vertex1);
            }
        }

        #region Math
        private static int GetLineHash(int a, int b) => ((a < b ? a : b) << 16) |
                                                          (a < b ? b : a);
        
        private static Vector3? GetLineIntersection(int vertex1, int vertex2, Slice slice)
            {
                var start = vertices[vertex1].position;
                var end = vertices[vertex2].position;

                var dX = (end.x - start.x);
                float k = (Mathf.Abs(dX) < 0.0001f) ? 99999999 : ((end.y - start.y) / dX);
                float b = start.y - k * start.x;

                if (Math.Abs(slice.Angle - k) < 0.01f)
                {
                    return null; //almost parallel lines dont intersect
                }
                
                Vector3 intersection = Vector3.zero;
                intersection.x = (b - slice.Position) / (slice.Angle - k);
                var b1 = intersection.x - Mathf.Min(start.x, end.x);
                var b2 = intersection.x - Mathf.Max(start.x, end.x);
                if (b1 < -0.1f || b2 > 0.1f) return null;
                intersection.y = slice.Angle * intersection.x + slice.Position;
                b1 = intersection.y - Mathf.Min(start.y, end.y);
                b2 = intersection.y - Mathf.Max(start.y, end.y);
                if (b1 < -0.1f || b2 > 0.1f) return null;

                //store normalized distance between the ends of the sliced line;
                intersection.z = Mathf.Sqrt(Mathf.InverseLerp(0, (start - end).sqrMagnitude, (new Vector2(intersection.x - end.x, intersection.y - end.y)).sqrMagnitude));
                intersection.z = Vector2InverseLerp(start, end, intersection);
                if(intersection.z > 0.99f || intersection.z < 0.01f) return null;
                // intersection.z = 0;
                
                return intersection;
            }
        
        private static float Vector2InverseLerp(Vector2 A, Vector2 B, Vector2 N) //TODO: write a better method, this only works for horizontal or vertical, i think
        {
            float t;
            if (Mathf.Abs(A.x - B.x) > Mathf.Abs(A.y - B.y))
                t = Mathf.InverseLerp(A.x, B.x, N.x);
            else
                t = Mathf.InverseLerp(A.y, B.y, N.y);
            
            return t;
        }
            
        private static float InvSqrt(float x) //https://stackoverflow.com/questions/268853/is-it-possible-to-write-quakes-fast-invsqrt-function-in-c
            {
                float xhalf = 0.5f * x;
                int i = BitConverter.SingleToInt32Bits(x);
                i = 0x5f3759df - (i >> 1);
                x = BitConverter.Int32BitsToSingle(i);
                x = x * (1.5f - xhalf * x * x);
                return x;
            }
        #endregion

        
/// <summary>
/// defines a line such as Y = kX + b
/// with
/// k = Angle
/// b = Position
/// </summary>
        [System.Serializable]
        public struct Slice
        {
            public float Angle;
            public float Position;
            public bool SeparatedAreaDirection;
            public Color LineColor;
            public Color SeparatedAreaColor;
            [Range(0, 2000)]
            public float ColorSpillSize;
        }
    }
}
