using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private AttackDetails attackDetails;
    
    private float launchAngle;
    private float speed;
    private float speedMultiplier;
    private float travelDistance;
    private float xStartPos;
    
    private Rigidbody2D rb;

    private bool isGravityOn;
    private bool hasHitGround;

    [SerializeField]
    private float gravity;
    [SerializeField]
    private float damageRadius;
    [SerializeField]
    private LayerMask whatIsGround;
    [SerializeField]
    private LayerMask whatIsDamageable;
    [SerializeField]
    private LayerMask whatIsPlayer;
    [SerializeField]
    private Transform damagePosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0.0f;
    }

    private void Start() 
    {
        xStartPos = transform.position.x;
        isGravityOn = false;
    }

    private void Update() {
        if(!hasHitGround)
        {

            attackDetails.position = transform.position;
     
            if(isGravityOn)
            {
                float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
    }

    private void FixedUpdate() 
    {
        if (!hasHitGround)
        {
            Collider2D damageHit = Physics2D.OverlapCircle(damagePosition.position, damageRadius, whatIsDamageable);
            Collider2D groundHit = Physics2D.OverlapCircle(damagePosition.position, damageRadius, whatIsGround);
            if(damageHit)
            {
            IDamageable damageable = damageHit.GetComponentInParent<IDamageable>();
            IKnockbackable knockbackable = damageHit.GetComponentInParent<IKnockbackable>();
                if(damageable != null && damageable.IsPlayer())
                {
                    damageable.Damage(attackDetails.damageAmount);
                    Destroy(gameObject);
                }
                if(knockbackable != null && knockbackable.IsPlayer())
                {
                    int knockbackDirection = Mathf.Sign(rb.velocity.x) == 1 ? 1 : -1;
                    knockbackable.Knockback(new Vector2(1f, 1f),10.0f,knockbackDirection);
                    Destroy(gameObject);
                }
            }
            if (groundHit)
            {
                hasHitGround = true;
                rb.gravityScale = 0.0f;
                rb.velocity = Vector2.zero;
                StartCoroutine(DestroyAfterDelay(1.0f));
            }

            if (Mathf.Abs(xStartPos - transform.position.x) >= travelDistance && !isGravityOn)
            {
                isGravityOn = true;
                rb.gravityScale = gravity;
            }
        }
        
    }
    private IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

 public void FireProjectile(float launchAngle, float speed, float speedMultiplier, float travelDistance, float damage, LayerMask whatIsDamageableGet, int facingDirection)
{
    this.launchAngle = launchAngle;
    this.speed = speed;
    this.speedMultiplier = speedMultiplier;
    this.travelDistance = travelDistance;
    attackDetails.damageAmount = damage;
    whatIsDamageable = whatIsDamageableGet;

    // Ensure rb is initialized
    if (rb == null)
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Calculate the random speed within the provided range
    float randomSpeed = Random.Range(speed - (speed * speedMultiplier), speed + (speed * speedMultiplier));

    // Convert launchAngle to radians and calculate direction vector
    float angleRad = launchAngle * Mathf.Deg2Rad;
    Vector2 launchDirection = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));

    // Adjust the direction based on the facing direction
    launchDirection.x *= facingDirection;

    // Set the velocity of the projectile
    rb.velocity = launchDirection * randomSpeed;
}

    private void OnDrawGizmos() {
        Gizmos.DrawWireSphere(damagePosition.position, damageRadius);
    }
}
