using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class YouDiedCanvasHandler : MonoBehaviour
{
    Button restartDayButton;

    void Start()
    {
        restartDayButton = transform.Find("Restart Day Button").GetComponent<Button>();
        restartDayButton.onClick.AddListener(RestartDay);
    }

    private void RestartDay()
    {
        Save.LoadMyData(); //This resets any data from the day to the last saved data
        SceneManager.LoadScene("GarageScene"); //Handling the reset of the player stuff in the garage scene controller script
        Destroy(gameObject);
    }
}
