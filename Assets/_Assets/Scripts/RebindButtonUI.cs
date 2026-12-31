using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RebindButtonUI : MonoBehaviour
{
    [SerializeField] private GameInput.Binding binding;
    [SerializeField] private TextMeshProUGUI keyText;

    public void Initialize(GameObject pressToRebindKey)
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            pressToRebindKey.SetActive(true);
            GameInput.Instance.RebindBinding(binding, () => pressToRebindKey.SetActive(false));
        });
    }

    private void Start()
    {
        GameInput.Instance.OnBindingRebind += (sender, e) => UpdateVisual();
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        keyText.text = GameInput.Instance.GetBindingText(binding);
    }
}
