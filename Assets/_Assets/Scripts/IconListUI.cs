using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IconListUI : MonoBehaviour
{
    [SerializeField] private Transform iconTemplate;

    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);
    }

    public void SetKitchenObjectSOList(List<KitchenObjectSO> kitchenObjectSOList)
    {
        foreach (Transform child in transform)
        {
            if (child != iconTemplate)
            {
                Destroy(child.gameObject);
            }
        }

        foreach (KitchenObjectSO kitchenObjectSO in kitchenObjectSOList)
        {
            Transform iconTransform = Instantiate(iconTemplate, transform);
            iconTransform.gameObject.SetActive(true);
            iconTransform.Find("Image").GetComponent<Image>().sprite = kitchenObjectSO.sprite;
        }
    }
}
