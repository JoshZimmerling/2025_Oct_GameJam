using System.Collections;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class Enemy : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    private Color originalColor = Color.white;
    private Color damageColor = Color.red;
    private Color slowedColor = new Color(150f/255f, 200f/255f, 250f/255f);
    private Color stunnedColor = new Color(225f/255f, 175f/255f, 255f/255f);

    public float startingHealth = 10;
    private float currentHealth;
    public float moveSpeed = 2f;
    public AudioClip deathSound;
    private bool canMove = true;
    private bool slowed = false;
    private bool stunned = false;
    private bool beingKnockedback = false;
    private Vector2 knockbackSource;
    private float knockbackAmount;
    private bool beingPulled = false;
    private float pullSpeed;
    private Coroutine slowCoroutine;
    private Coroutine stunCoroutine;
    private Coroutine knockbackCoroutine;

    private Rigidbody2D rb;

    private Player player;

    public GameObject healthbar;

    private float healthBarStartingXScale;
    private float healthBarStartingXPos;

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        currentHealth = startingHealth;
        healthBarStartingXPos = healthbar.transform.localPosition.x;
        healthBarStartingXScale = healthbar.transform.localScale.x;

        //Allows the enemies to ignore the outdoor boundaries (this is handled in unitys settings now but keeping it around as reminder) ||| Edit -> Project Settings -> Physics 2D -> Layer Collision Matrix
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("OutdoorBoundary"), true);
    }

    private void Update()
    {
        if (beingPulled)
        {
            if (DistanceToPlayer() > 0.25f)
            {
                MoveTowardsPlayer(pullSpeed);
            }
            else 
            {
                beingPulled = false;
            }
        }
        if (beingKnockedback) 
        {
            Vector2 knockbackDirection = ((Vector2)transform.position - knockbackSource).normalized;
            rb.MovePosition(rb.position + knockbackDirection * 7f * Time.fixedDeltaTime);
        }
    }

    public void Damage(float damage)
    {
        StartCoroutine(Flash());
        currentHealth -= damage;

        ScaleHealthBar();
        
        if (currentHealth <= 0)
        {
            if (gameObject.GetComponent<Boss>() != null)
            {
                gameObject.GetComponent<Boss>().OnDeath();
            }

            if (deathSound != null)
            {
                AudioSource.PlayClipAtPoint(deathSound, transform.position);
            }
            Destroy(gameObject);
        }
    }

    public void Slow(float percentSlow, float slowLength)
    {
        if(slowed)
        {
            StopCoroutine(slowCoroutine);
            moveSpeed /= (100f - percentSlow) / 100f;
        }
        slowCoroutine = StartCoroutine(SlowMovespeed(percentSlow, slowLength));
    }

    public void HitKnockback(float value, Vector2 source)
    {
        if (beingKnockedback)
        {
            StopCoroutine(knockbackCoroutine);
        }
        knockbackCoroutine = StartCoroutine(Knockback(value, source));
    }

    public bool GetCanMove()
    {
        return canMove;
    }

    public void SetCanMove(bool move)
    {
        canMove = move;
    }

    public bool GetStunned()
    {
        return stunned;
    }

    public void SetStunned(float duration)
    {
        if (stunned)
        {
            StopCoroutine(stunCoroutine);
        }
        stunCoroutine = StartCoroutine(Stunned(duration));
    }

    public void Pull(float speed)
    {
        pullSpeed = speed;
        beingPulled = true;
    }

    public Player GetPlayer()
    {
        return player;
    }

    public void MoveTowardsPlayer(float speed)
    {
        Move(((Vector2)player.transform.position - (Vector2)transform.position).normalized, speed);
    }

    public void Move(Vector2 dir, float speed)
    {
        if (dir.x > 0)
        {
            transform.rotation = new Quaternion(0, 0, 0, 0);
            transform.Find("Healthbar").localRotation = new Quaternion(0, 0, 0, 0);
        }
        else if (dir.x < 0)
        {
            transform.rotation = new Quaternion(0, 180, 0, 0);
            transform.Find("Healthbar").localRotation = new Quaternion(0, 180, 0, 0);
        }

        if (speed != 0)
        {
            rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
        }
    }

    public float DistanceToPlayer()
    {
        float distanceBetweenCenters = Vector2.Distance(player.transform.position, transform.position);
        float edgeDistance = distanceBetweenCenters - player.GetComponentInChildren<SpriteRenderer>().bounds.extents.y - gameObject.GetComponentInChildren<SpriteRenderer>().bounds.extents.x;

        return edgeDistance;
    }

    IEnumerator Flash()
    {
        spriteRenderer.color = damageColor;

        yield return new WaitForSeconds(0.15f);

        if (slowed)
            spriteRenderer.color = slowedColor;
        else if (stunned)
            spriteRenderer.color = stunnedColor;
        else
            spriteRenderer.color = originalColor;
    }

    IEnumerator SlowMovespeed(float slowPercentage, float slowLength)
    {
        slowed = true;
        moveSpeed *= (100f-slowPercentage) / 100f;
        spriteRenderer.color = slowedColor;

        yield return new WaitForSeconds(slowLength);

        slowed = false;
        moveSpeed /= (100f - slowPercentage) / 100f;
        spriteRenderer.color = stunned ? stunnedColor : originalColor;
    }

    IEnumerator Knockback(float knockbackAmount, Vector2 source)
    {
        canMove = false;
        knockbackSource = source;
        this.knockbackAmount = knockbackAmount;
        beingKnockedback = true;

        yield return new WaitForSeconds(0.15f);

        canMove = true;
        beingKnockedback = false;
    }

    IEnumerator Stunned(float duration)
    {
        stunned = true;
        spriteRenderer.color = stunnedColor;
        yield return new WaitForSeconds(duration);
        stunned = false;
        spriteRenderer.color = slowed ? slowedColor : originalColor;
    }

    private void ScaleHealthBar()
    {
        float healthPercentage = (float)currentHealth / (float) startingHealth;
        float newXScale = healthBarStartingXScale * healthPercentage;
        
        healthbar.transform.localScale = new Vector3(newXScale, healthbar.transform.localScale.y ,  healthbar.transform.localScale.z);
        healthbar.transform.localPosition = new Vector2(healthBarStartingXPos - (healthBarStartingXScale-newXScale) * 1/2, healthbar.transform.localPosition.y);
    }
}
