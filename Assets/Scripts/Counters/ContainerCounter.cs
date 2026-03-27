using System;
using UnityEngine;

public class ContainerCounter : BaseCounter
{
    public EventHandler OnPlayerGrabbedObject;


    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    public override void Interact(Player player)
    {
        if (!player.HasKitcheObject())
        {
            // if player does not have an object already, then create one and give it to them 

            // These containers are the bins the player gets objects (ingredients/plates) from, so instiantiate and then attach it to player
            KitchenObject.SpawnKitchenObject(kitchenObjectSO, player);

            // Fires off the event which the subscriber is in ContainerCounterVisual
            OnPlayerGrabbedObject?.Invoke(this, EventArgs.Empty);
        } else
        {
            // if player already has object - do nothing, useless else block but good for clear notation 
        }
    }
}
