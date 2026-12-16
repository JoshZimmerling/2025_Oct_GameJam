using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static Constants;

public class EnemyBookUIHandler : MonoBehaviour
{
    public Player playerScript;
    [SerializeField] List<EnemyInfo> enemyInfos = new List<EnemyInfo>();

    private int currentLeftPageNum = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Find("Close Menu Button").GetComponent<Button>().onClick.AddListener(CloseEnemyBookMenu);
        transform.Find("Prev Page Button").GetComponent<Button>().onClick.AddListener(() => ChangePage(-2));
        transform.Find("Next Page Button").GetComponent<Button>().onClick.AddListener(() => ChangePage(2));
    }

    public void OpenEnemyBookMenu()
    {
        playerScript.gameObject.GetComponent<PlayerMovement>().DisableMovement();
        playerScript.gameObject.GetComponentInChildren<Wand>().DisableSpells();
        gameObject.SetActive(true);
        ChangePage(0);
    }

    public void CloseEnemyBookMenu()
    {
        playerScript.gameObject.GetComponent<PlayerMovement>().EnableMovement();
        playerScript.gameObject.GetComponentInChildren<Wand>().EnableSpells();
        gameObject.SetActive(false);
    }

    private void ChangePage (int pageNumsToChange)
    {
        currentLeftPageNum += pageNumsToChange;
        if (currentLeftPageNum < 0)
            currentLeftPageNum = 0;
        if (currentLeftPageNum >= enemyInfos.Count)
            currentLeftPageNum = enemyInfos.Count - 1;

        SetupPage(transform.Find("Left Page"), currentLeftPageNum);
        if (currentLeftPageNum < enemyInfos.Count - 1)
            SetupPage(transform.Find("Right Page"), currentLeftPageNum + 1);
        else
            EmptyPage(transform.Find("Right Page"));
    }

    private void SetupPage(Transform page, int enemyNum)
    {
        EnemyInfo enemyInfo = enemyInfos[enemyNum];
        page.Find("Page Num").GetComponent<TMP_Text>().text = "" + (enemyNum + 1);
        page.Find("Enemy Info/Enemy Name").GetComponent<TMP_Text>().text = enemyInfo.enemyName;
        page.Find("Enemy Info/Enemy Image").GetComponent<Image>().sprite = enemyInfo.enemyImage;
        page.Find("Enemy Info/Enemy Image").GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f); //Ensures image is visible
        page.Find("Enemy Info/Enemy Health Text").GetComponent<TMP_Text>().text = "Health: " + enemyInfo.enemyHealth;
        page.Find("Enemy Info/Enemy Damage Text").GetComponent<TMP_Text>().text = "Damage: " + enemyInfo.enemyDamage;
        page.Find("Enemy Info/Enemy Description Text").GetComponent<TMP_Text>().text = enemyInfo.enemyDescription;
    }

    private void EmptyPage(Transform page)
    {
        page.Find("Page Num").GetComponent<TMP_Text>().text = "";
        page.Find("Enemy Info/Enemy Name").GetComponent<TMP_Text>().text = "";
        page.Find("Enemy Info/Enemy Image").GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f); //Makes the image fully transparent if nothing is showing
        page.Find("Enemy Info/Enemy Health Text").GetComponent<TMP_Text>().text = "";
        page.Find("Enemy Info/Enemy Damage Text").GetComponent<TMP_Text>().text = "";
        page.Find("Enemy Info/Enemy Description Text").GetComponent<TMP_Text>().text = "";
    }
}

[System.Serializable]
class EnemyInfo
{
    public string enemyName;
    public Sprite enemyImage;
    public string enemyHealth;
    public string enemyDamage;
    public string enemyDescription;

    public EnemyInfo(string name, Sprite image, string health, string damage, string description)
    {
        enemyName = name;
        enemyImage = image;
        enemyHealth = health;
        enemyDamage = damage;
        enemyDescription = description;
    }
}
