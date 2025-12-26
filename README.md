# LifeSimulation

LifeSimulation is a simulation game (Conway's Life) implemented in C# with two modes: Windows Forms and a console interface.
The project demonstrates the separation of logic and graphics: the "GameEngine" is interface-independent, making the code portable and extensible.

---

## Features
Controls the density and size of the field.
Two interfaces:
WinForms — graphical mode.
Console — text mode.
The logic is located in a separate module, "LifeSimulation.Core."

---

## Structure of project
LifeSimulation.sln
├── LifeSimulation.Core       // Логика игры
├── LifeSimulation.WinForms   // Графический интерфейс
└── LifeSimulation.Console    // Консольный интерфейс

---
## Installation and launch
Clone the repository:
   git clone https://github.com/GadkiDJ/LifeSimulation.git
   cd LifeSimulation
Launch the desired mode:
   ###WinForms: dotnet run --project LifeSimulation
   ###Console: dotnet run --project ConsoleLife
