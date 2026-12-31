using UnityEngine;

public class ResetStaticDataManager : MonoBehaviour
{
    // Static events outlive scenes. Clear them before SoundManager.Start subscribes again.
    private void Awake()
    {
        CuttingCounter.ResetStaticData();
        BaseCounter.ResetStaticData();
        TrashCounter.ResetStaticData();
    }
}
