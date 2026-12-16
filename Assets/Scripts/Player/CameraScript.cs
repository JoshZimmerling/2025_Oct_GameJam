using UnityEngine;

public class CameraScript : MonoBehaviour
{
    private float cameraZoom;
    private Transform myTransform;
    private Transform player;

    private bool playerSpawned;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        myTransform = gameObject.GetComponent<Transform>();

        cameraZoom = 5;
        UpdateCameraZoom(cameraZoom);
    }

    void Update()
    {
        if (playerSpawned)
        {
            myTransform.position = new Vector3(player.position.x, player.position.y, -10);
        }
    }

    public void PlayerSpawned(GameObject player)
    {
        this.player = player.transform;
        playerSpawned = true;
    }

    public void UpdateCameraZoom(float zoom)
    {
        cameraZoom = zoom;
        gameObject.GetComponent<Camera>().orthographicSize = cameraZoom;
    }

    public float GetCameraZoom()
    {
        return cameraZoom;
    }
}
