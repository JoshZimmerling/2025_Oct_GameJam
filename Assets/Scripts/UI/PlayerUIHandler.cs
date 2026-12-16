using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerUIHandler : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI healthText;
    
    public List<Image> spellImages;
    public List<GameObject> spellCdProgressBars;

    private GameObject player;
    private Wand wand;

    private Transform timeDial;
    private TextMeshProUGUI dayText;

    private GameObject controls;
    private GameObject saveText;
    private Transform saveIcon;
    private bool rotateSaveIcon = false;
    
    void Awake()
    {
        player = GameObject.Find("Player");
        DontDestroyOnLoad(this.gameObject);

        timeDial = transform.Find("Day Info/Dial");
        dayText = transform.Find("Day Info/Day Text").GetComponent<TextMeshProUGUI>();
        SetTimeDialRotation(0);
        SetDayText(Save.myGlobalSaveData.daysCompleted + 1);

        controls = transform.Find("Controls").gameObject;
        saveText = transform.Find("SavingText").gameObject;
        saveIcon = saveText.transform.Find("SavingIcon");
        controls.SetActive(false);
        saveText.SetActive(false);
    }
    
    void Update()
    {
        SetSpellCd();

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            controls.SetActive(true);
        }
        else if (Keyboard.current.tabKey.wasReleasedThisFrame)
        {
            controls.SetActive(false);
        }

        if (rotateSaveIcon)
            saveIcon.Rotate(0, 0, 200f * Time.deltaTime);
    }

    public void SetHealth(int health)
    {
        healthText.text = health.ToString();
    }

    public void SetWand()
    {
        wand = player.GetComponentInChildren<Wand>();
    }

    public void SetSpellCd()
    {
        spellCdProgressBars[0].transform.localScale = wand.GetPrimaryActiveSpell().cooldownTimer == 0 ? new Vector3(1, 0, 1) : new Vector3(1, 1 - (wand.GetPrimaryActiveSpell().cooldownTimer / (wand.GetPrimaryActiveSpell().cooldown * wand.cooldownModifier)), 1);
        spellCdProgressBars[1].transform.localScale = wand.GetSecondaryActiveSpell().cooldownTimer == 0 ? new Vector3(1, 0, 1) : new Vector3(1, 1 - (wand.GetSecondaryActiveSpell().cooldownTimer / (wand.GetSecondaryActiveSpell().cooldown * wand.cooldownModifier)), 1);
        spellCdProgressBars[2].transform.localScale = wand.GetPassiveSpell().cooldownTimer == 0 ? new Vector3(1, 0, 1) : new Vector3(1, 1 - (wand.GetPassiveSpell().cooldownTimer / (wand.GetPassiveSpell().cooldown * wand.cooldownModifier)), 1);
    }

    public void UpdateSpellIcons()
    {
        spellImages[0].sprite = wand.GetPrimaryActiveSpell().UI_Image;
        spellImages[1].sprite = wand.GetSecondaryActiveSpell().UI_Image;
        spellImages[2].sprite = wand.GetPassiveSpell().UI_Image;
    }

    public void SetDayText(int day)
    {
        dayText.text = "Day " + day;
    }

    public void SetTimeDialRotation(float percentOfDayCompleted)
    {
        if (percentOfDayCompleted < 0)
            percentOfDayCompleted = 0;
        else if (percentOfDayCompleted > 1)
            percentOfDayCompleted = 1;
        timeDial.rotation = Quaternion.Euler(0, 0, 90 + (percentOfDayCompleted * -180));
    }

    public void ShowSaveText()
    {
        StopAllCoroutines();
        StartCoroutine(FlashSaveText());
    }

    private IEnumerator FlashSaveText()
    {
        saveText.SetActive(true);
        rotateSaveIcon = true;
        yield return new WaitForSeconds(1);
        saveText.SetActive(false);
        rotateSaveIcon = false;
    }
}
