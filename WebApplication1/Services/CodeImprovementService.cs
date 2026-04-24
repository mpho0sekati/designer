using System.Text;
using System.Text.RegularExpressions;

namespace WebApplication1.Services
{
    /// <summary>
    /// Service to improve C# code quality, performance, and maintainability
    /// This service represents an extension of our autonomous computational system to handle general code improvement
    /// </summary>
    public class CodeImprovementService
    {
        /// <summary>
        /// Improves the provided C# code based on best practices
        /// </summary>
        /// <param name="code">The C# code to improve</param>
        /// <param name="improvementType">Type of improvements to apply</param>
        /// <returns>Improved code with suggestions</returns>
        public CodeImprovementResult ImproveCode(string code, ImprovementType improvementType = ImprovementType.All)
        {
            var result = new CodeImprovementResult { OriginalCode = code };
            
            try
            {
                string improvedCode = code;
                
                // Apply improvements based on type
                if (improvementType == ImprovementType.All || improvementType == ImprovementType.Performance)
                {
                    improvedCode = ApplyPerformanceImprovements(improvedCode);
                }
                
                if (improvementType == ImprovementType.All || improvementType == ImprovementType.Readability)
                {
                    improvedCode = ApplyReadabilityImprovements(improvedCode);
                }
                
                if (improvementType == ImprovementType.All || improvementType == ImprovementType.BugDetection)
                {
                    var bugs = DetectPotentialBugs(improvedCode);
                    result.PotentialBugs = bugs;
                }
                
                if (improvementType == ImprovementType.All || improvementType == ImprovementType.Optimization)
                {
                    improvedCode = ApplyOptimizations(improvedCode);
                }
                
                result.ImprovedCode = improvedCode;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }
            
            return result;
        }
        
        /// <summary>
        /// Applies performance improvements to the code
        /// </summary>
        private string ApplyPerformanceImprovements(string code)
        {
            // Example: Replace string concatenation in loops with StringBuilder
            var stringConcatPattern = new Regex(@"for\s*\(.*\)\s*\{\s*(?:[^{}]|\{(?:[^{}]|\{[^{}]*\})*\})*string\s+(\w+)\s*=.*\+\s*""\s*\+\s*(?:[^{}]|\{(?:[^{}]|\{[^{}]*\})*\})*\}", RegexOptions.Multiline);
            
            // More performance improvements could be added here
            return code; // Placeholder - implement actual improvements
        }
        
        /// <summary>
        /// Improves code readability
        /// </summary>
        private string ApplyReadabilityImprovements(string code)
        {
            // Standardize indentation
            var indentedCode = StandardizeIndentation(code);
            
            // Improve spacing around operators
            var spacedCode = ImproveSpacing(indentedCode);
            
            // Apply other readability enhancements
            return spacedCode;
        }
        
        /// <summary>
        /// Standardizes code indentation
        /// </summary>
        private string StandardizeIndentation(string code)
        {
            var lines = code.Split('\n');
            var result = new StringBuilder();
            int indentLevel = 0;
            
            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                
                // Reduce indent level if line starts with closing brace
                if (trimmedLine.StartsWith("}") || trimmedLine.StartsWith("};"))
                {
                    indentLevel = Math.Max(0, indentLevel - 1);
                }
                
                // Add the indented line
                result.AppendLine($"{new string(' ', indentLevel * 4)}{trimmedLine}");
                
                // Increase indent level if line ends with opening brace
                if (trimmedLine.EndsWith("{") || trimmedLine.Contains("if ") && trimmedLine.EndsWith(")"))
                {
                    indentLevel++;
                }
            }
            
            return result.ToString();
        }
        
        /// <summary>
        /// Improves spacing around operators and keywords
        /// </summary>
        private string ImproveSpacing(string code)
        {
            // Add space after commas
            code = Regex.Replace(code, @",(?!\s)", ", ");
            
            // Add space around assignment operators
            code = Regex.Replace(code, @"\s*(=|==|!=|<=|>=|<|>)\s*", m => $" {m.Groups[1].Value} ");
            
            // Fix multiple spaces around operators
            code = Regex.Replace(code, @"\s*([+\-*/%&|^!=<>])\s*", m => $" {m.Groups[1].Value} ");
            
            return code;
        }
        
        /// <summary>
        /// Detects potential bugs in the code
        /// </summary>
        private List<string> DetectPotentialBugs(string code)
        {
            var bugs = new List<string>();
            
            // Check for potential null reference exceptions
            var nullCheckPattern = new Regex(@"(\w+)\.\w+\s*;");
            var matches = nullCheckPattern.Matches(code);
            foreach (Match match in matches)
            {
                // This is a simplified check - in reality, we'd need more sophisticated analysis
            }
            
            // Check for unused variables (simplified)
            var variableDeclarationPattern = new Regex(@"var\s+(\w+)\s*=");
            var variableMatches = variableDeclarationPattern.Matches(code);
            
            // Check for possible multiple disposables not in using statements
            var disposablePattern = new Regex(@"new\s+(\w+)(Stream|Reader|Writer|Connection|SqlCommand|DbConnection)");
            var disposableMatches = disposablePattern.Matches(code);
            if (disposableMatches.Count > 0)
            {
                bugs.Add($"Potential IDisposable objects found that may not be properly disposed: {string.Join(", ", disposableMatches.Cast<Match>().Select(m => m.Groups[1].Value + m.Groups[2].Value))}");
            }
            
            return bugs;
        }
        
        /// <summary>
        /// Applies various optimizations to the code
        /// </summary>
        private string ApplyOptimizations(string code)
        {
            // Add TODO comments for potential LINQ optimizations
            code = Regex.Replace(code, @"\.Count\(\)\s*> 0", m => 
            {
                return "// TODO: Consider using .Any() instead of .Count() > 0 for performance\n        .Any()";
            }, RegexOptions.Multiline);
            
            // Other optimizations could be added here
            return code;
        }
    }
    
    /// <summary>
    /// Result of code improvement operation
    /// </summary>
    public class CodeImprovementResult
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public string OriginalCode { get; set; } = string.Empty;
        public string ImprovedCode { get; set; } = string.Empty;
        public List<string> PotentialBugs { get; set; } = new List<string>();
        public List<string> Suggestions { get; set; } = new List<string>();
    }
    
    /// <summary>
    /// Types of improvements that can be applied
    /// </summary>
    public enum ImprovementType
    {
        All,
        Performance,
        Readability,
        BugDetection,
        Optimization
    }
}