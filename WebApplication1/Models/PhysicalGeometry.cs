using System.Numerics;

namespace WebApplication1.Models
{
    /// <summary>
    /// Represents a physical 3D geometry in the computational engineering system
    /// </summary>
    public class PhysicalGeometry
    {
        public List<Triangle> Faces { get; set; } = new();
        public List<Vector3> Vertices { get; set; } = new();
        public List<int> Indices { get; set; } = new();

        public BoundingBox Bounds { get; set; } = new();
        
        /// <summary>
        /// Validates that the geometry is physically valid
        /// </summary>
        /// <returns>True if the geometry is valid, otherwise false</returns>
        public bool IsValid()
        {
            // A valid geometry must have vertices and faces
            if (!Vertices.Any() || !Faces.Any())
                return false;

            // Check for minimum vertex count
            if (Vertices.Count < 3)
                return false;

            // Check that all faces reference valid vertices
            foreach (var face in Faces)
            {
                if (face.Vertices.Any(vIdx => vIdx >= Vertices.Count || vIdx < 0))
                    return false;
                
                // Validate triangle inequality for each face
                var v0 = Vertices[face.Vertices[0]];
                var v1 = Vertices[face.Vertices[1]];
                var v2 = Vertices[face.Vertices[2]];
                
                // Calculate edge lengths to ensure they form a valid triangle
                var edge1 = Vector3.Distance(v0, v1);
                var edge2 = Vector3.Distance(v1, v2);
                var edge3 = Vector3.Distance(v2, v0);
                
                // Triangle inequality: sum of any two sides must be greater than the third
                if (edge1 + edge2 <= edge3 || edge1 + edge3 <= edge2 || edge2 + edge3 <= edge1)
                    return false;
            }

            return true;
        }
    }

    public class Triangle
    {
        /// <summary>
        /// Indices of vertices in the parent geometry's vertex array
        /// </summary>
        public int[] Vertices { get; set; } = new int[3];
        
        public Triangle(int v0, int v1, int v2)
        {
            Vertices[0] = v0;
            Vertices[1] = v1;
            Vertices[2] = v2;
        }
    }

    public class BoundingBox
    {
        public Vector3 Min { get; set; }
        public Vector3 Max { get; set; }

        public BoundingBox()
        {
            Min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        }

        public Vector3 Size => Max - Min;
        public Vector3 Center => (Min + Max) / 2f;
    }
}