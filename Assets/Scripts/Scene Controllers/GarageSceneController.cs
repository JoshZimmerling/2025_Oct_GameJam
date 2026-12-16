using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GarageSceneController : MonoBehaviour
{
    [SerializeField] PolygonCollider2D doorToOutsideCollider;
    [SerializeField] PolygonCollider2D doorToInsideCollider;
    [SerializeField] PolygonCollider2D bedCollider;
    [SerializeField] PolygonCollider2D enemyBookCollider;
    [SerializeField] PolygonCollider2D inventoryCollider;
    [SerializeField] PolygonCollider2D craftingCollider;
    [SerializeField] EnemyBookUIHandler enemyBookUI;
    [SerializeField] InventoryUIHandler inventoryUI;
    [SerializeField] CraftablesUIHandler craftingUI;

    [SerializeField] GameObject mosquitoTrophyBoard;
    [SerializeField] GameObject deerTrophyBoard;
    [SerializeField] GameObject alligatorTrophyBoard;

    private GameObject player;
    private Player playerScript;
    private PolygonCollider2D playerCollider;
    private PlayerUIHandler uiHandler;

    private static bool hasPlayerSlept;
    private static bool isFirstLoad = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        playerScript = player.GetComponent<Player>();
        playerCollider = player.transform.Find("Hitbox Collider").gameObject.GetComponent<PolygonCollider2D>();
        uiHandler = GameObject.Find("Player Canvas").GetComponent<PlayerUIHandler>();

        if (playerScript.loadedSaveFile && isFirstLoad) //Spawn near bed
        {
            player.transform.position = GameObject.Find("Bed").transform.position + new Vector3(2.5f, .25f, -1f);
            hasPlayerSlept = true;
        }
        else if (!playerScript.hasEnteredGarageScene) //Spawn near door to house
        {
            player.transform.position = new Vector3(-6.4f, -2f, -1f);
            hasPlayerSlept = true;
        }
        else if (playerScript.isDead) //Spawn near bed
        {
            player.transform.position = GameObject.Find("Bed").transform.position + new Vector3(2.5f, .25f, -1f);
            hasPlayerSlept = true;
            playerScript.PlayerRespawns();
        }
        else //Spawn near door to outside
        {
            player.transform.position = new Vector3(6.4f, 0, -1f);
            hasPlayerSlept = false;
        }
        isFirstLoad = false;
        playerScript.hasEnteredGarageScene = true;

        if (!hasPlayerSlept)
            uiHandler.SetTimeDialRotation(1);
        else
            uiHandler.SetTimeDialRotation(0);

        if (Save.myGlobalSaveData.bossesDefeated >= 1)
            mosquitoTrophyBoard.SetActive(true);
        if (Save.myGlobalSaveData.bossesDefeated >= 2)
            deerTrophyBoard.SetActive(true);
        if (Save.myGlobalSaveData.bossesDefeated >= 3)
            alligatorTrophyBoard.SetActive(true);

        enemyBookUI.playerScript = playerScript;
        inventoryUI.playerScript = playerScript;
        craftingUI.playerScript = playerScript;

        GameObject.Find("Camera").GetComponent<CameraScript>().UpdateCameraZoom(5);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (playerCollider.IsTouching(doorToOutsideCollider))
            {
                if (hasPlayerSlept)
                {
                    SceneManager.LoadScene("OutsideScene");
                }
                else
                {
                    playerScript.DisplayText("I'm too sleepy", 2f);
                }
            }
            else if (playerCollider.IsTouching(doorToInsideCollider))
            {
                if (player.GetComponent<Player>().inventory.GetFish(Constants.FishType.FISH_FISH) > 0)
                {
                    SceneManager.LoadScene("WifeScene");
                }
                else
                {
                    playerScript.DisplayText("I can't go back without dinner", 2f);
                }
            }
            else if (playerCollider.IsTouching(bedCollider)){
                Save.SaveMyData();
                if (hasPlayerSlept)
                {
                    playerScript.DisplayText("Not really feeling a nap rn", 2f);
                }
                else
                {
                    hasPlayerSlept = true;
                    playerScript.DisplayText("zzzzzzzzzz", 2f);
                    playerScript.SetFullHealth();
                    uiHandler.SetTimeDialRotation(0);
                    uiHandler.SetDayText(Save.myGlobalSaveData.daysCompleted + 1);
                }
            }
            else if (playerCollider.IsTouching(enemyBookCollider))
            {
                enemyBookUI.OpenEnemyBookMenu();
            }
            else if (playerCollider.IsTouching(inventoryCollider))
            {
                inventoryUI.OpenInventoryMenu();
            }
            else if (playerCollider.IsTouching(craftingCollider))
            {
                craftingUI.OpenCraftingMenu();
            }
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            enemyBookUI.CloseEnemyBookMenu();
            inventoryUI.CloseInventoryMenu();
            craftingUI.CloseCraftingMenu();
        }
    }
}
