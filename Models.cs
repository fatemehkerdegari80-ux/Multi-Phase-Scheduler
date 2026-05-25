using System.Collections.Generic;
using System.Text.Json.Serialization;

public record FullInputModel(
    [property: JsonPropertyName("tasks")] List<TaskInput> Tasks,
    [property: JsonPropertyName("nodes")] List<NodeInput> Nodes,
    [property: JsonPropertyName("exec_cost")] Dictionary<string, Dictionary<string, int>> ExecCost,
    [property: JsonPropertyName("dependencies")] List<DependencyInput> Dependencies
);

public record TaskInput(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("cpu")] int Cpu,
    [property: JsonPropertyName("ram")] int Ram,
    [property: JsonPropertyName("deadline")] int Deadline,
    [property: JsonPropertyName("duration")] int Duration
);
public record NodeInput(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("cpu_capacity")] int CpuCapacity,
    [property: JsonPropertyName("ram_capacity")] int RamCapacity,
    [property: JsonPropertyName("capacity_per_time")] Dictionary<string, Dictionary<string, int>>? CapacityPerTime = null
);
public record DependencyInput(
    [property: JsonPropertyName("before")] string Before,
    [property: JsonPropertyName("after")] string After
);
public record RuntimeEvent(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("node")] string? Node,
    [property: JsonPropertyName("time")] int Time,
    [property: JsonPropertyName("task")] TaskInput? Task,
    [property: JsonPropertyName("exec_cost")] Dictionary<string, int>? ExecCost
);

public record Phase1_Output(
    [property: JsonPropertyName("assignments")] Dictionary<string, string> Assignments,
    [property: JsonPropertyName("total_cost")] long TotalCost
);
public record ScheduledTask(
    [property: JsonPropertyName("node")] string Node,
    [property: JsonPropertyName("start_time")] int StartTime
);
public record Phase2_Output(
    [property: JsonPropertyName("schedule")] Dictionary<string, ScheduledTask> Schedule,
    [property: JsonPropertyName("valid")] bool Valid,
    [property: JsonPropertyName("total_cost")] long TotalCost
);
public record Phase3_Output(
    [property: JsonPropertyName("updated_schedule")] Dictionary<string, ScheduledTask> UpdatedSchedule,
    [property: JsonPropertyName("reassigned_tasks")] List<string> ReassignedTasks,
    [property: JsonPropertyName("failed_tasks")] List<string> FailedTasks,
    [property: JsonPropertyName("total_cost")] long TotalCost
);
public record ExecutionInfo(
    [property: JsonPropertyName("start_time")] int? StartTime,
    [property: JsonPropertyName("meets_deadline")] bool MeetsDeadline
);
public record Phase4_Output(
    [property: JsonPropertyName("execution_schedule")] Dictionary<string, ExecutionInfo> ExecutionSchedule,
    [property: JsonPropertyName("total_idle_time")] int TotalIdleTime,
    [property: JsonPropertyName("penalty_cost")] int PenaltyCost
);

public record FinalOutput(
    [property: JsonPropertyName("phase_1_allocation")] Phase1_Output Phase1Result,
    [property: JsonPropertyName("phase_2_initial_schedule")] Phase2_Output Phase2Result,
    [property: JsonPropertyName("phase_3_reallocation")] Phase3_Output Phase3Result,
    [property: JsonPropertyName("phase_4_local_schedules")] Dictionary<string, Phase4_Output> Phase4Results
);