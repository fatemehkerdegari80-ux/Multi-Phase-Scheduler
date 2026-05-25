using System;
using System.Collections.Generic;
using System.Linq;

public class Phase1_Allocator
{
    private readonly List<TaskInput> _tasks;
    private readonly List<NodeInput> _nodes;
    private readonly Dictionary<string, Dictionary<string, int>> _execCost;

    public Phase1_Allocator(List<TaskInput> tasks, List<NodeInput> nodes, Dictionary<string, Dictionary<string, int>> execCost)
    {
        _tasks = tasks;
        _nodes = nodes;
        _execCost = execCost;
    }

    public Phase1_Output Run()
    {
        if (!_tasks.Any() || !_nodes.Any())
            return new Phase1_Output(new Dictionary<string, string>(), 0);

        var (costOptimalAssignments, initialCost) = GetCostOptimalAssignments();

        var nodeLoads = GetNodeLoads(costOptimalAssignments);
        bool isFeasible = CheckFeasibility(nodeLoads);

        if (isFeasible)
        {
            Console.WriteLine("Optimal allocation is feasible and will be used.");
            return new Phase1_Output(costOptimalAssignments, initialCost);
        }
        else
        {
            Console.WriteLine("Optimal allocation is NOT feasible. Switching to a greedy allocation strategy...");
            return GetFirstFeasibleGreedyAssignment();
        }
    }

    private (Dictionary<string, string> assignments, long totalCost) GetCostOptimalAssignments()
    {
        int numTasks = _tasks.Count;
        int numNodes = _nodes.Count;
        int source = 0, sink = numTasks + numNodes + 1;
        var solver = new MinCostMaxFlowSolver(sink + 1);

        var taskIndexMap = _tasks.Select((task, i) => new { task.Id, Index = i + 1 }).ToDictionary(x => x.Id, x => x.Index);
        var nodeIndexMap = _nodes.Select((node, i) => new { node.Id, Index = i + numTasks + 1 }).ToDictionary(x => x.Id, x => x.Index);
        var indexToNodeId = nodeIndexMap.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);

        foreach (var task in _tasks) solver.AddEdge(source, taskIndexMap[task.Id], 1, 0);
        foreach (var task in _tasks)
            if (_execCost.ContainsKey(task.Id))
                foreach (var costEntry in _execCost[task.Id])
                    if (nodeIndexMap.ContainsKey(costEntry.Key))
                        solver.AddEdge(taskIndexMap[task.Id], nodeIndexMap[costEntry.Key], 1, costEntry.Value);
        foreach (var node in _nodes) solver.AddEdge(nodeIndexMap[node.Id], sink, numTasks, 0);

        var (totalCost, graph) = solver.Solve(source, sink);
        
        var assignments = new Dictionary<string, string>();
        foreach (var task in _tasks)
        {
            var assignedEdge = graph[taskIndexMap[task.Id]].FirstOrDefault(e => e.Flow > 0);
            if (assignedEdge != null) assignments[task.Id] = indexToNodeId[assignedEdge.To];
        }
        return (assignments, totalCost);
    }

    private Dictionary<string, int> GetNodeLoads(Dictionary<string, string> assignments)
    {
        var loads = _nodes.ToDictionary(n => n.Id, n => 0);
        foreach (var assignment in assignments)
        {
            var task = _tasks.First(t => t.Id == assignment.Key);
            if (loads.ContainsKey(assignment.Value))
            {
                loads[assignment.Value] += task.Cpu;
            }
        }
        return loads;
    }

    private bool CheckFeasibility(Dictionary<string, int> nodeLoads)
    {
        foreach (var node in _nodes)
        {
            if (nodeLoads.ContainsKey(node.Id) && nodeLoads[node.Id] > node.CpuCapacity)
            {
                Console.WriteLine($"-> Feasibility Check FAILED: Node {node.Id} would require CPU {nodeLoads[node.Id]}, but only has {node.CpuCapacity}.");
                return false;
            }
        }
        return true;
    }

    private Phase1_Output GetFirstFeasibleGreedyAssignment()
    {
        var assignments = new Dictionary<string, string>();
        var nodeLoads = _nodes.ToDictionary(n => n.Id, n => 0);
        long totalCost = 0;

        var sortedTasks = _tasks.OrderByDescending(t => t.Cpu);

        foreach (var task in sortedTasks)
        {
            bool assigned = false;
            var bestNode = _nodes
                .Where(n => nodeLoads[n.Id] + task.Cpu <= n.CpuCapacity) 
                .OrderBy(n => _execCost.ContainsKey(task.Id) && _execCost[task.Id].ContainsKey(n.Id) ? _execCost[task.Id][n.Id] : int.MaxValue) // بر اساس هزینه مرتب کن
                .FirstOrDefault();

            if (bestNode != null)
            {
                assignments[task.Id] = bestNode.Id;
                nodeLoads[bestNode.Id] += task.Cpu;
                totalCost += _execCost[task.Id][bestNode.Id];
                assigned = true;
            }

            if (!assigned)
            {
                Console.WriteLine($"GREEDY ALLOCATION FAILED: Could not find a node with enough capacity for task {task.Id}.");
                return new Phase1_Output(new Dictionary<string, string>(), -1); 
            }
        }
        
        Console.WriteLine("Greedy allocation found a feasible, but not necessarily optimal, solution.");
        return new Phase1_Output(assignments, totalCost);
    }

    private class MinCostMaxFlowSolver
    {
        public class Edge { public int To, Capacity, Flow, Cost, ReverseEdgeIndex; }
        private readonly List<List<Edge>> _graph;
        private readonly int _nodeCount;
        public MinCostMaxFlowSolver(int n) { _nodeCount = n; _graph = Enumerable.Range(0, n).Select(i => new List<Edge>()).ToList(); }
        public void AddEdge(int u, int v, int cap, int cost)
        {
            _graph[u].Add(new Edge { To = v, Capacity = cap, Cost = cost, ReverseEdgeIndex = _graph[v].Count });
            _graph[v].Add(new Edge { To = u, Capacity = 0, Cost = -cost, ReverseEdgeIndex = _graph[u].Count - 1 });
        }
        public (long totalCost, List<List<Edge>> finalGraph) Solve(int source, int sink)
        {
            long totalCost = 0;
            while (true)
            {
                var distance = Enumerable.Repeat(long.MaxValue, _nodeCount).ToArray();
                var parentNode = new int[_nodeCount];
                var parentEdge = new Edge[_nodeCount];
                distance[source] = 0;
                var inQueue = new bool[_nodeCount];
                var queue = new Queue<int>();
                queue.Enqueue(source);
                inQueue[source] = true;
                while (queue.Count > 0)
                {
                    int u = queue.Dequeue();
                    inQueue[u] = false;
                    foreach (var edge in _graph[u])
                        if (edge.Capacity - edge.Flow > 0 && distance[edge.To] > distance[u] + edge.Cost)
                        {
                            distance[edge.To] = distance[u] + edge.Cost;
                            parentNode[edge.To] = u;
                            parentEdge[edge.To] = edge;
                            if (!inQueue[edge.To]) { queue.Enqueue(edge.To); inQueue[edge.To] = true; }
                        }
                }
                if (distance[sink] == long.MaxValue) break;
                int pushAmount = int.MaxValue;
                for (int cur = sink; cur != source; cur = parentNode[cur])
                    pushAmount = Math.Min(pushAmount, parentEdge[cur].Capacity - parentEdge[cur].Flow);
                for (int cur = sink; cur != source; cur = parentNode[cur])
                {
                    var edge = parentEdge[cur];
                    edge.Flow += pushAmount;
                    _graph[edge.To][edge.ReverseEdgeIndex].Flow -= pushAmount;
                }
                totalCost += (long)pushAmount * distance[sink];
            }
            return (totalCost, _graph);
        }
    }
}