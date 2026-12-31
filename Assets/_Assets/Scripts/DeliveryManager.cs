using System;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public static DeliveryManager Instance { get; private set; }

    public event EventHandler OnWaitingRecipesChanged;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailed;

    [SerializeField] private RecipeListSO recipeListSO;

    private const float SPAWN_RECIPE_TIMER_MAX = 4f;
    private const int WAITING_RECIPES_MAX = 4;

    private readonly List<RecipeSO> waitingRecipeSOList = new List<RecipeSO>();
    private float spawnRecipeTimer;
    private int successfulRecipesAmount;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (!KitchenGameManager.Instance.IsGamePlaying() || waitingRecipeSOList.Count >= WAITING_RECIPES_MAX)
        {
            return;
        }

        spawnRecipeTimer -= Time.deltaTime;
        if (spawnRecipeTimer <= 0f)
        {
            spawnRecipeTimer = SPAWN_RECIPE_TIMER_MAX;
            waitingRecipeSOList.Add(recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)]);
            OnWaitingRecipesChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        // Plates reject duplicates, so matching sets means matching recipes.
        HashSet<KitchenObjectSO> plateContents = new HashSet<KitchenObjectSO>(plateKitchenObject.GetKitchenObjectSOList());
        int matchIndex = waitingRecipeSOList.FindIndex(recipeSO => plateContents.SetEquals(recipeSO.kitchenObjectSOList));

        if (matchIndex < 0)
        {
            OnRecipeFailed?.Invoke(this, EventArgs.Empty);
            return;
        }

        successfulRecipesAmount++;
        waitingRecipeSOList.RemoveAt(matchIndex);
        OnWaitingRecipesChanged?.Invoke(this, EventArgs.Empty);
        OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
    }

    public List<RecipeSO> GetWaitingRecipeSOList()
    {
        return waitingRecipeSOList;
    }

    public int GetSuccessfulRecipesAmount()
    {
        return successfulRecipesAmount;
    }
}
