using System;
using System.Collections.Generic;
using System.Linq;

public class Phase2_Scheduler
{
    private readonly Phase1_Output _phase1Result;
    private readonly List<TaskInput> _tasks;
    private readonly List<NodeInput> _nodes;
    private readonly List<DependencyInput> _dependencies;

    public Phase2_Scheduler(Phase1_Output phase1Result, List<TaskInput> tasks, List<NodeInput> nodes, List<DependencyInput> dependencies)
    {
        _phase1Result = phase1Result;
        _tasks = tasks;
        _nodes = nodes;
        _dependencies = dependencies;
    }

    public Phase2_Output Run()
    {
        var adj = new Dictionary<string, List<string>>();
        var inDegree = _tasks.ToDictionary(t => t.Id, t => 0);

        foreach (var task in _tasks)
        {
            adj[task.Id] = new List<string>();
        }

        foreach (var dep in _dependencies)
        {
            if (adj.ContainsKey(dep.Before) && inDegree.ContainsKey(dep.After))
            {
                adj[dep.Before].Add(dep.After);
                inDegree[dep.After]++;
            }
        }

        var queue = new Queue<string>(_tasks.Where(t => inDegree[t.Id] == 0).Select(t => t.Id));
        var topoOrder = new List<string>();
        while(queue.Count > 0)
        {
            string u = queue.Dequeue();
            topoOrder.Add(u);
            
            foreach (string v in adj[u])
            {
                if (inDegree.ContainsKey(v) && --inDegree[v] == 0)
                {
                    queue.Enqueue(v);
                }
            }
        }
        
        if (topoOrder.Count != _tasks.Count)
        {
            Console.WriteLine("Error: A cycle was detected in task dependencies. Cannot create a valid schedule.");
            return new Phase2_Output(new Dictionary<string, ScheduledTask>(), false, -1);
        }

        var schedule = new Dictionary<string, ScheduledTask>();
        var taskFinishTimes = new Dictionary<string, int>();
        var nodeResourceUsage = _nodes.ToDictionary(n => n.Id, n => new Dictionary<int, int>());

        foreach(string taskId in topoOrder)
        {
            if(!_phase1Result.Assignments.ContainsKey(taskId)) continue;

            var task = _tasks.First(t => t.Id == taskId);
            string assignedNodeId = _phase1Result.Assignments[taskId];
            var node = _nodes.First(n => n.Id == assignedNodeId);
            int earliestStartTime = _dependencies.Where(d => d.After == taskId && taskFinishTimes.ContainsKey(d.Before)).Select(d => taskFinishTimes[d.Before]).DefaultIfEmpty(0).Max();
            
            int scheduledTime = earliestStartTime;
            while(true)
            {
                bool canSchedule = Enumerable.Range(scheduledTime, task.Duration).All(t => 
                    (nodeResourceUsage.ContainsKey(assignedNodeId) ? nodeResourceUsage[assignedNodeId].GetValueOrDefault(t, 0) : 0) + task.Cpu <= node.CpuCapacity);
                
                if (canSchedule) break;
                scheduledTime++;
            }

            for (int t = scheduledTime; t < scheduledTime + task.Duration; t++)
            {
                if (!nodeResourceUsage.ContainsKey(assignedNodeId)) nodeResourceUsage[assignedNodeId] = new Dictionary<int, int>();
                nodeResourceUsage[assignedNodeId][t] = nodeResourceUsage[assignedNodeId].GetValueOrDefault(t, 0) + task.Cpu;
            }
            taskFinishTimes[taskId] = scheduledTime + task.Duration;

            if(taskFinishTimes[taskId] > task.Deadline) 
                return new Phase2_Output(schedule, false, _phase1Result.TotalCost);
            
            schedule[taskId] = new ScheduledTask(assignedNodeId, scheduledTime);
        }
        
        return new Phase2_Output(schedule, true, _phase1Result.TotalCost);
    }
}