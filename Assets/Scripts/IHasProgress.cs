using System;
using UnityEngine;

public interface IHasProgress
{
    // EventHandler for displaying the progress bar on ProgressBarUI, it's arg is for the value to fill the bar to
    public event EventHandler<OnProgressChangedEventArgs> OnProgressChanged;
    public class OnProgressChangedEventArgs : EventArgs
    {
        public float progressNormalized;
    }


}
