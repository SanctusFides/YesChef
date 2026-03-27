using UnityEngine;

public class CuttingCounterVisual : MonoBehaviour
{
    // OpenClose is the trigger string on the animation for the container objects
    private const string CUT = "Cut";

    [SerializeField] private CuttingCounter cuttingCounter;
    private Animator animator;

    private void Awake()
    {
        // on creation, instantiate the animator for opening and closing the lid on the container
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        cuttingCounter.OnCut += CuttingCounter_OnCut;
    }

    private void CuttingCounter_OnCut(object sender, System.EventArgs e)
    {
        animator.SetTrigger(CUT);
    }
}
