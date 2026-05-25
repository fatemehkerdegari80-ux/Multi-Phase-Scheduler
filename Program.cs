using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };
        string jsonInput = File.ReadAllText("input.json");
        var inputData = JsonSerializer.Deserialize<FullInputModel>(jsonInput, options);

        if (inputData == null)
        {
            Console.WriteLine("Error: Could not read input data from input.json. The file might be empty or invalid.");
            return;
        }
        
        Console.WriteLine("Input data loaded successfully.");

        var phase1 = new Phase1_Allocator(inputData.Tasks, inputData.Nodes, inputData.ExecCost);
        var phase1Result = phase1.Run();

        if (!phase1Result.Assignments.Any() || phase1Result.TotalCost == -1)
        {
            Console.WriteLine("\nCritical Error in Phase 1: Could not find a feasible allocation. Halting program.");
            
            var errorOutput = new { error = "Allocation Failed", reason = "No feasible assignment found that respects all constraints." };
            File.WriteAllText("output.json", JsonSerializer.Serialize(errorOutput, options));
            
            return; 
        }


        Console.WriteLine("\n## Running Phase 1: Initial Allocation ##");
        Console.WriteLine(JsonSerializer.Serialize(phase1Result, options));

        Console.WriteLine("\n## Running Phase 2: Time-Aware Scheduling ##");
        var phase2 = new Phase2_Scheduler(phase1Result, inputData.Tasks, inputData.Nodes, inputData.Dependencies);
        var phase2Result = phase2.Run();
        Console.WriteLine(JsonSerializer.Serialize(phase2Result, options));
        
        Console.WriteLine("\n## Running Phase 3: Dynamic Reallocation ##");
        var events = new List<RuntimeEvent> { new("node_failure", "N2", 1, null, null) };
        var phase3 = new Phase3_Reallocator(inputData, phase2Result, events);
        var phase3Result = phase3.Run();
        Console.WriteLine(JsonSerializer.Serialize(phase3Result, options));

        Console.WriteLine("\n## Running Phase 4: Local Scheduling ##");
        var phase4Results = new Dictionary<string, Phase4_Output>();
        var nodesInFinalSchedule = phase3Result.UpdatedSchedule.Values.Select(s => s.Node).Distinct();
        foreach (var nodeId in nodesInFinalSchedule)
        {
            var node = inputData.Nodes.First(n => n.Id == nodeId);
            var tasksForNode = phase3Result.UpdatedSchedule
                .Where(kvp => kvp.Value.Node == nodeId)
                .Select(kvp => inputData.Tasks.First(t => t.Id == kvp.Key))
                .ToList();
            
            var localScheduler = new Phase4_LocalScheduler(node, tasksForNode);
            phase4Results[nodeId] = localScheduler.Run();
        }
        Console.WriteLine(JsonSerializer.Serialize(phase4Results, options));

        var finalOutput = new FinalOutput(phase1Result, phase2Result, phase3Result, phase4Results);
        string jsonOutput = JsonSerializer.Serialize(finalOutput, options);
        File.WriteAllText("output.json", jsonOutput);
        
        Console.WriteLine("\nAll phases executed successfully. Final combined results saved to output.json");
    }
}