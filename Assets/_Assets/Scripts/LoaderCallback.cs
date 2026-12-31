using UnityEngine;

public class LoaderCallback : MonoBehaviour
{
    private bool isFirstUpdate = true;

    private void Update()
    {
        // Wait one frame so the loading screen is drawn before the blocking load.
        if (isFirstUpdate)
        {
            isFirstUpdate = false;
            return;
        }
        Loader.LoaderCallback();
    }
}
