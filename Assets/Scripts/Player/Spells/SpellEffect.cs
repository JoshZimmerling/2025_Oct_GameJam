using UnityEngine;

public class SpellEffect : MonoBehaviour
{
    public float damage;
    public float slowPercentage;
    public float slowDuration;
    public float stunDuration;
    public bool doesPullTowardsPlayer;
    public bool isPassthrough;
    public float knockback;
    public AudioClip impactSound;

    [SerializeField] bool doesSpellRotate;
    [SerializeField] float rotationSpeed;

    private bool canHit = true;

    protected void FixedUpdate()
    {
        if (doesSpellRotate)
        {
            transform.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);
        }
    }

    protected void HitEnemy(Enemy enemy)
    {
        if (impactSound != null)
        {
            AudioSource.PlayClipAtPoint(impactSound, transform.position);
        }
        if (canHit)
        {
            canHit = isPassthrough ? true : false;
            if (damage > 0)
            {
                enemy.Damage(damage);
            }
            if (stunDuration > 0)
            {
                enemy.SetStunned(stunDuration);
            }
            if (slowPercentage > 0 && slowDuration > 0)
            {
                enemy.Slow(slowPercentage, slowDuration);
            }
            if (knockback > 0)
            {
                enemy.HitKnockback(knockback, transform.position);
            }
            if (doesPullTowardsPlayer)
            {
                enemy.Pull(6);
            }

            if (!isPassthrough)
            {
                Destroy(gameObject);
            }
        }

        if (!isPassthrough)
        {
            Destroy(gameObject);
        }
    }

    //Each extension class has its own setup method being called
    public virtual void Setup(Wand wand){}
}
