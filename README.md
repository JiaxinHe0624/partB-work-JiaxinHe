# Recipe Management System

Recipe manager built for COMP2021 Assignment 1. Part A implements the core collections in `RecipeManager`; Part B adds LINQ searching, a protein report, and a saved-recipe collection. The console menu and the JSON loader are supplied by the course.

## Projects

- `RecipeManagement.Core/Models/` — `Recipe`, `NutritionInfo`, `RecipeDataFile`
- `RecipeManagement.Core/RecipeLoader.cs` — reads `data/recipes.json`
- `RecipeManagement.Core/IRecipeManager.cs` — public API
- `RecipeManagement.Core/RecipeManager.cs` — the implementation
- `RecipeManagement.Application/` — console menu
- `RecipeManagement.Tests/` — xUnit tests
- `data/recipes.json` — recipe dataset

## Build and test

Run these from the repository root:

```bash
dotnet build
dotnet test
```

Run the console application:

```bash
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

Menu options 1–14 cover the Part A features (lookup, shopping list, cooking plan, instruction queue). Options 15–21 cover the Part B features (title search, ingredient search, protein report, saved recipes).

## Part A collections

| Feature | Collection | File |
| --- | --- | --- |
| Recipe catalogue | `Dictionary<int, Recipe>` | `RecipeManager.cs` |
| Shopping list | `List<string>` | `RecipeManager.cs` |
| Cooking plan | `LinkedList<int>` | `RecipeManager.cs` |
| Removed recipe history | `Stack<int>` | `RecipeManager.cs` |
| Instruction queue | `Queue<string>` | `RecipeManager.cs` |

## Part B collection

Saved recipes use `HashSet<int>`: unique ids, and average O(1) add, remove and membership checks. See `Design.md` for the reasoning and the complexity table.

## Tests

`RecipeManagement.Tests` contains:

- `RecipeManagerTests.cs` — the supplied examples for the Part A behaviour
- `ShoppingListTest.cs` — shopping list behaviour
- `PartBTests.cs` — title search, ingredient search, protein report, saved recipes, and one end-to-end workflow test