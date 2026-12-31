using System;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    public event EventHandler OnPlateSpawned;
    public event EventHandler OnPlateRemoved;

    [SerializeField] private KitchenObjectSO plateKitchenObjectSO;

    private const float SPAWN_PLATE_TIMER_MAX = 4f;
    private const int PLATES_SPAWNED_AMOUNT_MAX = 4;

    private float spawnPlateTimer;
    private int platesSpawnedAmount;

    private void Update()
    {
        if (!KitchenGameManager.Instance.IsGamePlaying() || platesSpawnedAmount >= PLATES_SPAWNED_AMOUNT_MAX)
        {
            return;
        }

        spawnPlateTimer += Time.deltaTime;
        if (spawnPlateTimer > SPAWN_PLATE_TIMER_MAX)
        {
            spawnPlateTimer = 0f;
            platesSpawnedAmount++;
            OnPlateSpawned?.Invoke(this, EventArgs.Empty);
        }
    }

    public override void Interact(Player player)
    {
        if (!player.HasKitchenObject() && platesSpawnedAmount > 0)
        {
            platesSpawnedAmount--;
            KitchenObjects.SpawnKitchenObject(plateKitchenObjectSO, player);
            OnPlateRemoved?.Invoke(this, EventArgs.Empty);
        }
    }
}
