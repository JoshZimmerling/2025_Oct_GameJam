using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;
using static Constants;

public class SaveData
{
    public int daysCompleted;
    public int bossesDefeated;
    public int randomSeed;
    public Dictionary<FishType, int> countOfFish;
    public List<FishType> typesOfFishSeen;
    public List<CraftableItem> craftedItems;
    public List<CraftableItem> equippedItems;

    public SaveData()
    {
        daysCompleted = 0;
        bossesDefeated = 0;
        randomSeed = Random.Range(int.MinValue, int.MaxValue);
    }

    [JsonConstructor]
    public SaveData(int daysCompleted, int bossesDefeated, int randomSeed, Dictionary<FishType, int> countOfFish, List<FishType> typesOfFishSeen, List<CraftableItem> craftedItems, List<CraftableItem> equippedItems)
    {
        this.daysCompleted = daysCompleted;
        this.bossesDefeated = bossesDefeated;
        this.randomSeed = randomSeed;
        this.countOfFish = countOfFish;
        this.typesOfFishSeen = typesOfFishSeen;
        this.craftedItems = craftedItems;
        this.equippedItems = equippedItems;
    }

    public void PrintSaveData()
    {
        Debug.Log("Days Completed: " + daysCompleted + "\n" + "Bosses Defeated: " + bossesDefeated + "\n" + "Inventory: " + PlayerInventory.GetInventoryString());
    }
}
