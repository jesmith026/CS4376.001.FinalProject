# CS4376.001 Final Project: Library Management System

This is our team's final project: an object-oriented analysis and design of a Library Management System, plus a partial implementation. The system covers a catalog of library items, member accounts, borrowing and returning, and reservations for items that are checked out. The grade depends mostly on the design work (requirements, use cases, domain model, SSDs, operation contracts, interaction diagrams, a design class diagram, and GRASP rationale), with at least three core use cases implemented in code to match it. The full assignment is in [`docs/assignment/Final Project.pdf`](docs/assignment/Final%20Project.pdf).

## Partial Implementation

The partial implementation is a C# (.NET 10) console app covering Borrow Item, Return Item and Reserve Item. [`docs/implementation/design-to-code.md`](docs/implementation/design-to-code.md) explains how each interaction diagram maps to the code.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download). From the repo root:

| | macOS / Linux | Windows (PowerShell) |
|---|---|---|
| Start the interactive CLI (type `help`) | `./run.sh` | `.\run.ps1` |
| Run the unit tests | `./run.sh test` | `.\run.ps1 test` |

The scripts wrap `dotnet run --project src/LibrarySystem.Cli` and `dotnet test`.

## Repository Layout

```
.
├── README.md
├── LibrarySystem.slnx
├── run.sh / run.ps1            # Launch the CLI or run tests (macOS/Linux, Windows)
├── src/
│   ├── LibrarySystem/          # Class library: Controllers, Application, Domain, Enumerations, Infrastructure
│   ├── LibrarySystem.Cli/      # Interactive console front end + seed data
│   └── LibrarySystem.Tests/    # xUnit tests, one class per use case
└── docs/
    ├── decisions-and-assumptions.md # Team decisions and assumptions beyond the assignment
    ├── assignment/
    │   └── Final Project.pdf   # Original assignment description
    ├── requirements/
    │   └── requirements_wip.md # Working list of requirements (in progress)
    └── use-cases/
        ├── README.md           # Actors, use case index, key terms, decisions, open issues
        └── ucNN-*.md           # One document per use case (UC1 to UC10)
```
