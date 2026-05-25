# ⚙️ Multi-Phase Scheduler

A comprehensive implementation of **task allocation and scheduling in distributed systems** using:

- Minimum Cost Maximum Flow (MCMF)
- Dynamic Programming (DP)
- Graph-based modeling

This project provides a multi-phase framework that optimizes task execution across distributed nodes while considering cost, time, dependencies, and dynamic system changes.

---

## 🚀 Overview

Modern distributed systems require efficient task scheduling under multiple constraints such as:

- Resource limitations (CPU, RAM)
- Execution cost
- Task dependencies
- Deadlines and timing
- Dynamic runtime changes

This project addresses these challenges through a multi-phase architecture that combines global optimization (MCMF) with local optimization (DP).

---

## 🧠 Key Features

- Multi-Phase Architecture
- Graph-Based Task Allocation using MCMF
- Time-Aware Scheduling
- Support for Task Dependencies
- Dynamic Reconfiguration
- Local Scheduling via Dynamic Programming
- Modular and Extensible Design
- Performance-Oriented Implementation

---

## 🏗️ System Architecture

The system is divided into four phases:

---

### 🔹 Phase 1: Task Allocation (MCMF)

- Models the system as a flow network
- Assigns tasks to nodes while minimizing execution cost
- Enforces:
  - Resource constraints
  - One-task-per-node assignment
  - Node capacity limits

Uses Minimum Cost Maximum Flow to ensure optimal allocation.

---

### 🔹 Phase 2: Time-Aware Scheduling

- Introduces:
  - Task deadlines
  - Execution durations
  - Task dependencies (DAG)

Approaches:
- Time-expanded flow graph
- Post-processing scheduling (DP / greedy)

Ensures real-world feasibility of execution.

---

### 🔹 Phase 3: Dynamic Reallocation

Handles runtime events such as:

- Node failures
- New task arrivals
- Resource changes

Strategies include:
- Incremental flow updates
- Partial rescheduling
- Cost-aware reassignment

Enables real-time adaptability.

---

### 🔹 Phase 4: Local Scheduling (DP)

- Optimizes execution within each node
- Uses Dynamic Programming to:
  - Order tasks
  - Respect deadlines
  - Maximize resource utilization

Provides fine-grained optimization.

---

## ⚙️ Algorithms Used

### Minimum Cost Maximum Flow (MCMF)

- Successive Shortest Path
- Cost minimization under constraints

### Dynamic Programming (DP)

- Local scheduling optimization
- Resource-constrained task ordering

---

## 📥 Input Model

- Tasks: CPU, RAM, deadline, duration
- Nodes: resource capacities
- Execution cost matrix
- Time slots
- Task dependencies
- Dynamic events (optional)

---

## 📤 Output

- Task-to-node assignments
- Execution schedule (start times)
- Schedule validity
- Total cost
- Reallocation details (if applicable)

---

## 🛠️ How to Run

### Compile

```bash
g++ -std=c++11 main.cpp -o scheduler
```

### Run

```bash
./scheduler
```

Provide input via stdin or input file.

---

## 💡 Applications

- Distributed cloud systems
- Cluster scheduling
- Data center resource allocation
- Workflow optimization

---

## 📈 Advantages

- Scalable and efficient
- Handles both static and dynamic environments
- Combines global and local optimization
- Modular design

---

## 🔮 Future Improvements

- Integration with real schedulers (e.g., Kubernetes)
- Machine learning-based optimization
- Visualization tools
- Parallelized MCMF

