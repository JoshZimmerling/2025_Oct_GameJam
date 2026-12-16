using System.Collections;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] public PlayerInventory inventory;
    [SerializeField] GameObject textbox;
    private Coroutine currentTextBoxCoroutine;

    private PlayerUIHandler uiHandler;

    public int maxHealth = 100;
    public int currentHealth;
    private bool isPoisoned = false;
    Coroutine poisonCoroutine;
    public AudioClip damageSound;

    [SerializeField] GameObject healthbar;
    public bool isDead = false;
    [SerializeField] GameObject youDiedCanvas;

    private float healthBarStartingXScale;
    private float healthBarStartingXPos;

    public bool hasEnteredGarageScene = false;
    public bool loadedSaveFile = false;

    void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        uiHandler = GameObject.Find("Player Canvas").GetComponent<PlayerUIHandler>();

        inventory = gameObject.GetComponent<PlayerInventory>();
        textbox.SetActive(false);

        currentHealth = maxHealth;
        healthBarStartingXPos = healthbar.transform.localPosition.x;
        healthBarStartingXScale = healthbar.transform.localScale.x;
    }

    public void ChangeHealth(int amount)
    {
        if (isDead) return;

        currentHealth += amount;
        if (amount < 0)
        {
            AudioSource.PlayClipAtPoint(damageSound, transform.position);
        }
        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else if(currentHealth <= 0 && !isDead)
        {
            PlayerDies();
        }

        StartCoroutine(Flash(amount < 0 ? Color.red : Color.green));
        ScaleHealthBar();
        uiHandler.SetHealth(currentHealth);
    }

    public void Poison(int damage, int duration)
    {
        if (isPoisoned)
        {
            StopCoroutine(poisonCoroutine);
        }
        poisonCoroutine = StartCoroutine(PoisonDamage(damage, duration));
    }

    public void SetFullHealth()
    {
        ChangeHealth(maxHealth);
    }

    public void PlayerDies()
    {
        isDead = true;
        currentHealth = 0;
        Instantiate(youDiedCanvas);
        gameObject.GetComponent<PlayerMovement>().DisableMovement();
        gameObject.GetComponentInChildren<Wand>().DisableSpells();
    }

    public void PlayerRespawns()
    {
        isDead = false;
        if (isPoisoned)
            StopCoroutine(poisonCoroutine);
        isPoisoned = false;
        SetFullHealth();
        gameObject.GetComponent<PlayerMovement>().EnableMovement();
        gameObject.GetComponentInChildren<Wand>().EnableSpells();

        DisplayText("Ouch..", 2);
    }

    public void DisplayText(string text, float duration)
    {
        ClearText();
        currentTextBoxCoroutine = StartCoroutine(TextDisplayLogic(text, duration));
    }

    public void ClearText()
    {
        if (currentTextBoxCoroutine != null)
        {
            StopCoroutine(currentTextBoxCoroutine);
            textbox.SetActive(false);
        }
    }

    private IEnumerator TextDisplayLogic(string text, float duration)
    {
        textbox.SetActive(true);
        textbox.GetComponentInChildren<TextMeshPro>().text = text;
        yield return new WaitForSeconds(duration);
        textbox.SetActive(false);
    }

    private void ScaleHealthBar()
    {
        float healthPercentage = (float)currentHealth / (float)maxHealth;
        float newXScale = healthBarStartingXScale * healthPercentage;

        healthbar.transform.localScale = new Vector3(newXScale, healthbar.transform.localScale.y, healthbar.transform.localScale.z);
        healthbar.transform.localPosition = new Vector3(healthBarStartingXPos - (healthBarStartingXScale - newXScale) * 1 / 2, healthbar.transform.localPosition.y, healthbar.transform.localPosition.z);
    }

    private IEnumerator Flash(Color color)
    {
        transform.Find("PlayerSprite").GetComponent<SpriteRenderer>().color = color;
        yield return new WaitForSeconds(0.1f);
        transform.Find("PlayerSprite").GetComponent<SpriteRenderer>().color = isPoisoned ? Color.purple : Color.white;
    }

    private IEnumerator PoisonDamage(int damage, int duration)
    {
        isPoisoned = true;
        while (duration > 0)
        {
            yield return new WaitForSeconds(1.0f);
            ChangeHealth(-1 * damage);
            duration--;
        }
        isPoisoned = false;
    }
}
