using System.Collections.Generic;
using RecipeManagement.Core;
using Xunit;

namespace RecipeManagement.Tests;

public sealed class PartBTests
{
    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new List<Recipe>
        {
            new Recipe
            {
                Id = 1,
                Title = "Chicken Curry",
                Ingredients = new List<string> { "500 g chicken", "1 onion", "curry paste" },
                Instructions = new List<string> { "Step one", "Step two" },
                Nutrition = new NutritionInfo { ProteinG = 35 }
            },
            new Recipe
            {
                Id = 2,
                Title = "Beef Stew",
                Ingredients = new List<string> { "400 g beef", "2 carrots" },
                Nutrition = new NutritionInfo { ProteinG = 28 }
            },
            new Recipe
            {
                Id = 3,
                Title = "Tomato Soup",
                Ingredients = new List<string> { "1 kg tomato", "1 onion" },
                Nutrition = new NutritionInfo { ProteinG = 4 }
            },
            new Recipe
            {
                Id = 4,
                Title = "Garden Salad",
                Ingredients = new List<string> { "lettuce", "tomato" }
            }
        });
    }

    [Fact]
    public void SearchByTitle_IgnoresCase()
    {
        RecipeManager manager = CreateManager();

        var results = manager.SearchByTitle("chicken");

        Assert.Single(results);
        Assert.Equal(1, results[0].Id);
    }

    [Fact]
    public void SearchByTitle_MatchesPartialText()
    {
        RecipeManager manager = CreateManager();

        var results = manager.SearchByTitle("stew");

        Assert.Single(results);
        Assert.Equal(2, results[0].Id);
    }

    [Fact]
    public void SearchByIngredient_ReturnsEachRecipeOnlyOnce()
    {
        RecipeManager manager = CreateManager();

        // Recipe 1 matches "onion" on one ingredient, so it must not be repeated
        // even when several of its ingredients could match.
        var results = manager.SearchByIngredient("onion");

        Assert.Equal(2, results.Count);
        Assert.Equal(1, CountOf(results, 1));
        Assert.Equal(1, CountOf(results, 3));
    }

    private static int CountOf(IReadOnlyList<Recipe> recipes, int recipeId)
    {
        int count = 0;
        foreach (Recipe recipe in recipes)
        {
            if (recipe.Id == recipeId)
            {
                count++;
            }
        }

        return count;
    }

    [Fact]
    public void SearchByIngredient_IgnoresCase()
    {
        RecipeManager manager = CreateManager();

        var results = manager.SearchByIngredient("TOMATO");

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void GetHighestProteinRecipes_ReturnsDescendingOrder()
    {
        RecipeManager manager = CreateManager();

        var results = manager.GetHighestProteinRecipes(2);

        Assert.Equal(2, results.Count);
        Assert.Equal(1, results[0].Id);
        Assert.Equal(2, results[1].Id);
    }

    [Fact]
    public void GetHighestProteinRecipes_SkipsRecipesWithoutProteinData()
    {
        RecipeManager manager = CreateManager();

        var results = manager.GetHighestProteinRecipes(10);

        // Recipe 4 has no nutrition data, so it must not appear.
        Assert.Equal(3, results.Count);
        Assert.DoesNotContain(results, recipe => recipe.Id == 4);
    }

    [Fact]
    public void GetHighestProteinRecipes_ReturnsEmptyForNonPositiveCount()
    {
        RecipeManager manager = CreateManager();

        Assert.Empty(manager.GetHighestProteinRecipes(0));
        Assert.Empty(manager.GetHighestProteinRecipes(-1));
    }

    [Fact]
    public void AddSavedRecipe_RejectsDuplicate()
    {
        RecipeManager manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(1));
        Assert.False(manager.AddSavedRecipe(1));
        Assert.Single(manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_RejectsUnknownRecipe()
    {
        RecipeManager manager = CreateManager();

        Assert.False(manager.AddSavedRecipe(999));
        Assert.False(manager.IsRecipeSaved(999));
    }

    [Fact]
    public void RemoveSavedRecipe_ReportsWhetherItWasSaved()
    {
        RecipeManager manager = CreateManager();
        manager.AddSavedRecipe(2);

        Assert.True(manager.RemoveSavedRecipe(2));
        Assert.False(manager.RemoveSavedRecipe(2));
        Assert.False(manager.IsRecipeSaved(2));
    }

    [Fact]
    public void GetSavedRecipes_ReturnsACopyNotTheInternalCollection()
    {
        RecipeManager manager = CreateManager();
        manager.AddSavedRecipe(1);

        var copy = manager.GetSavedRecipes();
        manager.AddSavedRecipe(3);

        Assert.Single(copy);
        Assert.Equal(2, manager.GetSavedRecipes().Count);
    }

    [Fact]
    public void PartBWorkflow_SearchSaveAndCookStillWork()
    {
        RecipeManager manager = CreateManager();

        // Search by title, then save the result.
        var found = manager.SearchByTitle("curry");
        Assert.Single(found);

        Recipe recipe = found[0];
        Assert.True(manager.AddSavedRecipe(recipe.Id));
        Assert.True(manager.IsRecipeSaved(recipe.Id));
        Assert.Single(manager.GetSavedRecipes());

        // The saved recipe still works with the Part A features.
        var protein = manager.GetHighestProteinRecipes(1);
        Assert.Equal(recipe.Id, protein[0].Id);

        Assert.True(manager.StartCooking(recipe.Id));
        Assert.Equal("Step one", manager.PeekNextInstruction());

        Assert.True(manager.AddRecipeToCookingPlan(recipe.Id));
        Assert.True(manager.RemoveRecipeFromCookingPlan(recipe.Id));
        Assert.True(manager.RestoreLastRemovedRecipe());

        Assert.True(manager.RemoveSavedRecipe(recipe.Id));
        Assert.False(manager.IsRecipeSaved(recipe.Id));
    }
}