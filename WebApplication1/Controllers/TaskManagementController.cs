using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskManagementController : ControllerBase
    {
        private readonly BackgroundCodeImprovementService _backgroundService;
        private readonly ILogger<TaskManagementController> _logger;

        public TaskManagementController(
            BackgroundCodeImprovementService backgroundService,
            ILogger<TaskManagementController> logger)
        {
            _backgroundService = backgroundService;
            _logger = logger;
        }

        /// <summary>
        /// Starts a long-running code improvement task
        /// </summary>
        [HttpPost("start-task")]
        public async Task<IActionResult> StartTask([FromBody] StartTaskRequest request)
        {
            try
            {
                var taskId = Guid.NewGuid().ToString();
                
                // Start the improvement task in the background
                _ = Task.Run(async () =>
                {
                    await _backgroundService.StartImprovementTaskAsync(
                        taskId, 
                        request.Code, 
                        request.ImprovementType, 
                        request.MaxIterations);
                });

                var response = new StartTaskResponse
                {
                    TaskId = taskId,
                    Success = true,
                    Message = $"Started improvement task with ID: {taskId}"
                };

                _logger.LogInformation(response.Message);
                
                return Accepted(response); // 202 Accepted for background tasks
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting improvement task");
                
                var response = new BaseTaskResponse
                {
                    Success = false,
                    Message = $"Error starting improvement task: {ex.Message}"
                };
                
                return StatusCode(500, response);
            }
        }

        /// <summary>
        /// Gets the status of a specific improvement task
        /// </summary>
        [HttpGet("task-status/{taskId}")]
        public IActionResult GetTaskStatus(string taskId)
        {
            try
            {
                var task = _backgroundService.GetTaskStatus(taskId);
                
                if (task == null)
                {
                    return NotFound(new BaseTaskResponse
                    {
                        Success = false,
                        Message = $"Task with ID {taskId} not found"
                    });
                }

                var response = new TaskStatusResponse
                {
                    TaskId = task.Id,
                    Status = task.Status,
                    Progress = task.Progress,
                    CompletedIterations = task.CompletedIterations,
                    TotalIterations = task.TotalIterations,
                    StartTime = task.StartTime,
                    FinishTime = task.FinishTime,
                    CurrentCode = task.CurrentCode,
                    ImprovementHistory = task.ImprovementHistory,
                    Success = true,
                    Message = $"Task status retrieved for ID: {taskId}"
                };

                _logger.LogInformation(response.Message);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting task status for ID: {TaskId}", taskId);
                
                var response = new BaseTaskResponse
                {
                    Success = false,
                    Message = $"Error getting task status: {ex.Message}"
                };
                
                return StatusCode(500, response);
            }
        }

        /// <summary>
        /// Gets all active improvement tasks
        /// </summary>
        [HttpGet("all-tasks")]
        public IActionResult GetAllTasks()
        {
            try
            {
                var tasks = _backgroundService.GetAllTasks();
                
                var response = new AllTasksResponse
                {
                    Tasks = tasks.Select(t => new TaskSummary
                    {
                        TaskId = t.Id,
                        Status = t.Status,
                        Progress = t.Progress,
                        CompletedIterations = t.CompletedIterations,
                        TotalIterations = t.TotalIterations,
                        StartTime = t.StartTime,
                        FinishTime = t.FinishTime
                    }).ToList(),
                    Success = true,
                    Message = $"Retrieved {tasks.Count()} tasks"
                };

                _logger.LogInformation(response.Message);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all tasks");
                
                var response = new BaseTaskResponse
                {
                    Success = false,
                    Message = $"Error getting all tasks: {ex.Message}"
                };
                
                return StatusCode(500, response);
            }
        }

        /// <summary>
        /// Cancels a running task
        /// </summary>
        [HttpPost("cancel-task/{taskId}")]
        public IActionResult CancelTask(string taskId)
        {
            try
            {
                var cancelled = _backgroundService.CancelTask(taskId);
                
                if (!cancelled)
                {
                    return NotFound(new BaseTaskResponse
                    {
                        Success = false,
                        Message = $"Task with ID {taskId} not found or already completed"
                    });
                }

                var response = new BaseTaskResponse
                {
                    Success = true,
                    Message = $"Task with ID {taskId} has been cancelled"
                };

                _logger.LogInformation(response.Message);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling task with ID: {TaskId}", taskId);
                
                var response = new BaseTaskResponse
                {
                    Success = false,
                    Message = $"Error cancelling task: {ex.Message}"
                };
                
                return StatusCode(500, response);
            }
        }
    }

    public class StartTaskRequest
    {
        public string Code { get; set; } = string.Empty;
        public ImprovementType ImprovementType { get; set; } = ImprovementType.All;
        public int MaxIterations { get; set; } = 10;
    }

    public class StartTaskResponse : BaseTaskResponse
    {
        public string TaskId { get; set; } = string.Empty;
    }

    public class BaseTaskResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class TaskStatusResponse : BaseTaskResponse
    {
        public string TaskId { get; set; } = string.Empty;
        public ImprovementTaskStatus Status { get; set; }
        public int Progress { get; set; }
        public int CompletedIterations { get; set; }
        public int TotalIterations { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? FinishTime { get; set; }
        public string CurrentCode { get; set; } = string.Empty;
        public List<ImprovementRecord> ImprovementHistory { get; set; } = new List<ImprovementRecord>();
    }

    public class AllTasksResponse : BaseTaskResponse
    {
        public List<TaskSummary> Tasks { get; set; } = new List<TaskSummary>();
    }

    public class TaskSummary
    {
        public string TaskId { get; set; } = string.Empty;
        public ImprovementTaskStatus Status { get; set; }
        public int Progress { get; set; }
        public int CompletedIterations { get; set; }
        public int TotalIterations { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? FinishTime { get; set; }
    }
}