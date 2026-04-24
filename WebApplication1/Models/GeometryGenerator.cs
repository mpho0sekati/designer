using System.Numerics;
using MathNet.Numerics.LinearAlgebra;

namespace WebApplication1.Models
{
    /// <summary>
    /// Generates physical geometries using mathematical functions and parameters
    /// This class represents the "Designer" agent in our system
    /// </summary>
    public class GeometryGenerator
    {
        private Random _random = new Random();

        /// <summary>
        /// Generates a simple lattice structure based on given parameters
        /// </summary>
        /// <param name="dimensions">Size of the lattice in x, y, z dimensions</param>
        /// <param name="cellSize">Size of each lattice cell</param>
        /// <param name="wallThickness">Thickness of the lattice walls</param>
        /// <returns>A PhysicalGeometry representing the generated lattice</returns>
        public PhysicalGeometry GenerateLattice(Vector3 dimensions, float cellSize, float wallThickness)
        {
            var geometry = new PhysicalGeometry();
            
            // Calculate number of cells in each dimension
            int cellsX = (int)(dimensions.X / cellSize);
            int cellsY = (int)(dimensions.Y / cellSize);
            int cellsZ = (int)(dimensions.Z / cellSize);

            // Generate lattice structure
            for (int x = 0; x < cellsX; x++)
            {
                for (int y = 0; y < cellsY; y++)
                {
                    for (int z = 0; z < cellsZ; z++)
                    {
                        // Generate a cube for this lattice cell
                        var cellOrigin = new Vector3(x * cellSize, y * cellSize, z * cellSize);
                        var cube = CreateCube(cellOrigin, new Vector3(cellSize, cellSize, cellSize));
                        
                        // Merge the cube geometry with our lattice
                        MergeGeometries(geometry, cube);
                    }
                }
            }

            return geometry;
        }

        /// <summary>
        /// Generates a cylinder with specified parameters
        /// </summary>
        /// <param name="position">Position of the cylinder center</param>
        /// <param name="radius">Radius of the cylinder</param>
        /// <param name="height">Height of the cylinder</param>
        /// <param name="resolution">Number of segments around the circumference</param>
        /// <returns>A PhysicalGeometry representing the generated cylinder</returns>
        public PhysicalGeometry GenerateCylinder(Vector3 position, float radius, float height, int resolution = 16)
        {
            var geometry = new PhysicalGeometry();
            
            var vertices = new List<Vector3>();
            var triangles = new List<Triangle>();

            // Create vertices around the top and bottom circles
            for (int i = 0; i < resolution; i++)
            {
                float angle = 2.0f * MathF.PI * i / resolution;
                float x = MathF.Cos(angle) * radius;
                float z = MathF.Sin(angle) * radius;

                // Top vertex
                vertices.Add(new Vector3(x, height / 2, z) + position);
                // Bottom vertex
                vertices.Add(new Vector3(x, -height / 2, z) + position);
            }

            // Create side faces
            for (int i = 0; i < resolution; i++)
            {
                int next = (i + 1) % resolution;

                // Side face triangles (two per segment)
                triangles.Add(new Triangle(i * 2, next * 2, i * 2 + 1));
                triangles.Add(new Triangle(i * 2 + 1, next * 2, next * 2 + 1));
            }

            // Create top cap
            int topCenterIndex = vertices.Count;
            vertices.Add(new Vector3(0, height / 2, 0) + position); // Top center

            for (int i = 0; i < resolution; i++)
            {
                int next = (i + 1) % resolution;
                triangles.Add(new Triangle(topCenterIndex, i * 2, next * 2));
            }

            // Create bottom cap
            int bottomCenterIndex = vertices.Count;
            vertices.Add(new Vector3(0, -height / 2, 0) + position); // Bottom center

            for (int i = 0; i < resolution; i++)
            {
                int next = (i + 1) % resolution;
                triangles.Add(new Triangle(bottomCenterIndex, i * 2 + 1, next * 2 + 1));
            }

            geometry.Vertices = vertices;
            geometry.Faces = triangles;
            UpdateBounds(geometry);

            return geometry;
        }

        /// <summary>
        /// Generates a sphere with specified parameters
        /// </summary>
        /// <param name="position">Position of the sphere center</param>
        /// <param name="radius">Radius of the sphere</param>
        /// <param name="subdivisions">Number of subdivisions to approximate the sphere</param>
        /// <returns>A PhysicalGeometry representing the generated sphere</returns>
        public PhysicalGeometry GenerateSphere(Vector3 position, float radius, int subdivisions = 3)
        {
            // Start with an icosahedron and subdivide
            var geometry = CreateIcosahedron(position, radius);

            // Subdivide to get a more spherical shape
            for (int i = 0; i < subdivisions; i++)
            {
                Subdivide(geometry);
            }

            // Normalize vertices to make them lie on the sphere surface
            for (int j = 0; j < geometry.Vertices.Count; j++)
            {
                var direction = Vector3.Normalize(geometry.Vertices[j] - position);
                geometry.Vertices[j] = position + direction * radius;
            }

            UpdateBounds(geometry);
            return geometry;
        }

        private PhysicalGeometry CreateIcosahedron(Vector3 center, float radius)
        {
            const float t = 1.618034f; // Golden ratio
            
            var vertices = new List<Vector3>
            {
                // 12 vertices of an icosahedron
                center + new Vector3(-1, t, 0) * radius,
                center + new Vector3(1, t, 0) * radius,
                center + new Vector3(-1, -t, 0) * radius,
                center + new Vector3(1, -t, 0) * radius,
                
                center + new Vector3(0, -1, t) * radius,
                center + new Vector3(0, 1, t) * radius,
                center + new Vector3(0, -1, -t) * radius,
                center + new Vector3(0, 1, -t) * radius,
                
                center + new Vector3(t, 0, -1) * radius,
                center + new Vector3(t, 0, 1) * radius,
                center + new Vector3(-t, 0, -1) * radius,
                center + new Vector3(-t, 0, 1) * radius
            };

            var faces = new List<Triangle>
            {
                // 20 faces of an icosahedron
                new Triangle(0, 11, 5),
                new Triangle(0, 5, 1),
                new Triangle(0, 1, 7),
                new Triangle(0, 7, 10),
                new Triangle(0, 10, 11),

                new Triangle(1, 5, 9),
                new Triangle(5, 11, 4),
                new Triangle(11, 10, 2),
                new Triangle(10, 7, 6),
                new Triangle(7, 1, 8),

                new Triangle(3, 9, 4),
                new Triangle(3, 4, 2),
                new Triangle(3, 2, 6),
                new Triangle(3, 6, 8),
                new Triangle(3, 8, 9),

                new Triangle(4, 9, 5),
                new Triangle(2, 4, 11),
                new Triangle(6, 2, 10),
                new Triangle(8, 6, 7),
                new Triangle(9, 8, 1)
            };
            
            return new PhysicalGeometry
            {
                Vertices = vertices,
                Faces = faces
            };
        }

        private void Subdivide(PhysicalGeometry geometry)
        {
            var newTriangles = new List<Triangle>();
            var vertexMap = new Dictionary<(int, int), int>();

            foreach (var face in geometry.Faces)
            {
                // Get the three vertices of this face
                var v0 = geometry.Vertices[face.Vertices[0]];
                var v1 = geometry.Vertices[face.Vertices[1]];
                var v2 = geometry.Vertices[face.Vertices[2]];

                // Create midpoints
                var mid01 = (v0 + v1) / 2f;
                var mid12 = (v1 + v2) / 2f;
                var mid20 = (v2 + v0) / 2f;

                // Add new vertices if they don't exist yet
                int idxMid01 = GetOrCreateVertex(geometry, vertexMap, face.Vertices[0], face.Vertices[1], mid01);
                int idxMid12 = GetOrCreateVertex(geometry, vertexMap, face.Vertices[1], face.Vertices[2], mid12);
                int idxMid20 = GetOrCreateVertex(geometry, vertexMap, face.Vertices[2], face.Vertices[0], mid20);

                // Create 4 new triangles from the original one
                newTriangles.Add(new Triangle(face.Vertices[0], idxMid01, idxMid20));
                newTriangles.Add(new Triangle(idxMid01, face.Vertices[1], idxMid12));
                newTriangles.Add(new Triangle(idxMid20, idxMid12, face.Vertices[2]));
                newTriangles.Add(new Triangle(idxMid01, idxMid12, idxMid20));
            }

            geometry.Faces = newTriangles;
        }

        private int GetOrCreateVertex(PhysicalGeometry geometry, Dictionary<(int, int), int> vertexMap, int idx1, int idx2, Vector3 pos)
        {
            // Ensure consistent ordering of indices
            var key = idx1 < idx2 ? (idx1, idx2) : (idx2, idx1);
            
            if (vertexMap.ContainsKey(key))
            {
                return vertexMap[key];
            }

            geometry.Vertices.Add(pos);
            int newIndex = geometry.Vertices.Count - 1;
            vertexMap[key] = newIndex;
            return newIndex;
        }

        private PhysicalGeometry CreateCube(Vector3 position, Vector3 size)
        {
            var geometry = new PhysicalGeometry();
            var halfSize = size / 2f;

            // Define the 8 vertices of a cube
            var vertices = new[]
            {
                position + new Vector3(-halfSize.X, -halfSize.Y, -halfSize.Z), // 0 - back bottom left
                position + new Vector3(halfSize.X, -halfSize.Y, -halfSize.Z),  // 1 - back bottom right
                position + new Vector3(halfSize.X, halfSize.Y, -halfSize.Z),   // 2 - back top right
                position + new Vector3(-halfSize.X, halfSize.Y, -halfSize.Z),  // 3 - back top left
                position + new Vector3(-halfSize.X, -halfSize.Y, halfSize.Z),  // 4 - front bottom left
                position + new Vector3(halfSize.X, -halfSize.Y, halfSize.Z),   // 5 - front bottom right
                position + new Vector3(halfSize.X, halfSize.Y, halfSize.Z),    // 6 - front top right
                position + new Vector3(-halfSize.X, halfSize.Y, halfSize.Z),   // 7 - front top left
            };

            // Add vertices to geometry
            geometry.Vertices.AddRange(vertices);

            // Define the 12 triangles (6 faces) of the cube with correct winding
            geometry.Faces.AddRange(new[]
            {
                // Front face (facing viewer - Z positive)
                new Triangle(4, 5, 6), new Triangle(4, 6, 7),
                // Back face (facing away - Z negative)
                new Triangle(1, 0, 3), new Triangle(1, 3, 2),
                // Top face
                new Triangle(2, 3, 7), new Triangle(2, 7, 6),
                // Bottom face
                new Triangle(5, 4, 0), new Triangle(5, 0, 1),
                // Left face
                new Triangle(4, 7, 3), new Triangle(4, 3, 0),
                // Right face
                new Triangle(1, 2, 6), new Triangle(1, 6, 5)
            });

            UpdateBounds(geometry);
            return geometry;
        }

        private void MergeGeometries(PhysicalGeometry target, PhysicalGeometry source)
        {
            int vertexOffset = target.Vertices.Count;

            // Add all vertices from source to target
            target.Vertices.AddRange(source.Vertices);

            // Add all faces from source to target, adjusting indices
            foreach (var face in source.Faces)
            {
                target.Faces.Add(new Triangle(
                    face.Vertices[0] + vertexOffset,
                    face.Vertices[1] + vertexOffset,
                    face.Vertices[2] + vertexOffset
                ));
            }

            // Update bounds
            UpdateBounds(target);
        }

        private void UpdateBounds(PhysicalGeometry geometry)
        {
            geometry.Bounds.Min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            geometry.Bounds.Max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

            foreach (var vertex in geometry.Vertices)
            {
                geometry.Bounds.Min = Vector3.Min(geometry.Bounds.Min, vertex);
                geometry.Bounds.Max = Vector3.Max(geometry.Bounds.Max, vertex);
            }
        }
    }
}