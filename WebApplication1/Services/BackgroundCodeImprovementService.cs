using System.Collections.Concurrent;

namespace WebApplication1.Services
{
    /// <summary>
    /// Background service to handle long-running code improvement tasks
    /// </summary>
    public class BackgroundCodeImprovementService
    {
        private readonly CodeImprovementService _codeImprovementService;
        private readonly ConcurrentDictionary<string, ImprovementTask> _activeTasks;
        
        public BackgroundCodeImprovementService(CodeImprovementService codeImprovementService)
        {
            _codeImprovementService = codeImprovementService;
            _activeTasks = new ConcurrentDictionary<string, ImprovementTask>();
        }
        
        /// <summary>
        /// Starts a long-running code improvement task
        /// </summary>
        /// <param name="taskId">Unique identifier for the task</param>
        /// <param name="code">Code to improve</param>
        /// <param name="improvementType">Type of improvements to apply</param>
        /// <param name="maxIterations">Maximum iterations to run</param>
        public async Task StartImprovementTaskAsync(string taskId, string code, ImprovementType improvementType, int maxIterations)
        {
            var task = new ImprovementTask
            {
                Id = taskId,
                Status = ImprovementTaskStatus.Running,
                Progress = 0,
                TotalIterations = maxIterations,
                CompletedIterations = 0,
                StartTime = DateTime.UtcNow,
                OriginalCode = code,
                CurrentCode = code
            };
            
            _activeTasks[taskId] = task;
            
            try
            {
                string currentCode = code;
                
                for (int i = 0; i < maxIterations; i++)
                {
                    // Update progress
                    task.Progress = (i * 100) / maxIterations;
                    task.CompletedIterations = i;
                    
                    var result = _codeImprovementService.ImproveCode(currentCode, improvementType);
                    
                    if (!result.IsSuccess)
                    {
                        task.Status = ImprovementTaskStatus.Error;
                        task.ErrorMessage = result.ErrorMessage;
                        return;
                    }
                    
                    // Check if improvements were made, if not, we might be at a local optimum
                    if (result.OriginalCode == result.ImprovedCode)
                    {
                        task.Status = ImprovementTaskStatus.Completed;
                        task.CurrentCode = result.ImprovedCode;
                        task.FinishTime = DateTime.UtcNow;
                        return;
                    }
                    
                    currentCode = result.ImprovedCode;
                    task.CurrentCode = currentCode;
                    
                    // Record improvements for tracking
                    task.ImprovementHistory.Add(new ImprovementRecord
                    {
                        Iteration = i + 1,
                        TimeStamp = DateTime.UtcNow,
                        BugsFound = result.PotentialBugs,
                        Suggestions = result.Suggestions
                    });
                    
                    // Small delay to allow other tasks to run and to simulate processing time
                    await Task.Delay(1000); // Wait 1 second between iterations
                }
                
                // Task completed normally
                task.Status = ImprovementTaskStatus.Completed;
                task.CurrentCode = currentCode;
                task.FinishTime = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                task.Status = ImprovementTaskStatus.Error;
                task.ErrorMessage = ex.Message;
            }
        }
        
        /// <summary>
        /// Gets the status of a specific improvement task
        /// </summary>
        public ImprovementTask? GetTaskStatus(string taskId)
        {
            return _activeTasks.TryGetValue(taskId, out var task) ? task : null;
        }
        
        /// <summary>
        /// Gets all active tasks
        /// </summary>
        public IEnumerable<ImprovementTask> GetAllTasks()
        {
            return _activeTasks.Values;
        }
        
        /// <summary>
        /// Cancels a running task
        /// </summary>
        public bool CancelTask(string taskId)
        {
            if (_activeTasks.TryGetValue(taskId, out var task))
            {
                task.Status = ImprovementTaskStatus.Cancelled;
                task.FinishTime = DateTime.UtcNow;
                return true;
            }
            return false;
        }
    }
    
    /// <summary>
    /// Represents a long-running code improvement task
    /// </summary>
    public class ImprovementTask
    {
        public string Id { get; set; } = string.Empty;
        public ImprovementTaskStatus Status { get; set; }
        public int Progress { get; set; } // Percentage complete
        public int TotalIterations { get; set; }
        public int CompletedIterations { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? FinishTime { get; set; }
        public string OriginalCode { get; set; } = string.Empty;
        public string CurrentCode { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public List<ImprovementRecord> ImprovementHistory { get; set; } = new List<ImprovementRecord>();
    }
    
    /// <summary>
    /// Status of an improvement task
    /// </summary>
    public enum ImprovementTaskStatus
    {
        Queued,
        Running,
        Completed,
        Error,
        Cancelled
    }
    
    /// <summary>
    /// Records improvements made in a single iteration
    /// </summary>
    public class ImprovementRecord
    {
        public int Iteration { get; set; }
        public DateTime TimeStamp { get; set; }
        public List<string> BugsFound { get; set; } = new List<string>();
        public List<string> Suggestions { get; set; } = new List<string>();
    }
}