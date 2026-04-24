using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using System.Text.Json;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DesignController : ControllerBase
    {
        private readonly GeometryGenerator _generator;
        private readonly GeometryValidator _validator;
        private readonly GeometryRefiner _refiner;
        private readonly ILogger<DesignController> _logger;

        public DesignController(ILogger<DesignController> logger)
        {
            _logger = logger;
            _generator = new GeometryGenerator();
            _validator = new GeometryValidator();
            _refiner = new GeometryRefiner(_validator);
        }

        /// <summary>
        /// Generates a new geometry based on specified parameters
        /// This endpoint simulates the "Designer" agent in our system
        /// </summary>
        [HttpPost("generate")]
        public IActionResult GenerateGeometry([FromBody] GeometryRequest request)
        {
            try
            {
                PhysicalGeometry geometry;

                switch (request.Type.ToLower())
                {
                    case "lattice":
                        geometry = _generator.GenerateLattice(
                            request.Dimensions ?? new System.Numerics.Vector3(10, 10, 10),
                            request.CellSize ?? 2.0f,
                            request.WallThickness ?? 0.5f);
                        break;
                    case "sphere":
                        geometry = _generator.GenerateSphere(
                            request.Position ?? System.Numerics.Vector3.Zero,
                            request.Radius ?? 5.0f,
                            request.Subdivisions ?? 3);
                        break;
                    case "cylinder":
                        geometry = _generator.GenerateCylinder(
                            request.Position ?? System.Numerics.Vector3.Zero,
                            request.Radius ?? 3.0f,
                            request.Height ?? 8.0f,
                            request.Resolution ?? 16);
                        break;
                    default:
                        return BadRequest($"Unknown geometry type: {request.Type}");
                }

                // Validate the generated geometry
                var validationResult = _validator.Validate(geometry);
                
                // If validation fails, attempt to refine the geometry
                if (!validationResult.IsValid)
                {
                    geometry = _refiner.Refine(geometry, validationResult);
                    
                    // Re-validate the refined geometry
                    validationResult = _validator.Validate(geometry);
                }

                var response = new GeometryResponse
                {
                    Success = validationResult.IsValid,
                    Geometry = geometry,
                    ValidationResult = validationResult,
                    Message = validationResult.IsValid ? 
                        $"Successfully generated {request.Type} geometry with {geometry.Vertices.Count} vertices and {geometry.Faces.Count} faces" :
                        $"Generated {request.Type} geometry but validation failed with {validationResult.Errors.Count} errors"
                };

                _logger.LogInformation(response.Message);
                
                // Return 201 if successful, 200 if refinement was needed
                var statusCode = validationResult.IsValid ? 201 : 200;
                return StatusCode(statusCode, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating geometry");
                return StatusCode(500, new GeometryResponse 
                { 
                    Success = false, 
                    Message = $"Error generating geometry: {ex.Message}" 
                });
            }
        }

        /// <summary>
        /// Validates an existing geometry
        /// This endpoint simulates the "Engineer" agent in our system
        /// </summary>
        [HttpPost("validate")]
        public IActionResult ValidateGeometry([FromBody] PhysicalGeometry geometry)
        {
            try
            {
                var validationResult = _validator.Validate(geometry);
                
                var response = new GeometryResponse
                {
                    Success = validationResult.IsValid,
                    Geometry = geometry,
                    ValidationResult = validationResult,
                    Message = validationResult.IsValid ? 
                        "Geometry is valid" : 
                        $"Geometry validation failed with {validationResult.Errors.Count} errors"
                };

                _logger.LogInformation(response.Message);
                
                var statusCode = validationResult.IsValid ? 200 : 422; // 422 = Unprocessable Entity
                return StatusCode(statusCode, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating geometry");
                return StatusCode(500, new GeometryResponse 
                { 
                    Success = false, 
                    Message = $"Error validating geometry: {ex.Message}" 
                });
            }
        }

        /// <summary>
        /// Refines an existing geometry based on validation results
        /// This endpoint completes the closed-loop system
        /// </summary>
        [HttpPost("refine")]
        public IActionResult RefineGeometry([FromBody] RefinementRequest request)
        {
            try
            {
                var validationResult = _validator.Validate(request.Geometry);
                
                // If geometry is already valid, return as-is
                if (validationResult.IsValid && !request.ForceRefinement)
                {
                    return Ok(new GeometryResponse
                    {
                        Success = true,
                        Geometry = request.Geometry,
                        ValidationResult = validationResult,
                        Message = "Geometry is already valid, no refinement needed"
                    });
                }

                // Apply constraints if provided
                var refinedGeometry = request.EngineeringConstraints != null ?
                    _refiner.ApplyConstraints(request.Geometry, request.EngineeringConstraints) :
                    _refiner.Refine(request.Geometry, validationResult);

                // Validate the refined geometry
                var finalValidation = _validator.Validate(refinedGeometry);
                
                var response = new GeometryResponse
                {
                    Success = finalValidation.IsValid,
                    Geometry = refinedGeometry,
                    ValidationResult = finalValidation,
                    Message = finalValidation.IsValid ?
                        "Geometry successfully refined and validated" :
                        "Geometry refined but still has validation issues"
                };

                _logger.LogInformation(response.Message);
                
                var statusCode = finalValidation.IsValid ? 200 : 206; // 206 = Partial Content
                return StatusCode(statusCode, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refining geometry");
                return StatusCode(500, new GeometryResponse 
                { 
                    Success = false, 
                    Message = $"Error refining geometry: {ex.Message}" 
                });
            }
        }
    }

    public class GeometryRequest
    {
        public string Type { get; set; } = "lattice"; // "lattice", "sphere", "cylinder"
        public System.Numerics.Vector3? Dimensions { get; set; }
        public System.Numerics.Vector3? Position { get; set; }
        public float? Radius { get; set; }
        public float? Height { get; set; }
        public float? CellSize { get; set; }
        public float? WallThickness { get; set; }
        public int? Resolution { get; set; }
        public int? Subdivisions { get; set; }
    }

    public class RefinementRequest
    {
        public required PhysicalGeometry Geometry { get; set; }
        public EngineeringConstraints? EngineeringConstraints { get; set; }
        public bool ForceRefinement { get; set; } = false;
    }

    public class GeometryResponse
    {
        public bool Success { get; set; }
        public PhysicalGeometry? Geometry { get; set; }
        public ValidationResult? ValidationResult { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}