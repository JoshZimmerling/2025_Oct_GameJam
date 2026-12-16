using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Constants;

public class PlayerInventory : MonoBehaviour
{
    public static void SetupStartingInventory()
    {
        Save.myGlobalSaveData.countOfFish = Enum.GetValues(typeof(FishType)).Cast<FishType>().ToDictionary(fish => fish, fish => 0);
        //Save.myGlobalSaveData.countOfFish = Enum.GetValues(typeof(FishType)).Cast<FishType>().ToDictionary(fish => fish, fish => 50);
        Save.myGlobalSaveData.typesOfFishSeen = new List<FishType>();
        Save.myGlobalSaveData.craftedItems = new List<CraftableItem>();
        Save.myGlobalSaveData.equippedItems = new List<CraftableItem>
        {
            new FishingRodHandle("Starting Handle", "Your every day handle; nothing special..\n\nFishing Time: 1.5s\nQTE Size: 10%\nQTE Range: 60%-80%", new Dictionary<FishType, int>(), ItemType.FISHING_ROD_HANDLE, "handle_starting", 1.5f, .1f, .6f, .8f),
            new FishingRodShaft("Starting Shaft", "Your every day shaft; nothing special..\n\nFish Type: ALL\nChance to Multiply: 0%\nMutiplier Amount: N/A", new Dictionary<FishType, int>(), ItemType.FISHING_ROD_SHAFT, "shaft_starting", new List<FishType>(), 0, 1),
            new FishingRodLine("10m Fishing Line", "Your every day fishing line; nothing special..\n\nFishing Depth: 10m", new Dictionary<FishType, int> (), ItemType.FISHING_ROD_LINE, "line_10m", FishingDepth.D_10_METERS),
            new FishingRodBait("Starting Fishing Bait", "Your every day fishing bait; nothing special..\n\nFish Type: NONE\nFind Chance Increase: 0x", new Dictionary<FishType, int>(), ItemType.FISHING_ROD_BAIT, "bait_starter", new List<FishType>(), 1f),
            new WandItem("Starting Wand", "Your every day wand; nothing special..\n\nDMG MOD: 1x\nSIZE MOD: 1x\nRANGE MOD: 1x\nCD MOD: 1x", new Dictionary<FishType, int>(), ItemType.WAND, "wand_base", 1f, 1f, 1f, 1f),
            new SpellItem("Fireball Spell", "Shoot a ball of fire towards your target, dealing large damage from a distance.\n\nDMG: 4\nRANGE: LONG\nCOOLDOWN: 1.5s\nPIERCING: NO", new Dictionary<FishType, int>(), ItemType.PRIMARY_ACTIVE_SPELL, "spell_primary_fireball", "FireballSpell"),
            new SpellItem("Snowball Spell", "Roll a large snowball towards your cursor, slowing and knocking back any enemies hit.\n\nDMG: 0\nRANGE: LONG\nCOOLDOWN: 10s\nPIERCING: YES", new Dictionary<FishType, int>(), ItemType.SECONDARY_ACTIVE_SPELL, "spell_secondary_snowball", "SnowballSpell"),
            new SpellItem("Spell of Swiftness", "Occasionally grants a small burst of movement speed.\n\nSPEED: +25%\nDURATION: 5s\nCOOLDOWN: 15s", new Dictionary<FishType, int>(), ItemType.PASSIVE_SPELL, "spell_passive_speed", "SpeedSpell"),
            //new FishingRodHandle("Test Handle", "You should not have found this...\n\nFishing Time: 0.2s\nQTE Size: 100%\nQTE Range: 0%-100%", new Dictionary<FishType, int>(), ItemType.FISHING_ROD_HANDLE, null, .2f, 1f, .5f, .5f),
            //new FishingRodShaft("Test Shaft", "You should not have found this...\n\nFish Type: ALL\nChance to Multiply: 50%\nMutiplier Amount: 5x", new Dictionary<FishType, int>(), ItemType.FISHING_ROD_SHAFT, null, new List<FishType> { FishType.WOOD_FISH, FishType.STONE_FISH, FishType.BRONZE_FISH, FishType.IRON_FISH, FishType.SILVER_FISH, FishType.GOLD_FISH, FishType.DIAMOND_FISH, FishType.SAPPHIRE_FISH, FishType.EMERALD_FISH, FishType.RUBY_FISH, FishType.STRING_FISH}, 50, 5),
            //new FishingRodLine("Test Fishing Line", "You should not have found this...\n\nFishing Depth: 10m", new Dictionary<FishType, int> (), ItemType.FISHING_ROD_LINE, null, FishingDepth.D_10_METERS),
            //new FishingRodBait("Test Fishing Bait", "You should not have found this...\n\nFish Type: SAPPHIRE\nFind Chance Increase: 10x", new Dictionary<FishType, int>(), ItemType.FISHING_ROD_BAIT, null, new List<FishType> { FishType.SAPPHIRE_FISH }, 10f),
        };
    }

    public void AddFish(FishType fish, int countToAdd)
    {
        Save.myGlobalSaveData.countOfFish[fish] += countToAdd;
        if (!Save.myGlobalSaveData.typesOfFishSeen.Contains(fish))
        {
            Save.myGlobalSaveData.typesOfFishSeen.Add(fish);
        }
    }

    public bool SpendFish(Dictionary<FishType, int> fishSpent)
    {
        //Check if we have each available resource, if not return false
        foreach (KeyValuePair<FishType, int> fish in fishSpent)
        {
            if (Save.myGlobalSaveData.countOfFish[fish.Key] < fish.Value)
            {
                return false;
            }
        }
        //If we have enough of each type of fish, now we can subtract those
        foreach (KeyValuePair<FishType, int> fish in fishSpent)
        {
            Save.myGlobalSaveData.countOfFish[fish.Key] -= fish.Value;
        }
        return true;
    }

    public int GetFish(FishType fish)
    {
        return Save.myGlobalSaveData.countOfFish[fish];
    }

    public Dictionary<FishType, int> GetInventoryFishCount()
    {
        return Save.myGlobalSaveData.countOfFish;
    }

    public bool HasSeenFish(FishType fish)
    {
        if (Save.myGlobalSaveData.typesOfFishSeen.Contains(fish))
        {
            return true;
        }
        return false;
    }

    public void AddCraftedItem(CraftableItem item)
    {
        Save.myGlobalSaveData.craftedItems.Add(item);
    }

    public List<CraftableItem> GetAllCraftedItems()
    {
        return Save.myGlobalSaveData.craftedItems;
    }

    public void EquipItem(CraftableItem item)
    {
        CraftableItem equippedItem = GetEquippedItemByItemType(item.itemType);
        if (equippedItem != null)
        {
            UnequipItem(equippedItem);
        }
        Save.myGlobalSaveData.equippedItems.Add(item);
        Save.myGlobalSaveData.craftedItems.Remove(item);

        switch(item.itemType)
        {
            case (ItemType.WAND):
                GetComponentInChildren<Wand>().UpdateWandStats();
                break;
            case (ItemType.PRIMARY_ACTIVE_SPELL):
                GetComponentInChildren<Wand>().ResetEquippedSpells();
                break;
            case (ItemType.SECONDARY_ACTIVE_SPELL):
                GetComponentInChildren<Wand>().ResetEquippedSpells();
                break;
            case (ItemType.PASSIVE_SPELL):
                GetComponentInChildren<Wand>().ResetEquippedSpells();
                break;
        }
    }

    public void UnequipItem(CraftableItem item)
    {
        Save.myGlobalSaveData.equippedItems.Remove(item);
        Save.myGlobalSaveData.craftedItems.Add(item);
    }

    public List<CraftableItem> GetAllEquippedItems()
    {
        return Save.myGlobalSaveData.equippedItems;
    }

    public CraftableItem GetEquippedItemByItemType(ItemType itemType)
    {
        foreach (CraftableItem item in Save.myGlobalSaveData.equippedItems)
        {
            if(item.itemType == itemType)
            {
                return item;
            }
        }
        return null;
    }

    public bool PlayerOwnsItem(CraftableItem item)
    {
        foreach (CraftableItem craftedItem in Save.myGlobalSaveData.craftedItems)
            if (craftedItem.itemName == item.itemName)
                return true;
        foreach (CraftableItem equippedItem in Save.myGlobalSaveData.equippedItems)
            if (equippedItem.itemName == item.itemName)
                return true;
        return false;
    }

    public bool PlayerHasItemEquipped(CraftableItem item)
    {
        foreach (CraftableItem equippedItem in Save.myGlobalSaveData.equippedItems)
            if (equippedItem.itemName == item.itemName)
                return true;
        return false;
    }

    public static string GetInventoryString()
    {
        String fishPrintStatement = "Current Fish: | ";
        String craftedItemsPrintStatement = "Crafted Items: | ";
        String equippedItemsPrintStatement = "Equipped Items: | ";
        foreach (var entry in Save.myGlobalSaveData.countOfFish)
        {
            fishPrintStatement += entry.Key + ": " + entry.Value + " | ";
        }
        foreach (var entry in Save.myGlobalSaveData.craftedItems)
        {
            craftedItemsPrintStatement += entry.itemName + " | ";
        }
        foreach (var entry in Save.myGlobalSaveData.equippedItems)
        {
            equippedItemsPrintStatement += entry.itemName + " | ";
        }
        return fishPrintStatement + "\n" + craftedItemsPrintStatement + "\n" + equippedItemsPrintStatement + "\n";
    }
}
