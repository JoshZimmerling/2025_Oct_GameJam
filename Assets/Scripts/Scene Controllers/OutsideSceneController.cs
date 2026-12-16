using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Constants;

public class OutsideSceneController : MonoBehaviour
{
    [SerializeField] PolygonCollider2D doorToGarageCollider;
    private GameObject player;
    private PolygonCollider2D playerCollider;
    private PlayerUIHandler uiHandler;

    private int currentDay;
    private float dayStartTime;
    [SerializeField] int fullDayTime = 180;
    private bool dayComplete = false;

    [SerializeField] Spawnzone treeSpawnZone;
    [SerializeField] Spawnzone waterSpawnZone;
    private float minTimeBetweenSpawns;
    private float maxTimeBetweenSpawns;
    private float spawnTimer;

    private bool isBossFightDay;
    private bool isBossDead;
    [SerializeField] List<GameObject> bossList;

    [SerializeField] GameObject nightOverlay;
    [SerializeField] Transform resourceListUI;
    [SerializeField] GameObject resourceCountPrefab;
    public bool resoureListShown = false;

    CameraScript cameraScript;

    void Start()
    {
        Random.InitState(Save.myGlobalSaveData.randomSeed);

        player = GameObject.Find("Player");
        playerCollider = player.transform.Find("Hitbox Collider").gameObject.GetComponent<PolygonCollider2D>();
        uiHandler = GameObject.Find("Player Canvas").GetComponent<PlayerUIHandler>();
        nightOverlay.SetActive(false);

        currentDay = Save.myGlobalSaveData.daysCompleted + 1;
        dayStartTime = Time.time;

        player.transform.position = new Vector3(-6.4f, -2f, player.transform.position.z);

        cameraScript = GameObject.Find("Camera").GetComponent<CameraScript>();
        cameraScript.UpdateCameraZoom(7);

        minTimeBetweenSpawns = 5f - (currentDay * .2f);
        if (minTimeBetweenSpawns < 2f)
            minTimeBetweenSpawns = 2f;
        maxTimeBetweenSpawns = 8f - (currentDay * .2f);
        if (maxTimeBetweenSpawns < 4f)
            maxTimeBetweenSpawns = 4f;
        ResetSpawnTimer();

        CheckForBossFight();
        UpdateResourceCount();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && playerCollider.IsTouching(doorToGarageCollider) && isBossDead)
        {
            Save.myGlobalSaveData.daysCompleted++;
            Save.myGlobalSaveData.randomSeed = Random.Range(int.MinValue, int.MaxValue);
            Save.SaveMyData();
            SceneManager.LoadScene("GarageScene");
        }
    }

    private void FixedUpdate()
    {
        if (!dayComplete)
        {
            TimeUIUpdate();
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0 && !isBossFightDay)
        {
            if(Random.Range(0f,1f) <= 0.5f)
            {
                treeSpawnZone.spawnEnemy();
            }
            else
            {
                waterSpawnZone.spawnEnemy();
            }
            ResetSpawnTimer();
        }
    }

    public void UpdateResourceCount()
    {
        foreach (Transform child in resourceListUI)
        {
            Destroy(child.gameObject);
        }

        foreach (KeyValuePair<FishType, int> fish in player.GetComponent<Player>().inventory.GetInventoryFishCount())
        {
            GameObject createdPrefab = Instantiate(resourceCountPrefab, resourceListUI);
            createdPrefab.GetComponentInChildren<Image>().sprite = player.GetComponent<Player>().inventory.HasSeenFish(fish.Key) ? Resources.Load<Sprite>("Fish Sprites/" + fish.Key.ToString()) : Resources.Load<Sprite>("Fish Sprites/QUESTION_MARK");
            createdPrefab.GetComponentInChildren<TextMeshProUGUI>().text = " " + fish.Value.ToString();
        }
    }

    private void TimeUIUpdate()
    {
        float currentTime = Time.time - dayStartTime;
        float percentageCompleted = currentTime / (float)fullDayTime;

        //Set UI for currentTime
        uiHandler.SetTimeDialRotation(percentageCompleted);

        if (percentageCompleted >= 0.6f)
        {
            nightOverlay.SetActive(true);
            nightOverlay.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, (percentageCompleted - .6f) * 2f);
        }
        if (percentageCompleted >= 1)
        {
            dayComplete = true;
            Fishing.CancelCurrentFishing();
        }
    }

    public bool IsDayComplete()
    {
        return dayComplete;
    }

    private void ResetSpawnTimer()
    {
        float rand1 = Random.Range(minTimeBetweenSpawns/2f, maxTimeBetweenSpawns / 2f);
        float rand2 = Random.Range(minTimeBetweenSpawns/2f, maxTimeBetweenSpawns / 2f);
        spawnTimer = rand1+rand2;
    }

    private void CheckForBossFight()
    {
        isBossFightDay = false;
        isBossDead = true;
        switch (Save.myGlobalSaveData.bossesDefeated)
        {
            //FIRST BOSS
            //Cannot show up on or before day 5
            //Ramping percentage chance of spawning on days 6-9 (20%, 40%, 60%, 80%)
            //Guarenteed to have spawned by day 10
            case 0:
                if (currentDay > 5 && currentDay <= 9)
                {
                    float randomNumber = Random.Range(0, 100 / (currentDay - 5));
                    if (randomNumber <= 20)
                    {
                        isBossFightDay = true;
                    }
                }
                else if (currentDay >= 9)
                {
                    isBossFightDay = true;
                }
                break;
            //SECOND BOSS
            //Cannot show up on or before day 11
            //Ramping percentage chance of spawning on days 12-15 (20%, 40%, 60%, 80%)
            //Guarenteed to have spawned by day 16
            case 1:
                if (currentDay > 11 && currentDay <= 15)
                {
                    float randomNumber = Random.Range(0, 100 / (currentDay - 11));
                    if (randomNumber <= 20)
                    {
                        isBossFightDay = true;
                    }
                }
                else if (currentDay >= 16)
                {
                    isBossFightDay = true;
                }
                break;
            //THIRD BOSS
            //Cannot show up on or before day 17
            //Ramping percentage chance of spawning on days 18-21 (20%, 40%, 60%, 80%)
            //Guarenteed to have spawned by day 22
            case 2:
                if (currentDay > 17 && currentDay <= 21)
                {
                    float randomNumber = Random.Range(0, 100 / (currentDay - 17));
                    if (randomNumber <= 20)
                    {
                        isBossFightDay = true;
                    }
                }
                else if (currentDay >= 22)
                {
                    isBossFightDay = true;
                }
                break;
        }
        if (isBossFightDay)
        {
            isBossDead = false;
            StartCoroutine(StartBossFight());
        }
    }

    IEnumerator StartBossFight()
    {
        yield return new WaitForSeconds(5);
        GameObject boss = null;
        switch (Save.myGlobalSaveData.bossesDefeated)
        {
            case 0:
                boss = Instantiate(bossList[0], GameObject.Find("EnemiesList").transform);
                break;
            case 1:
                boss = Instantiate(bossList[1], GameObject.Find("EnemiesList").transform);
                break;
            case 2:
                boss = Instantiate(bossList[2], GameObject.Find("EnemiesList").transform);
                break;
        }
        boss.transform.position = GameObject.Find("BossSpawnPosition").transform.position;
    }

    public bool IsBossDay()
    {
        return isBossFightDay;
    }

    public void BossKilled()
    {
        player.GetComponent<Player>().inventory.AddFish(Constants.FishType.STRING_FISH, 1);
        isBossDead = true;
        Save.myGlobalSaveData.bossesDefeated++;
    }
}
