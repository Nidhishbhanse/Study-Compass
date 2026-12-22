# Study Compass

A desktop study planner developed in C# as my final project for CSC 260 — Object-Oriented Design at Dakota State University. It helps students organize academic tasks, prioritize their work and track study progress.

## Features

- Add assignments and study tasks with due dates and estimated durations.
- Recommend the next incomplete task based on its calculated priority.
- Mark tasks as completed and track progress.
- Use a 25-minute focus timer with start and reset controls.
- Validate task titles and prevent negative durations.

## Technologies

C#, .NET 10, Windows Forms

## Object-Oriented Design

| Principle | Implementation |
| --- | --- |
| Encapsulation | Private duration field accessed through a validated property. |
| Abstraction | `AcademicTask` defines common properties and an abstract priority method. |
| Inheritance | `Assignment` and `StudyTask` inherit from `AcademicTask`. |
| Polymorphism | Each task type overrides `CalculatePriority()` with its own calculation. |

Assignment priority is calculated as difficulty multiplied by two. Study task priority is calculated as duration in minutes divided by 30 using integer division. The planner recommends the incomplete task with the highest priority score.

## Project Structure

```text
StudyCompass.slnx
StudyCompass/
├── AcademicTask.cs
├── Assignment.cs
├── StudyTask.cs
├── StudyPlanner.cs
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Program.cs
└── StudyCompass.csproj
```

## Running Locally

Requires Windows and the .NET 10 SDK.

Open `StudyCompass.slnx` in a compatible version of Visual Studio with the .NET desktop development workload installed, then build and run the project.

Alternatively, from the repository root:

```bash
dotnet run --project StudyCompass/StudyCompass.csproj
```

Tasks are stored in memory during the current session and are not saved after closing the application.

## Author

Nidhish Bhanse
