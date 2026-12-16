using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Constants;

public class InventoryUIHandler : MonoBehaviour
{
    public Player playerScript;

    [SerializeField] GameObject equippedItemPrefab;
    [SerializeField] GameObject inventoryItemPrefab;
    [SerializeField] GameObject resourceCountPrefab;
    [SerializeField] Transform equippedListUI;
    [SerializeField] Transform inventoryListUI;
    [SerializeField] Transform resourceListUI;

    [SerializeField] GameObject itemInfoPanel;

    private CraftableItem currentlySelectedItem = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Find("Close Menu Button").GetComponent<Button>().onClick.AddListener(CloseInventoryMenu);
        transform.Find("Details Panel/Item Details/Equip Button").GetComponent<Button>().onClick.AddListener(EquipItem);

        PopulateEquippedItemsList(null);
        OpenInventoryMenu();
    }

    public void OpenInventoryMenu()
    {
        playerScript.gameObject.GetComponent<PlayerMovement>().DisableMovement();
        playerScript.gameObject.GetComponentInChildren<Wand>().DisableSpells();
        itemInfoPanel.SetActive(false);
        UpdateResourceCount();
        PopulateInventoryItemsList();
        gameObject.SetActive(true);
    }

    public void CloseInventoryMenu()
    {
        playerScript.gameObject.GetComponent<PlayerMovement>().EnableMovement();
        playerScript.gameObject.GetComponentInChildren<Wand>().EnableSpells();
        itemInfoPanel.SetActive(false);
        gameObject.SetActive(false);
        TurnOffEquippedItemBackgrounds();
        TurnOffInventoryItemBackgrounds();
    }

    private void PopulateInventoryItemsList()
    {
        foreach (Transform child in inventoryListUI)
        {
            Destroy(child.gameObject);
        }

        PlayerInventory inventory = playerScript.GetComponent<PlayerInventory>();
        foreach (CraftableItem item in inventory.GetAllCraftedItems())
        {
            GameObject createdPrefab = Instantiate(inventoryItemPrefab, inventoryListUI);
            createdPrefab.GetComponent<InventoryItemUI>().SetupInventoryItem(item, this);
        }
    }

    private void PopulateEquippedItemsList(CraftableItem itemBeingEquipped)
    {
        foreach (Transform child in equippedListUI)
        {
            Destroy(child.gameObject);
        }

        PlayerInventory inventory = playerScript.GetComponent<PlayerInventory>();
        foreach (Constants.CraftingCategory category in Constants.AllCraftingCategories)
        {
            GameObject createdPrefab = Instantiate(equippedItemPrefab, equippedListUI);
            createdPrefab.transform.Find("Item Category Name").GetComponent<TextMeshProUGUI>().text = category.categoryName;
            createdPrefab.GetComponent<EquippedItemUI>().SetupEquippedItem(inventory.GetEquippedItemByItemType(category.correspondingItemType), this);
            if (inventory.GetEquippedItemByItemType(category.correspondingItemType) == itemBeingEquipped)
                createdPrefab.GetComponent<EquippedItemUI>().OnClicked();
        }
    }

    private void UpdateResourceCount()
    {
        foreach (Transform child in resourceListUI)
        {
            Destroy(child.gameObject);
        }

        foreach (KeyValuePair<FishType, int> fish in playerScript.inventory.GetInventoryFishCount())
        {
            GameObject createdPrefab = Instantiate(resourceCountPrefab, resourceListUI);
            createdPrefab.GetComponentInChildren<Image>().sprite = playerScript.inventory.HasSeenFish(fish.Key) ? Resources.Load<Sprite>("Fish Sprites/" + fish.Key.ToString()) : Resources.Load<Sprite>("Fish Sprites/QUESTION_MARK");
            createdPrefab.GetComponentInChildren<TextMeshProUGUI>().text = " " + fish.Value.ToString();
        }
    }

    public void ShowItemDetailsInPanel(CraftableItem item)
    {
        TurnOffInventoryItemBackgrounds();
        TurnOffEquippedItemBackgrounds();

        PlayerInventory inventory = playerScript.GetComponent<PlayerInventory>();
        currentlySelectedItem = item;
        itemInfoPanel.SetActive(true);
        itemInfoPanel.transform.Find("Item Name").GetComponent<TextMeshProUGUI>().text = item.itemName;
        itemInfoPanel.transform.Find("Item Category").GetComponent<TextMeshProUGUI>().text = "Category: " + GetCategoryNameByType(item.itemType);
        itemInfoPanel.transform.Find("Item Image").GetComponent<Image>().sprite = Resources.Load<Sprite>("Item Sprites/" + item.itemImageName);
        itemInfoPanel.transform.Find("Item Description").GetComponent<TextMeshProUGUI>().text = item.itemDescription;

        if (inventory.PlayerHasItemEquipped(item))
        {
            itemInfoPanel.transform.Find("Equipped Label").gameObject.SetActive(true);
        }
        else
        {
            itemInfoPanel.transform.Find("Equipped Label").gameObject.SetActive(false);
        }
    }

    private void TurnOffInventoryItemBackgrounds()
    {
        foreach (Transform item in inventoryListUI)
        {
            item.gameObject.GetComponent<InventoryItemUI>().TurnOffBackgroundColor();
        }
    }

    private void TurnOffEquippedItemBackgrounds()
    {
        foreach (Transform item in equippedListUI)
        {
            item.gameObject.GetComponent<EquippedItemUI>().TurnOffBackgroundColor();
        }
    }

    private void EquipItem()
    {
        playerScript.GetComponent<PlayerInventory>().EquipItem(currentlySelectedItem);
        itemInfoPanel.transform.Find("Equipped Label").gameObject.SetActive(true);
        PopulateEquippedItemsList(currentlySelectedItem);
        PopulateInventoryItemsList();
        Save.SaveMyData();

        if (currentlySelectedItem.itemType == ItemType.WAND)
        {
            playerScript.gameObject.GetComponentInChildren<Wand>().SetAllSpellCooldownsToZero();
        }
    }

    private string GetCategoryNameByType(ItemType itemType)
    {
        foreach (CraftingCategory category in AllCraftingCategories)
        {
            if (category.correspondingItemType == itemType)
                return category.categoryName;
        }
        return null;
    }
}
