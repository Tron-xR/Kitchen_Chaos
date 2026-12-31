using UnityEngine;

public static class VolumeStep
{
    // Steps 0, 0.1 ... 1, then wraps to 0. Rounding avoids float drift.
    public static float Next(float volume)
    {
        return ((Mathf.RoundToInt(volume * 10f) + 1) % 11) / 10f;
    }
}
