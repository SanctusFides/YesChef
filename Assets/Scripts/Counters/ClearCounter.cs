using UnityEngine;

public class ClearCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;


    public override void Interact(Player player)
    {
        if (!HasKitcheObject())
        {
            // There is no KitchenObject already on counter

            if (player.HasKitcheObject())
            {
                // Player currently carrying object - so set it on the 
                player.GetKitchenObject().SetKitchenObjectParent(this);

            } 
            else
            {
                // Player carrying nothing - so do nothing
            }
        } 
        else
        {
            // There already is a KitchenObject on counter
            if (player.HasKitcheObject())
            {
                // Player is carrying something and the object is a plate, then put ingredient on plate and delete it off counter
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    // Player is carrying a plate
                    // TryAdd returns true if the ingredient is not already in list, otherwise ingredient already added to plate, so don't destroy
                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
                    {
                        GetKitchenObject().DestroySelf();
                    }
                } 
                else
                {
                    // player carrying something else but not a plate, such as carrying sliced ingredients over to a plate
                    if (GetKitchenObject().TryGetPlate(out plateKitchenObject))
                    {
                        // Counter is holding a plate - so place valid ingr on top of plate and then delete it out of player hands
                        if (plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
                        {
                            player.GetKitchenObject().DestroySelf();
                        }
                    }
                }
            }
            else
            {
                // Player carrying nothing - so pick it up
                GetKitchenObject().SetKitchenObjectParent(player);
            }

        }
    }

}
