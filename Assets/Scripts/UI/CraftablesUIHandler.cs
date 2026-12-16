using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Constants;

public class CraftablesUIHandler : MonoBehaviour
{
    public Player playerScript;

    [SerializeField] GameObject craftingCategoryPrefab;
    [SerializeField] GameObject craftableItemPrefab;
    [SerializeField] GameObject resourceCountPrefab;
    [SerializeField] Transform categoriesListUI;
    [SerializeField] Transform craftablesListUI;
    [SerializeField] Transform resourceListUI;

    [SerializeField] GameObject categoryInfoPanel;
    [SerializeField] GameObject itemInfoPanel;
    [SerializeField] GameObject craftingResourcePrefab;
    [SerializeField] Transform craftingResourceListUI;
    [SerializeField] Button craftButton;

    private CraftableItem currentlySelectedItem = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Find("Close Menu Button").GetComponent<Button>().onClick.AddListener(CloseCraftingMenu);
        craftButton.onClick.AddListener(AttemptToCraft);

        SetupCraftingCategories();
    }

    public void OpenCraftingMenu()
    {
        playerScript.gameObject.GetComponent<PlayerMovement>().DisableMovement();
        playerScript.gameObject.GetComponentInChildren<Wand>().DisableSpells();
        itemInfoPanel.SetActive(false);
        categoryInfoPanel.SetActive(false);
        UpdateResourceCount();
        EmptyCraftablesList();
        TurnOffAllCategoryBackgrounds();
        gameObject.SetActive(true);
    }

    public void CloseCraftingMenu()
    {
        playerScript.gameObject.GetComponent<PlayerMovement>().EnableMovement();
        playerScript.gameObject.GetComponentInChildren<Wand>().EnableSpells();
        itemInfoPanel.SetActive(false);
        categoryInfoPanel.SetActive(false);
        EmptyCraftablesList();
        TurnOffAllCategoryBackgrounds();
        gameObject.SetActive(false);
    }

    private void EmptyCraftablesList()
    {
        foreach (Transform child in craftablesListUI)
        {
            Destroy(child.gameObject);
        }
    }

    private void SetupCraftingCategories()
    {
        categoryInfoPanel.SetActive(false);
        itemInfoPanel.SetActive(false);

        foreach (Constants.CraftingCategory category in Constants.AllCraftingCategories)
        {
            GameObject createdPrefab = Instantiate(craftingCategoryPrefab, categoriesListUI);
            createdPrefab.GetComponent<CraftingCategoryUI>().SetupCraftingCategory(category, this);
        }
    }

    public void SetupCraftablesForCategory(Constants.ItemType category)
    {
        EmptyCraftablesList();
        foreach (CraftableItem item in Constants.AllCraftableItems)
        {
            if (item.itemType == category)
            {
                GameObject createdPrefab = Instantiate(craftableItemPrefab, craftablesListUI);
                createdPrefab.GetComponent<CraftableItemUI>().SetupCraftableItem(item, this);
            }
        }
    }

    public void ShowCategoryDetailsInPanel(CraftingCategory category)
    {
        TurnOffAllCategoryBackgrounds();
        categoryInfoPanel.SetActive(true);
        itemInfoPanel.SetActive(false);
        categoryInfoPanel.transform.Find("Category Name").GetComponent<TextMeshProUGUI>().text = category.categoryName;
        categoryInfoPanel.transform.Find("Category Description").GetComponent<TextMeshProUGUI>().text = category.categoryDescription;
    }

    public void ShowItemDetailsInPanel(CraftableItem item)
    {
        TurnOffAllItemBackgrounds();
        
        itemInfoPanel.SetActive(true);
        categoryInfoPanel.SetActive(false);
        currentlySelectedItem = item;
        itemInfoPanel.transform.Find("Item Name").GetComponent<TextMeshProUGUI>().text = item.itemName;
        itemInfoPanel.transform.Find("Item Image").GetComponent<Image>().sprite = Resources.Load<Sprite>("Item Sprites/" + item.itemImageName);
        itemInfoPanel.transform.Find("Item Description").GetComponent<TextMeshProUGUI>().text = item.itemDescription;

        if (playerScript.inventory.PlayerOwnsItem(item))
        {
            itemInfoPanel.transform.Find("Sold Out Label").gameObject.SetActive(true);
        }
        else
        {
            itemInfoPanel.transform.Find("Sold Out Label").gameObject.SetActive(false);
        }

        UpdateCraftingCostCounts(item);
    }

    private void UpdateCraftingCostCounts(CraftableItem item)
    {
        foreach (Transform child in craftingResourceListUI)
        {
            Destroy(child.gameObject);
        }

        foreach (KeyValuePair<Constants.FishType, int> craftingResource in item.craftingCosts)
        {
            GameObject createdPrefab = Instantiate(craftingResourcePrefab, craftingResourceListUI);
            createdPrefab.transform.Find("Resource Image").GetComponent<Image>().sprite = playerScript.inventory.HasSeenFish(craftingResource.Key) ? Resources.Load<Sprite>("Fish Sprites/" + craftingResource.Key.ToString()) : Resources.Load<Sprite>("Fish Sprites/QUESTION_MARK");
            createdPrefab.transform.Find("Resource Count").GetComponent<TextMeshProUGUI>().text = playerScript.inventory.GetFish(craftingResource.Key) + "/" + craftingResource.Value;
            //Setting the text color
            if(playerScript.inventory.GetFish(craftingResource.Key) < craftingResource.Value)
            {
                createdPrefab.transform.Find("Resource Count").GetComponent<TextMeshProUGUI>().color = Color.red;
            }
            else
            {
                createdPrefab.transform.Find("Resource Count").GetComponent<TextMeshProUGUI>().color = Color.green;
            }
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

    private void TurnOffAllCategoryBackgrounds()
    {
        foreach (Transform category in categoriesListUI)
        {
            category.gameObject.GetComponent<CraftingCategoryUI>().TurnOffBackgroundColor();
        }
    }

    private void TurnOffAllItemBackgrounds()
    {
        foreach (Transform item in craftablesListUI)
        {
            item.gameObject.GetComponent<CraftableItemUI>().TurnOffBackgroundColor();
        }
    }

    private void AttemptToCraft()
    {
        PlayerInventory inventory = playerScript.inventory;

        if(inventory.SpendFish(currentlySelectedItem.craftingCosts) == true)
        {
            UpdateCraftingCostCounts(currentlySelectedItem);
            UpdateResourceCount();
            itemInfoPanel.transform.Find("Sold Out Label").gameObject.SetActive(true);
            inventory.AddCraftedItem(currentlySelectedItem);
            Save.SaveMyData();
        }
    }
}
