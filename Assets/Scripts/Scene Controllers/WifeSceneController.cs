using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WifeSceneController : MonoBehaviour
{
    [SerializeField] PolygonCollider2D doorToGarageCollider;
    private GameObject player;
    private PolygonCollider2D playerCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        playerCollider = player.transform.Find("Hitbox Collider").gameObject.GetComponent<PolygonCollider2D>();

        player.transform.Find("Textbox").localRotation = new Quaternion(0, 180, 0, 0);
        player.transform.Find("Healthbar").localRotation = new Quaternion(0, 180, 0, 0);

        if (!player.GetComponent<Player>().hasEnteredGarageScene)
        {
            player.transform.position = new Vector3(-2.5f, 0, -1f);
            player.GetComponent<Player>().DisplayText("Yea yea yea....", 5);
            player.transform.rotation = new Quaternion(0, 180, 0, 0);
        }
        else
        {
            player.transform.position = new Vector3(8.3f, 0, 0);
            GameObject.Find("Controls Tip Text").SetActive(false);
            GameObject.Find("Wife/Text").GetComponent<TMP_Text>().text = "About time you showed back up. Finally, time to eat";
        }

        player.GetComponent<Player>().hasEnteredGarageScene = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame && playerCollider.IsTouching(doorToGarageCollider))
        {
            SceneManager.LoadScene("GarageScene");
        }
    }
}
