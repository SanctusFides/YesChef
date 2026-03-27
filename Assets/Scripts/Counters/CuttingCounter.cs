using System;
using UnityEngine;

public class CuttingCounter : BaseCounter, IHasProgress
{
    // this is a static event handler that is a single handler used on all the instances of the cutting counters
    public static event EventHandler OnAnyCut;

    new public static void ResetStaticData()
    {
        OnAnyCut = null;
    }

    // EventHandler for the cutting animator on the CuttingCounterVisual
    public event EventHandler OnCut;
    // EventHandler for displaying the progress bar on ProgressBarUI, it's arg is for the value to fill the bar to
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;


    [SerializeField] private CuttingRecipeSO[] cuttingRecipeSOArray;

    private int cuttingProgress;

    public override void Interact(Player player)
    {
        if (!HasKitcheObject())
        {
            // There is no KitchenObject already on counter

            if (player.HasKitcheObject())
            {
                if (HasRecipeWithInput(player.GetKitchenObject().GetKitchenObjectSO()))
                {
                    // Player currently carrying object - so set it on the 
                    player.GetKitchenObject().SetKitchenObjectParent(this);
                    cuttingProgress = 0;

                    CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());


                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        // cast the first to a float to allow division to work without truncating 
                        // important to note that the cutting progress is a progress bar and not a health bar, it fills left to right
                        progressNormalized = (float)cuttingProgress / cuttingRecipeSO.cuttingProgressMax
                    });
                }
            }
            else
            {
                // Player carrying nothing - so do nothing
            }
        } else
        {
            // There already is a KitchenObject on counter
            if (player.HasKitcheObject())
            {
                // Player is carrying something and the object is a plate, then put ingredient on plate and delete it off counter
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    // TryAdd returns true if the ingredient is not already in list, otherwise ingredient already added to plate, so don't destroy
                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
                    {
                        GetKitchenObject().DestroySelf();
                    }
                }
            } else
            {
                // Player carrying nothing - so pick it up
                GetKitchenObject().SetKitchenObjectParent(player);
            }

        }
    }

    public override void InteractAlternate(Player player)
    {
        // This validates to check if there is a kitchen object on top and that it is valid cutting input. Prevents error if cut into slices and then cut again
        if (HasKitcheObject() && HasRecipeWithInput(GetKitchenObject().GetKitchenObjectSO()))
        {
            cuttingProgress++;

            // This invokes the EventHandler for the cutting animation
            OnCut?.Invoke(this, EventArgs.Empty);
            // This invokes the EventHandler for the cutting sound effect
            OnAnyCut?.Invoke(this, EventArgs.Empty);

            // Converts the kitchen object into the CuttingRecipeSO which has the input(whole ingreident) and output(sliced version) along with max hp
            CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());

            // This invokes the EventHandler for the progress bar and passes in the current progress count
            OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
            {
                // cast the first to a float to allow division to work without truncating 
                progressNormalized = (float)cuttingProgress / cuttingRecipeSO.cuttingProgressMax
            });

            // Checks if enough cuts have been made to complete the task, each ingredient has their own value of required cuts to slice it up
            if (cuttingProgress >= cuttingRecipeSO.cuttingProgressMax)
            {
                // creates the output version (the sliced version of the ingredient)
                KitchenObjectSO outputKitchenObjectSO = GetOutputForInput(GetKitchenObject().GetKitchenObjectSO());
                // Destroy the current item placed there to be sliced and then instantiate the cut version and set it onto the counter to be picked up
                GetKitchenObject().DestroySelf();
                KitchenObject.SpawnKitchenObject(outputKitchenObjectSO, this);
            }
        }
    }

    private bool HasRecipeWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        // Validates that the object attempting to be placed down is a valid cuttable item. This prevents the items like bread and meat from causing errors
        CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(inputKitchenObjectSO);
        if (cuttingRecipeSO != null)
        {
            return true;
        }
        return false;
    }

    private KitchenObjectSO GetOutputForInput(KitchenObjectSO inputKitchenObjectSO)
    {
        CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(inputKitchenObjectSO);
        if (cuttingRecipeSO != null) 
        {
            return cuttingRecipeSO.output;
        }
        return null;
    }

    private CuttingRecipeSO GetCuttingRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (CuttingRecipeSO cuttingRecipeSO in cuttingRecipeSOArray)
        {
            if (cuttingRecipeSO.input == inputKitchenObjectSO)
            {
                return cuttingRecipeSO;
            }
        }
        return null;
    }
}
