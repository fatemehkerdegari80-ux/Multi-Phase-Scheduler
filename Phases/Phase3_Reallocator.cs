using System.Collections.Generic;
using System.Linq;

public class Phase3_Reallocator
{
    private readonly FullInputModel _initialInput;
    private readonly Phase2_Output _initialSchedule;
    private readonly List<RuntimeEvent> _events;

    public Phase3_Reallocator(FullInputModel initialInput, Phase2_Output initialSchedule, List<RuntimeEvent> events)
    {
        _initialInput = initialInput;
        _initialSchedule = initialSchedule;
        _events = events;
    }

    public Phase3_Output Run()
    {
        var currentAssignments = _initialSchedule.Schedule.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Node);
        var failedTasks = new List<string>();
        var reassignedTasks = new List<string>();

        foreach (var ev in _events.Where(e => e.Type == "node_failure"))
        {
            var tasksOnFailedNode = currentAssignments.Where(kvp => kvp.Value == ev.Node).Select(kvp => kvp.Key).ToList();
            if(!tasksOnFailedNode.Any()) continue;
            
            var tasksToReallocate = _initialInput.Tasks.Where(t => tasksOnFailedNode.Contains(t.Id)).ToList();
            var availableNodes = _initialInput.Nodes.Where(n => n.Id != ev.Node).ToList();

            var allocator = new Phase1_Allocator(tasksToReallocate, availableNodes, _initialInput.ExecCost);
            var reallocResult = allocator.Run();
            
            reassignedTasks.AddRange(tasksOnFailedNode);
            foreach(var newAssignment in reallocResult.Assignments) currentAssignments[newAssignment.Key] = newAssignment.Value;
            failedTasks.AddRange(tasksOnFailedNode.Where(t => !reallocResult.Assignments.ContainsKey(t)));
        }

        var newPhase1Result = new Phase1_Output(currentAssignments, 0); 
        var scheduler = new Phase2_Scheduler(newPhase1Result, _initialInput.Tasks, _initialInput.Nodes, _initialInput.Dependencies);
        var finalSchedule = scheduler.Run();

        long finalCost = 0;
        foreach (var scheduledTask in finalSchedule.Schedule)
        {
            finalCost += _initialInput.ExecCost[scheduledTask.Key][scheduledTask.Value.Node];
        }

        return new Phase3_Output(finalSchedule.Schedule, reassignedTasks, failedTasks, finalCost);
    }
}
