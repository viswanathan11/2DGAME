using UnityEngine;

/// <summary>
/// This class defines the behavior of the samurai enemy, including its movement, attack patterns, and health.
/// </summary>
public class samurai : MonoBehaviour
{
    /// <summary>
    /// The speed at which the samurai patrols.
    /// </summary>
    public float walkSpeed = 2f;

    /// <summary>
    /// The layer used to detect the ground for patrolling.
    /// </summary>
    public LayerMask detectlayer;

    private bool facingLeft = true;

    /// <summary>
    /// A reference to the player's transform.
    /// </summary>
    public Transform player;

    private bool playerinRange = false;

    /// <summary>
    /// The speed at which the samurai chases the player.
    /// </summary>
    public float chaseSpeed = 4f;

    /// <summary>
    /// The point from which the samurai detects the ground.
    /// </summary>
    public Transform detectPoint;

    /// <summary>
    /// The distance the samurai checks for ground.
    /// </summary>
    public float distance = 2.5f;

    /// <summary>
    /// The range at which the samurai can attack the player.
    /// </summary>
    public float attackRange = 2.5f;

    /// <summary>
    /// The animator component for the samurai.
    /// </summary>
    public Animator animator;

    /// <summary>
    /// The point from which the samurai's attacks originate.
    /// </summary>
    public Transform attackPoint;

    /// <summary>
    /// The radius of the samurai's attack.
    /// </summary>
    public float attackRadius = 2f;

    /// <summary>
    /// The layer containing objects the samurai can attack.
    /// </summary>
    public LayerMask AttackLayer;

    /// <summary>
    /// The maximum health of the samurai.
    /// </summary>
    public int maxHealth = 3;

    private bool toggleAttack = false;
    private bool isAttacking = false;

    void Update()
    {
        if (maxHealth <= 0)
        {
            Die();
        }
        if (player == null)
        {
            animator.SetBool("Playerdead", true);
            return;
        }

        playerinRange = Vector2.Distance(transform.position, player.position) <= attackRange;

        if (playerinRange && !isAttacking)
        {
            // Face the player
            if (transform.position.x < player.position.x)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                facingLeft = false;
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
                facingLeft = true;
            }

            // Attack or chase
            if (Vector2.Distance(transform.position, player.position) > attackRange)
            {
                animator.SetBool("Attack", false);
                animator.SetBool("Attack1", false);
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            }
            else
            {
                Debug.Log("Attack");
                toggleAttack = !toggleAttack;
                animator.SetBool("Attack", toggleAttack);
                animator.SetBool("Attack1", !toggleAttack);
                isAttacking = true;
                Invoke("ResetAttack", GetCurrentAnimationLength());
            }
        }
        else if (!playerinRange)
        {
            // Patrol
            animator.SetBool("Attack", false);
            animator.SetBool("Attack1", false);
            transform.Translate(Vector2.right * walkSpeed * Time.deltaTime);
            RaycastHit2D hit = Physics2D.Raycast(detectPoint.position, Vector2.down, distance, detectlayer);

            if (hit.collider == null)
            {
                if (facingLeft)
                {
                    transform.eulerAngles = new Vector3(0, 180, 0);
                    facingLeft = false;
                }
                else
                {
                    transform.eulerAngles = new Vector3(0, 0, 0);
                    facingLeft = true;
                }
            }
        }
    }

    private float GetCurrentAnimationLength()
    {
        return animator.GetCurrentAnimatorStateInfo(0).length;
    }

    private void ResetAttack()
    {
        isAttacking = false;
    }

    /// <summary>
    /// Triggers the samurai's attack, dealing damage to the player if in range.
    /// </summary>
    public void EnemyAttack()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, AttackLayer);
        if (collInfo && collInfo.GetComponent<player>() != null)
        {
            collInfo.GetComponent<player>().PlayerTakeDamage(1);
        }
    }

    /// <summary>
    /// Reduces the samurai's health by a specified amount.
    /// </summary>
    /// <param name="damage">The amount of damage to inflict.</param>
    public void EnemyTakeDamage(int damage)
    {
        Debug.Log("EnemyTakeDamage called with damage: " + damage);
        if (maxHealth <= 0)
        {
            return;
        }
        maxHealth -= damage;
        if (maxHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Destroys the samurai game object when its health reaches zero.
    /// </summary>
    public void Die()
    {
        Debug.Log("Enemy died");
        Destroy(this.gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (detectPoint == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(detectPoint.position, Vector2.down * distance);
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}
