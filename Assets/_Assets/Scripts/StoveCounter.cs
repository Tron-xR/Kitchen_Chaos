using System;
using UnityEngine;

public class StoveCounter : BaseCounter, IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }

    public enum State
    {
        Idle,
        Frying,
        Fried,
        Burned,
    }

    [SerializeField] private FryingRecipeSO[] fryingRecipeSOArray;
    [SerializeField] private BurningRecipeSO[] burningRecipeSOArray;

    private State state;
    private float timer;
    private FryingRecipeSO fryingRecipeSO;
    private BurningRecipeSO burningRecipeSO;

    private void Update()
    {
        switch (state)
        {
            case State.Frying:
                timer += Time.deltaTime;
                SetProgress(timer / fryingRecipeSO.fryingTimerMax);

                if (timer >= fryingRecipeSO.fryingTimerMax)
                {
                    GetKitchenObject().DestroySelf();
                    KitchenObjects.SpawnKitchenObject(fryingRecipeSO.output, this);

                    burningRecipeSO = GetBurningRecipeSOWithInput(fryingRecipeSO.output);
                    timer = 0f;
                    SetState(burningRecipeSO != null ? State.Fried : State.Burned);
                }
                break;
            case State.Fried:
                timer += Time.deltaTime;
                SetProgress(timer / burningRecipeSO.burningTimerMax);

                if (timer >= burningRecipeSO.burningTimerMax)
                {
                    GetKitchenObject().DestroySelf();
                    KitchenObjects.SpawnKitchenObject(burningRecipeSO.output, this);

                    SetState(State.Burned);
                    SetProgress(0f);
                }
                break;
        }
    }

    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            if (player.HasKitchenObject())
            {
                FryingRecipeSO recipe = GetFryingRecipeSOWithInput(player.GetKitchenObject().GetKitchenObjectSO());
                if (recipe != null)
                {
                    player.GetKitchenObject().SetKitchenObjectParent(this);
                    fryingRecipeSO = recipe;
                    timer = 0f;
                    SetState(State.Frying);
                    SetProgress(0f);
                }
            }
        }
        else if (!player.HasKitchenObject())
        {
            GetKitchenObject().SetKitchenObjectParent(player);
            ResetStove();
        }
        else if (TryAddToPlate(player))
        {
            ResetStove();
        }
    }

    public bool IsFried()
    {
        return state == State.Fried;
    }

    private void ResetStove()
    {
        SetState(State.Idle);
        SetProgress(0f);
    }

    private void SetState(State state)
    {
        this.state = state;
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
    }

    private void SetProgress(float progressNormalized)
    {
        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
        {
            progressNormalized = Mathf.Clamp01(progressNormalized)
        });
    }

    private FryingRecipeSO GetFryingRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (FryingRecipeSO recipe in fryingRecipeSOArray)
        {
            if (recipe.input == inputKitchenObjectSO)
            {
                return recipe;
            }
        }
        return null;
    }

    private BurningRecipeSO GetBurningRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (BurningRecipeSO recipe in burningRecipeSOArray)
        {
            if (recipe.input == inputKitchenObjectSO)
            {
                return recipe;
            }
        }
        return null;
    }
}
