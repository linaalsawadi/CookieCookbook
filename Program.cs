using CookieCookbook.Recipes;
using CookieCookbook.Recipes.Ingredients;
using System;


var cookiesRecipesApp = new CookiesRecipesApp(new RecipesRepository(new StringsTextualRepository()), new RecipesConsoleUserInteraction(new IngredientRegister()));
cookiesRecipesApp.Run("recipes.txt");

public class CookiesRecipesApp
{
    private readonly IRecipesRepository _recipesRepository;
    private readonly IRecipesUserInteraction _recipesUserInteraction;
    public CookiesRecipesApp(IRecipesRepository recipesRepository, IRecipesUserInteraction recipesUserInteraction)//“I don’t care which concrete class you give me — as long as it implements IRecipesRepository.”
    {
        _recipesRepository = recipesRepository;
        _recipesUserInteraction = recipesUserInteraction;
    }
    public void Run(string filePath)
    {
        var allRecipes = _recipesRepository.Read(filePath);
        _recipesUserInteraction.PrintExistingRecipes(allRecipes);

        _recipesUserInteraction.PromptToCreateRecipe();

        var ingredients = _recipesUserInteraction.ReadIngredientsFromUser();

        if (ingredients.Count() > 0)
        {
            var recipe = new Recipe(ingredients);
            allRecipes.Add(recipe);
            _recipesRepository.Write(filePath, allRecipes);

            _recipesUserInteraction.ShowMessage("Recipe added: ");
            _recipesUserInteraction.ShowMessage(recipe.ToString());
        }
        else
        {
            _recipesUserInteraction.ShowMessage("No ingredients have been selected. " +
                "Recipe will not be saved.");
        }
        _recipesUserInteraction.Exit();
    }
}

public interface IRecipesUserInteraction
{
    public void ShowMessage(string message);
    public void Exit();
    void PrintExistingRecipes(IEnumerable<Recipe> allRecipes);
    void PromptToCreateRecipe();
    IEnumerable<Ingredient> ReadIngredientsFromUser();
}

public class IngredientRegister
{
   public IEnumerable<Ingredient> All { get; } = new List<Ingredient> 
   { 
        new WheatFlour(),
        new SpeltFlour(),
        new Butter(),
        new Chocolate(),
        new Sugar(),
        new Cinnamon(),
        new Cardamom(),
        new CocoaPowder()
   };

    internal Ingredient GetById(int id)
    {
        foreach(var ingredient in All)
        {
            if (ingredient.Id == id)
            {
                return ingredient;
            }
        }
        return null; 
    }
}

public class RecipesConsoleUserInteraction : IRecipesUserInteraction
{
    public readonly IngredientRegister _ingredientRegister;

    public RecipesConsoleUserInteraction(IngredientRegister ingredientRegister)
    {
        _ingredientRegister = ingredientRegister;
    }
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void PrintExistingRecipes(IEnumerable<Recipe> allRecipes)
    {
        if (allRecipes.Count() > 0) 
        { 
            int counter = 1;
            foreach (var recipe in allRecipes)
            {
                Console.WriteLine($"*****{counter}*****");
                Console.WriteLine(recipe.ToString());
                counter++;
            }
        }
    }
    public void PromptToCreateRecipe()
    {
        Console.WriteLine("Create a new cookie recipe!"+
            "Available ingredients are: ");
        foreach (var ingredient in _ingredientRegister.All)
        {
            Console.WriteLine($"{ingredient.ToString()}");
        }
    }
    public IEnumerable<Ingredient> ReadIngredientsFromUser()
    {
        bool shallstop = false;
        var ingredients = new List<Ingredient>();
        while (!shallstop) 
        {
            Console.WriteLine("Add an ingredient by its ID, " +
                    "or type anything else if finished.");
            var userInput = Console.ReadLine();
            if (int.TryParse(userInput,out int id)) 
            {
                var ingredient = _ingredientRegister.GetById(id);
                if (ingredient is not null)
                {
                    ingredients.Add(ingredient);
                }
                else
                {
                    Console.WriteLine("Ingredient not found. Please enter a valid ingredient id or press anything to finish:");
                }
            }
            else 
            {
                shallstop = true;
            }
        }
        return ingredients;
    }
    public void Exit()
    {
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}


public interface IRecipesRepository
{
    public List<Recipe> Read(string filePath);
    void Write(string filePath, List<Recipe> allRecipes);
}
public class RecipesRepository : IRecipesRepository
{
    private readonly IStringsRepository _stringsRepository;

    public RecipesRepository(IStringsRepository stringsRepository)
    {
        _stringsRepository = stringsRepository;
    }
    public List<Recipe> Read(string filePath)
    {
        return new List<Recipe> 
        {
            new Recipe(new List<Ingredient>
            {
            new WheatFlour(),
            new Butter(),
            new Sugar()
            }),
            new Recipe(new List<Ingredient>
            {
            new CocoaPowder(),
            new SpeltFlour(),
            new Cinnamon()
            })
        };
    }

    public void Write(string filePath, List<Recipe> allRecipes)
    {
        var recipesAsStrings = new List<string>();
        foreach (var recipe in allRecipes)
        {
            var allIds = new List<int>(); 
            foreach(var ingredient in recipe.Ingredients)
            {
                allIds.Add(ingredient.Id);
            }
            recipesAsStrings.Add(string.Join(",", allIds));
        }
        _stringsRepository.Write(filePath, recipesAsStrings);
    }
}


public interface IStringsRepository
{
    List<string> Read(string filePath);
    void Write(string filePath, List<string> strings);
}
public class StringsTextualRepository : IStringsRepository
{
    private static readonly string Separator = Environment.NewLine;
    public List<string> Read(string filePath)
    {
        var fileContents = File.ReadAllText(filePath);
        return fileContents.Split(Separator).ToList();
    }

    public void Write(string filePath, List<string> strings)
    {
        File.WriteAllText(filePath, string.Join(Separator, strings));
    }
}