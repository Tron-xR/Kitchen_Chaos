using System;
using System.Collections.Generic;
using UnityEngine;

public class PlateCompleteVisual : MonoBehaviour
{
    [Serializable]
    public struct KitchenObjectSO_GameObject
    {
        public KitchenObjectSO kitchenObjectSO;
        public GameObject gameObject;
    }

    [SerializeField] private PlateKitchenObject plateKitchenObject;
    [SerializeField] private List<KitchenObjectSO_GameObject> kitchenObjectSOGameObjectList;

    private void Start()
    {
        plateKitchenObject.OnIngredientAdded += (sender, e) => UpdateVisual();
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        foreach (KitchenObjectSO_GameObject entry in kitchenObjectSOGameObjectList)
        {
            entry.gameObject.SetActive(plateKitchenObject.GetKitchenObjectSOList().Contains(entry.kitchenObjectSO));
        }
    }
}
