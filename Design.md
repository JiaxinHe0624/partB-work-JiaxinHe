# Design

## 1. Saved recipe collection

For the saved/favourite feature I selected `HashSet<int>`.

A `HashSet<int>` stores only unique values, so the collection itself enforces the "no duplicate saved recipe" rule: calling `Add` with an id that is already present returns `false` and leaves the set unchanged. That means the manager does not need a separate `Contains` check before every insertion, and the duplicate rule cannot be broken by forgetting to check.

Membership checks, additions and removals are all average O(1), because the set locates an element by hashing the integer value and then inspecting a single bucket. This matters because `IsRecipeSaved` is the operation the menu calls most often, and a linear scan of a `List<int>` would make it O(n).

Order is not required for saved recipes, which is why a set is a better fit than a `List<int>`. If sorted or insertion order were needed, a `List<int>` or a `SortedSet<int>` would be the correct choice instead.

The set only stores recipe ids rather than `Recipe` objects. The `Dictionary<int, Recipe>` from Part A remains the single source of truth for the recipe data, so a saved recipe can never hold a stale copy of a title, ingredient list or nutrition value.

## 2. Integration

The Part B features are built on top of the Part A catalogue instead of duplicating it. Title search, ingredient search and the protein report all query `_byId.Values`, so every recipe that was added, loaded from JSON or removed through the Part A API is immediately visible to the Part B queries without any synchronisation step. `AddSavedRecipe` validates the id with `FindRecipe`, which is the Part A dictionary lookup and therefore average O(1); an id that does not exist in the catalogue is rejected and never enters the saved set. Each query materialises its result into a new `List<Recipe>` and `GetSavedRecipes` returns `new List<int>(_saved)`, so callers receive a copy and can never modify the manager's internal collections. The saved ids also stay compatible with the Part A workflow: a saved recipe can still be added to the cooking plan and started with `StartCooking`, because both features refer to the same recipe id space.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title/ingredient search | Recipe collection | O(n) | Each recipe may need to be inspected. |
| Check whether a recipe is saved | `HashSet<int>` | Average O(1) | The integer key is hashed and a single bucket is inspected; no scan of the collection is required. |