# .NET Fundamentals

## 1. .NET Framework vs .NET Core

**.NET Framework** is Microsoft's original development platform, mainly used for building Windows applications. It supports technologies such as Windows Forms, WPF, and ASP.NET.

**.NET Core** is a modern, open-source, cross-platform framework used to build web, desktop, cloud, and console applications.

.NET Core was later renamed to **.NET** starting with .NET 5.

| .NET Framework | .NET Core / Modern .NET |
|---|---|
| Windows-only | Cross-platform |
| Mostly legacy applications | Modern application development |
| Closed-source originally | Open-source |
| Limited performance improvements | Better performance and scalability |
| Supports older technologies | Supports modern development technologies |

## 2. Common Language Runtime (CLR), Managed Code and Garbage Collection

### What is CLR?

CLR (Common Language Runtime) is the execution engine of .NET. It manages the execution of programs and provides services such as memory management, exception handling, security, and garbage collection.

### What is Managed Code?

Managed code is code that runs under the control of the .NET Runtime (CLR).

The runtime manages memory allocation, garbage collection, and exception handling.

### What is Garbage Collection?

Garbage Collection (GC) is an automatic memory management process in .NET.

It identifies objects that are no longer being used and automatically releases their allocated memory.

**Working of Garbage Collection:**
1. Objects are created and stored in managed memory (heap).
2. The Garbage Collector identifies objects that are still reachable.
3. Unreachable objects are considered eligible for collection.
4. Memory occupied by those objects is reclaimed.

### CLR Architecture

```mermaid
flowchart TD
    A[C# Code] --> B[Compiler]
    B --> C[IL / MSIL Code]
    C --> D[CLR / .NET Runtime]
    D --> E[JIT Compiler]
    E --> F[Native Machine Code]
    D --> G[Garbage Collection]
    D --> H[Exception Handling]
    D --> I[Memory Management]
```

## 3. .NET SDK, Runtime and C# Compilation Process

### What is .NET SDK?

The .NET SDK (Software Development Kit) provides the tools required to develop, build, and publish .NET applications.

It includes:
- .NET CLI commands.
- C# compiler.
- Project templates.
- Build and publishing tools.
- .NET Runtime.

### What is .NET Runtime?

The .NET Runtime provides the environment required to execute .NET applications.

It manages application execution, memory, garbage collection, and other runtime services.

### Difference Between SDK and Runtime

| .NET SDK | .NET Runtime |
|---|---|
| Used to develop applications | Used to run applications |
| Includes compiler and development tools | Includes execution components |
| Used for building and publishing | Used for executing |
| Includes the runtime | Does not include the SDK |

### C# Compilation Process

When a C# program is compiled, the following steps occur:

1. **Source Code:** Developer writes code in a `.cs` file.
2. **Compilation:** C# compiler (Roslyn) converts source code into Intermediate Language (IL).
3. **Assembly:** IL and metadata are packaged into an assembly (`.dll` or `.exe`).
4. **Execution:** .NET Runtime loads the assembly.
5. **JIT Compilation:** JIT compiler converts IL into native machine code.
6. **Execution:** The processor executes the native machine code.

### C# Compilation Flow

```mermaid
flowchart TD
    A[C# Source Code .cs] --> B[C# Compiler - Roslyn]
    B --> C[Intermediate Language - IL]
    C --> D[Assembly - DLL / EXE]
    D --> E[.NET Runtime]
    E --> F[JIT Compiler]
    F --> G[Native Machine Code]
    G --> H[Program Execution]
```

**Note:** Modern .NET also supports Ahead-of-Time (AOT) compilation, which can compile code into native machine code before execution.