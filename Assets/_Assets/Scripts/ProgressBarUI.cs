using UnityEngine;
using UnityEngine.UI;
public class ProgressBarUI : MonoBehaviour
{
    [SerializeField] private GameObject hasProgressGameObject;
    [SerializeField] private Image barImage;

    private void Start()
    {
        if (hasProgressGameObject == null || !hasProgressGameObject.TryGetComponent(out IHasProgress hasProgress))
        {
            Debug.LogError(name + " needs a GameObject with a component that implements IHasProgress", this);
            return;
        }

        barImage.fillAmount = 0f;
        hasProgress.OnProgressChanged += HasProgress_OnProgressChanged;
        Hide();
    }

    private void HasProgress_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        barImage.fillAmount = e.progressNormalized;

        if (e.progressNormalized==0f || e.progressNormalized==1f)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {         gameObject.SetActive(false);
    }
}
