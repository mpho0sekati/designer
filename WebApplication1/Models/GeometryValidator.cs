using System.Numerics;
using System.Text;

namespace WebApplication1.Models
{
    /// <summary>
    /// Validates physical geometries to ensure they meet computational engineering requirements
    /// This class represents the "Engineer" agent in our system
    /// </summary>
    public class GeometryValidator
    {
        /// <summary>
        /// Validates a physical geometry against a set of criteria
        /// </summary>
        /// <param name="geometry">The geometry to validate</param>
        /// <returns>ValidationResult containing validity status and any errors</returns>
        public ValidationResult Validate(PhysicalGeometry geometry)
        {
            var result = new ValidationResult();
            
            // Check if geometry is null
            if (geometry == null)
            {
                result.IsValid = false;
                result.Errors.Add("Geometry cannot be null");
                return result;
            }
            
            // Check if the geometry is structurally valid
            if (!geometry.IsValid())
            {
                result.IsValid = false;
                result.Errors.Add("Geometry is not structurally valid");
            }
            
            // Check for self-intersections
            if (HasSelfIntersections(geometry))
            {
                result.IsValid = false;
                result.Errors.Add("Geometry contains self-intersecting faces");
            }
            
            // Check volume is positive
            if (CalculateVolume(geometry) <= 0)
            {
                result.IsValid = false;
                result.Errors.Add($"Geometry has non-positive volume: {CalculateVolume(geometry)}");
            }
            
            // Check face normals consistency
            if (!HasConsistentNormals(geometry))
            {
                result.IsValid = false;
                result.Warnings.Add("Geometry has inconsistent face normals");
            }
            
            // Check for degenerate faces
            var degenerateFaces = FindDegenerateFaces(geometry);
            if (degenerateFaces.Any())
            {
                result.Warnings.Add($"Found {degenerateFaces.Count} degenerate faces");
            }
            
            // If no errors occurred, the geometry is valid
            if (!result.Errors.Any())
            {
                result.IsValid = true;
            }
            
            return result;
        }
        
        /// <summary>
        /// Checks if the geometry has self-intersecting faces
        /// </summary>
        /// <param name="geometry">The geometry to check</param>
        /// <returns>True if self-intersections are detected, false otherwise</returns>
        private bool HasSelfIntersections(PhysicalGeometry geometry)
        {
            // For a complete implementation, we would need to check each face against every other face
            // This is a simplified version that just checks for degenerate cases
            for (int i = 0; i < geometry.Faces.Count; i++)
            {
                for (int j = i + 1; j < geometry.Faces.Count; j++)
                {
                    // In a full implementation, we would check if faces i and j intersect
                    // For now, we'll just return false to indicate no self-intersection detected
                }
            }
            
            // Return false as a placeholder - a full implementation would be more complex
            return false;
        }
        
        /// <summary>
        /// Calculates the volume of the geometry using the signed volume of tetrahedrons
        /// </summary>
        /// <param name="geometry">The geometry to calculate volume for</param>
        /// <returns>The calculated volume</returns>
        public float CalculateVolume(PhysicalGeometry geometry)
        {
            if (geometry.Faces == null || geometry.Vertices == null)
                return 0.0f;
                
            float totalVolume = 0.0f;
            
            foreach (var face in geometry.Faces)
            {
                if (face.Vertices.Length != 3) continue; // Only process triangular faces
                
                var v0 = geometry.Vertices[face.Vertices[0]];
                var v1 = geometry.Vertices[face.Vertices[1]];
                var v2 = geometry.Vertices[face.Vertices[2]];
                
                // Calculate the signed volume of the tetrahedron formed by the face and origin
                // Volume = (1/6) * |det([v0, v1, v2])| where vectors are from origin
                // Or equivalently: Volume = (1/6) * |v0 · (v1 × v2)|
                var cross = Vector3.Cross(v1, v2);
                var dot = Vector3.Dot(v0, cross);
                totalVolume += dot;
            }
            
            // Divide by 6 to get the final volume
            return Math.Abs(totalVolume) / 6.0f;
        }
        
        /// <summary>
        /// Checks if the geometry has consistent face normals (all pointing outward)
        /// </summary>
        /// <param name="geometry">The geometry to check</param>
        /// <returns>True if normals are consistent, false otherwise</returns>
        private bool HasConsistentNormals(PhysicalGeometry geometry)
        {
            // A simple heuristic: check if adjacent faces have similar normal directions
            // For a watertight mesh, normals of adjacent faces should point in roughly the same hemisphere
            
            // For each edge, find the two faces that share it
            var edgeToFaceMap = new Dictionary<string, List<int>>();
            
            for (int i = 0; i < geometry.Faces.Count; i++)
            {
                var face = geometry.Faces[i];
                
                // Create edge keys (sorted to match both directions)
                var edges = new[]
                {
                    SortEdge(face.Vertices[0], face.Vertices[1]),
                    SortEdge(face.Vertices[1], face.Vertices[2]),
                    SortEdge(face.Vertices[2], face.Vertices[0])
                };
                
                foreach (var edge in edges)
                {
                    if (!edgeToFaceMap.ContainsKey(edge))
                        edgeToFaceMap[edge] = new List<int>();
                    
                    edgeToFaceMap[edge].Add(i);
                }
            }
            
            // Check each edge shared by exactly two faces
            foreach (var kvp in edgeToFaceMap)
            {
                if (kvp.Value.Count == 2)
                {
                    var face1 = geometry.Faces[kvp.Value[0]];
                    var face2 = geometry.Faces[kvp.Value[1]];
                    
                    // Calculate normals of the two faces
                    var n1 = CalculateNormal(geometry, face1);
                    var n2 = CalculateNormal(geometry, face2);
                    
                    // Normals of adjacent faces should point in similar directions if consistently oriented
                    if (Vector3.Dot(n1, n2) < 0)
                    {
                        return false; // Inconsistent orientation detected
                    }
                }
            }
            
            return true;
        }
        
        /// <summary>
        /// Calculates the normal of a triangular face
        /// </summary>
        /// <param name="geometry">The geometry containing the face</param>
        /// <param name="face">The face to calculate normal for</param>
        /// <returns>The normalized normal vector</returns>
        private Vector3 CalculateNormal(PhysicalGeometry geometry, Triangle face)
        {
            var v0 = geometry.Vertices[face.Vertices[0]];
            var v1 = geometry.Vertices[face.Vertices[1]];
            var v2 = geometry.Vertices[face.Vertices[2]];
            
            var edge1 = v1 - v0;
            var edge2 = v2 - v0;
            
            var normal = Vector3.Cross(edge1, edge2);
            return Vector3.Normalize(normal);
        }
        
        /// <summary>
        /// Creates a sorted edge key to identify the same edge regardless of vertex order
        /// </summary>
        /// <param name="v1">First vertex index</param>
        /// <param name="v2">Second vertex index</param>
        /// <returns>Sorted edge key as a string</returns>
        private string SortEdge(int v1, int v2)
        {
            return v1 < v2 ? $"{v1}-{v2}" : $"{v2}-{v1}";
        }
        
        /// <summary>
        /// Finds faces that are degenerate (have zero area or near-zero area)
        /// </summary>
        /// <param name="geometry">The geometry to check</param>
        /// <returns>List of indices of degenerate faces</returns>
        public List<int> FindDegenerateFaces(PhysicalGeometry geometry)
        {
            var degenerateFaces = new List<int>();
            
            for (int i = 0; i < geometry.Faces.Count; i++)
            {
                var face = geometry.Faces[i];
                
                if (face.Vertices.Length != 3) continue; // Only process triangular faces
                
                var v0 = geometry.Vertices[face.Vertices[0]];
                var v1 = geometry.Vertices[face.Vertices[1]];
                var v2 = geometry.Vertices[face.Vertices[2]];
                
                // Calculate area of triangle using cross product
                var edge1 = v1 - v0;
                var edge2 = v2 - v0;
                var cross = Vector3.Cross(edge1, edge2);
                var area = cross.Length() / 2.0f;
                
                // If area is very small, consider it degenerate
                if (area < 1e-6f)
                {
                    degenerateFaces.Add(i);
                }
            }
            
            return degenerateFaces;
        }
    }
    
    /// <summary>
    /// Result of geometry validation
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; } = false;
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();
        
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Valid: {IsValid}");
            
            if (Errors.Any())
            {
                sb.AppendLine("Errors:");
                foreach (var error in Errors)
                {
                    sb.AppendLine($"  - {error}");
                }
            }
            
            if (Warnings.Any())
            {
                sb.AppendLine("Warnings:");
                foreach (var warning in Warnings)
                {
                    sb.AppendLine($"  - {warning}");
                }
            }
            
            return sb.ToString();
        }
    }
}