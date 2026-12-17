using UnityEngine;

public class MARS_RoverLaunchManager : MonoBehaviour
{
    public MARS_LeverInteraction[] levers;
    public MARS_LaunchClick launchClick;

    public void TryLaunch()
    {
        foreach (MARS_LeverInteraction lever in levers)
        {
            if (lever == null || !lever.IsActivated)
            {
                Debug.Log("Активируй все пять рычагов!");
                return;
            }
        }

        launchClick.Launch();
    }
}