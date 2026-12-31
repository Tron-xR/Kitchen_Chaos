using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private const string PLAYER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectsVolume";

    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioClipRefsSO audioClipRefsSO;

    private AudioSource audioSource;
    private float volume;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        volume = PlayerPrefs.GetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, 1f);
    }

    private void Start()
    {
        DeliveryManager.Instance.OnRecipeSuccess += (sender, e) => PlaySound(audioClipRefsSO.deliverySuccess);
        DeliveryManager.Instance.OnRecipeFailed += (sender, e) => PlaySound(audioClipRefsSO.deliveryFail);
        Player.Instance.OnPickedSomething += (sender, e) => PlaySound(audioClipRefsSO.objectPickup);
        CuttingCounter.OnAnyCut += (sender, e) => PlaySound(audioClipRefsSO.chop);
        BaseCounter.OnAnyObjectPlacedHere += (sender, e) => PlaySound(audioClipRefsSO.objectDrop);
        TrashCounter.OnAnyObjectTrashed += (sender, e) => PlaySound(audioClipRefsSO.trash);
    }

    private void PlaySound(AudioClip[] audioClipArray, float volumeMultiplier = 1f)
    {
        audioSource.PlayOneShot(audioClipArray[Random.Range(0, audioClipArray.Length)], volumeMultiplier * volume);
    }

    public void PlayFootstepsSound()
    {
        PlaySound(audioClipRefsSO.footstep, 0.6f);
    }

    public void PlayCountdownSound()
    {
        PlaySound(audioClipRefsSO.warning);
    }

    public void PlayWarningSound()
    {
        PlaySound(audioClipRefsSO.warning, 0.6f);
    }

    public void ChangeVolume()
    {
        volume = VolumeStep.Next(volume);
        PlayerPrefs.SetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, volume);
        PlayerPrefs.Save();
    }

    public float GetVolume()
    {
        return volume;
    }
}
