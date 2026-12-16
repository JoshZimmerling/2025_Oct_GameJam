using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartSceneController : MonoBehaviour
{
    Button newGameButton;
    Button loadGameButton;

    [SerializeField] GameObject playerPrefab;
    [SerializeField] GameObject playerUIPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        newGameButton = GameObject.Find("New Game Button").GetComponent<Button>();
        newGameButton.onClick.AddListener(() => StartGame(false));
        loadGameButton = GameObject.Find("Load Save Button").GetComponent<Button>();
        loadGameButton.onClick.AddListener(() => StartGame(true));
    }

    private void StartGame(bool loadSave)
    {
        //Load the save file (if new game overwrite it)
        bool loadedRealSave = false;
        if (loadSave)
            loadedRealSave = Save.LoadMyData();
        else
            Save.LoadNewData();

        //Spawn in player and player UI
        GameObject player = Instantiate(playerPrefab);
        player.name = "Player";
        GameObject playerUI = Instantiate(playerUIPrefab);
        playerUI.name = "Player Canvas";
        GameObject.Find("Camera").GetComponent<CameraScript>().PlayerSpawned(player);

        //Set the scene depending on if it is a new game or not
        if (loadedRealSave)
        {
            player.GetComponent<Player>().loadedSaveFile = true;
            SceneManager.LoadScene("GarageScene");
        }
        else
            SceneManager.LoadScene("WifeScene");
    }
}
