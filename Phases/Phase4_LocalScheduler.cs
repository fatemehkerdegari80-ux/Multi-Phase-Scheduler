using System;
using System.Collections.Generic;
using System.Linq;

public class Phase4_LocalScheduler
{
    private readonly NodeInput _node;
    private readonly List<TaskInput> _assignedTasks;

    public Phase4_LocalScheduler(NodeInput node, List<TaskInput> assignedTasks)
    {
        _node = node;
        _assignedTasks = assignedTasks;
    }

    public Phase4_Output Run()
    {
        
        var sortedTasks = _assignedTasks.OrderBy(t => t.Deadline).ToList();
        var localSchedule = new Dictionary<string, ExecutionInfo>();
        int currentTime = 0;
        int totalIdleTime = 0;
        
        foreach (var task in sortedTasks)
        {
            int startTime = currentTime;
            int finishTime = startTime + task.Duration;
            bool meetsDeadline = finishTime <= task.Deadline;

            localSchedule[task.Id] = new ExecutionInfo(startTime, meetsDeadline);
            currentTime = finishTime;
        }

        foreach (var task in _assignedTasks)
            if(!localSchedule.ContainsKey(task.Id))
                localSchedule[task.Id] = new ExecutionInfo(null, false);


        return new Phase4_Output(localSchedule, totalIdleTime, 0);
    }
}