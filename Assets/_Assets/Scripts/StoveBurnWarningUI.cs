using UnityEngine;
using UnityEngine.UI;

public class StoveBurnWarningUI : MonoBehaviour
{
    public const float BURN_SHOW_PROGRESS = 0.5f;

    [SerializeField] private StoveCounter stoveCounter;
    [SerializeField] private GameObject warningIcon;
    [SerializeField] private Image barImage;

    private Color barColor;
    private bool isWarning;

    private void Start()
    {
        barColor = barImage.color;
        stoveCounter.OnProgressChanged += StoveCounter_OnProgressChanged;
        warningIcon.SetActive(false);
    }

    private void Update()
    {
        if (!isWarning)
        {
            return;
        }

        float flashSpeed = 6f;
        float flash = Mathf.PingPong(Time.time * flashSpeed, 1f);
        warningIcon.transform.localScale = Vector3.one * Mathf.Lerp(0.8f, 1.2f, flash);
        barImage.color = Color.Lerp(barColor, Color.red, flash);
    }

    private void StoveCounter_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        isWarning = stoveCounter.IsFried() && e.progressNormalized >= BURN_SHOW_PROGRESS;
        warningIcon.SetActive(isWarning);
        if (!isWarning)
        {
            barImage.color = barColor;
        }
    }
}
