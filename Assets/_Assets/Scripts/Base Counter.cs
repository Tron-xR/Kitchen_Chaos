using System;
using UnityEngine;

public class BaseCounter : MonoBehaviour,IKitchenObjectParent
{
    public static event EventHandler OnAnyObjectPlacedHere;

    public static void ResetStaticData()
    {
        OnAnyObjectPlacedHere = null;
    }

    [SerializeField] Transform counterTopPoint;


    private KitchenObjects kitchenObjects;


    public virtual void Interact(Player player)
    {

    }
    public virtual void InteractAlternate(Player player)
    {
       
    }
    public Transform GetKitchenObjectFollowTransform()
    {
        return counterTopPoint;
    }
    public void SetKitchenObjects(KitchenObjects kitchenObjects)
    {
        this.kitchenObjects = kitchenObjects;

        if (kitchenObjects != null)
        {
            OnAnyObjectPlacedHere?.Invoke(this, EventArgs.Empty);
        }
    }
    public KitchenObjects GetKitchenObject()
    {
        return kitchenObjects;
    }
    public void ClearKitchenObjects()
    {
        kitchenObjects = null;
    }
    public bool HasKitchenObject()
    {
        return kitchenObjects != null;
    }

    // Moves this counter's object onto the plate the player holds, if it holds one that accepts it.
    protected bool TryAddToPlate(Player player)
    {
        if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject) &&
            plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
        {
            GetKitchenObject().DestroySelf();
            return true;
        }
        return false;
    }

}
