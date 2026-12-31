using UnityEngine;

public class ClearCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;
    public override void Interact(Player player)
    {
        if(!HasKitchenObject())
        {
            //counter doesn't have a kitchen object
            if (player.HasKitchenObject())
            {
                //player has a kitchen object
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
            else
            {
             // player doesn't have a kitchen object 
            }

        }
        else
        {
            //counter has a kitchen object
            if (player.HasKitchenObject())
            {
                //player is carrying a plate: add the counter's object to it
                if (!TryAddToPlate(player))
                {
                    //or the counter has a plate: add the player's object to it
                    if (GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject) &&
                        plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
                    {
                        player.GetKitchenObject().DestroySelf();
                    }
                }
            }
            else
            {
                //player doesn't have a kitchen object
                GetKitchenObject().SetKitchenObjectParent(player);
            }

        }
        
    }

}
