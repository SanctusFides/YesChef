using UnityEngine;

[CreateAssetMenu()]
public class KitchenObjectSO : ScriptableObject
{
    // Scriptable Objects are basically DTOs for Unity, this is mostly used to hold the prefab object being used
    public Transform preFab;
    public Sprite sprite;
    public string objectName;

}
