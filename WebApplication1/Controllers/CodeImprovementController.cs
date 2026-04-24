using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CodeImprovementController : ControllerBase
    {
        private readonly CodeImprovementService _codeImprovementService;
        private readonly ILogger<CodeImprovementController> _logger;

        public CodeImprovementController(ILogger<CodeImprovementController> logger)
        {
            _logger = logger;
            _codeImprovementService = new CodeImprovementService();
        }

        /// <summary>
        /// Improves the provided C# code based on best practices
        /// </summary>
        [HttpPost("improve")]
        public IActionResult ImproveCode([FromBody] CodeImprovementRequest request)
        {
            try
            {
                var result = _codeImprovementService.ImproveCode(request.Code, request.ImprovementType);
                
                var response = new CodeImprovementResponse
                {
                    Success = result.IsSuccess,
                    OriginalCode = result.OriginalCode,
                    ImprovedCode = result.ImprovedCode,
                    PotentialBugs = result.PotentialBugs,
                    Suggestions = result.Suggestions,
                    Message = result.IsSuccess ? 
                        $"Code improvement completed. Found {result.PotentialBugs.Count} potential issues." :
                        $"Code improvement failed: {result.ErrorMessage}"
                };

                _logger.LogInformation(response.Message);
                
                return result.IsSuccess ? Ok(response) : StatusCode(500, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error improving code");
                
                var response = new CodeImprovementResponse
                {
                    Success = false,
                    Message = $"Error improving code: {ex.Message}",
                    PotentialBugs = new List<string>(),
                    Suggestions = new List<string>()
                };
                
                return StatusCode(500, response);
            }
        }

        /// <summary>
        /// Performs iterative improvement of code over multiple cycles
        /// Simulates the autonomous improvement process
        /// </summary>
        [HttpPost("iterative-improve")]
        public async Task<IActionResult> IterativeImprove([FromBody] IterativeImprovementRequest request)
        {
            try
            {
                string currentCode = request.Code;
                var history = new List<ImprovementCycle>();
                
                for (int cycle = 0; cycle < request.MaxIterations; cycle++)
                {
                    var result = _codeImprovementService.ImproveCode(currentCode, request.ImprovementType);
                    
                    if (!result.IsSuccess)
                    {
                        return StatusCode(500, new CodeImprovementResponse
                        {
                            Success = false,
                            Message = $"Error during improvement cycle {cycle}: {result.ErrorMessage}"
                        });
                    }
                    
                    // Check if improvements were made, if not, we might be at a local optimum
                    if (result.OriginalCode == result.ImprovedCode)
                    {
                        _logger.LogInformation($"No more improvements found after {cycle + 1} cycles");
                        break;
                    }
                    
                    currentCode = result.ImprovedCode;
                    
                    history.Add(new ImprovementCycle
                    {
                        Cycle = cycle + 1,
                        Code = currentCode,
                        BugsFound = result.PotentialBugs,
                        Suggestions = result.Suggestions
                    });
                    
                    // Small delay to simulate processing time in a real-world scenario
                    await Task.Delay(100);
                }
                
                var response = new IterativeImprovementResponse
                {
                    Success = true,
                    FinalCode = currentCode,
                    ImprovementHistory = history,
                    Message = $"Iterative improvement completed after {history.Count} cycles"
                };

                _logger.LogInformation(response.Message);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during iterative code improvement");
                
                var response = new IterativeImprovementResponse
                {
                    Success = false,
                    Message = $"Error during iterative improvement: {ex.Message}",
                    ImprovementHistory = new List<ImprovementCycle>()
                };
                
                return StatusCode(500, response);
            }
        }
    }

    public class CodeImprovementRequest
    {
        public string Code { get; set; } = string.Empty;
        public ImprovementType ImprovementType { get; set; } = ImprovementType.All;
    }

    public class CodeImprovementResponse
    {
        public bool Success { get; set; }
        public string OriginalCode { get; set; } = string.Empty;
        public string ImprovedCode { get; set; } = string.Empty;
        public List<string> PotentialBugs { get; set; } = new List<string>();
        public List<string> Suggestions { get; set; } = new List<string>();
        public string Message { get; set; } = string.Empty;
    }

    public class IterativeImprovementRequest
    {
        public string Code { get; set; } = string.Empty;
        public ImprovementType ImprovementType { get; set; } = ImprovementType.All;
        public int MaxIterations { get; set; } = 5;
    }

    public class IterativeImprovementResponse
    {
        public bool Success { get; set; }
        public string FinalCode { get; set; } = string.Empty;
        public List<ImprovementCycle> ImprovementHistory { get; set; } = new List<ImprovementCycle>();
        public string Message { get; set; } = string.Empty;
    }

    public class ImprovementCycle
    {
        public int Cycle { get; set; }
        public string Code { get; set; } = string.Empty;
        public List<string> BugsFound { get; set; } = new List<string>();
        public List<string> Suggestions { get; set; } = new List<string>();
    }
}