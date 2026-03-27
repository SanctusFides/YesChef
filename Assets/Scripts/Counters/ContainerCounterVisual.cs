using UnityEngine;

public class ContainerCounterVisual : MonoBehaviour
{
    // OpenClose is the trigger string on the animation for the container objects
    private const string OPEN_CLOSE = "OpenClose";

    [SerializeField] private ContainerCounter containerCounter;
    private Animator animator;

    private void Awake()
    {
        // on creation, instantiate the animator for opening and closing the lid on the container
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // after creation, subscribe this function to the event handler in ContainerCounter class
        containerCounter.OnPlayerGrabbedObject += ContainerCounter_OnPlayerGrabbedObject;
    }

    private void ContainerCounter_OnPlayerGrabbedObject(object sender, System.EventArgs e)
    {
        animator.SetTrigger(OPEN_CLOSE);
    }
}
