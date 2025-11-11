using UnityEngine;

/// <summary>
/// This class defines the behavior of the knight enemy, including its movement, attack, and health.
/// </summary>
public class enemyknight : MonoBehaviour
{
    /// <summary>
    /// The speed at which the enemy patrols.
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
    /// The speed at which the enemy chases the player.
    /// </summary>
    public float chaseSpeed = 4f;

    /// <summary>
    /// The point from which the enemy detects the ground.
    /// </summary>
    public Transform detectPoint;

    /// <summary>
    /// The distance the enemy checks for ground.
    /// </summary>
    public float distance = 2.5f;

    /// <summary>
    /// The range at which the enemy can attack the player.
    /// </summary>
    public float attackRange = 2.5f;

    /// <summary>
    /// The animator component for the enemy.
    /// </summary>
    public Animator animator;

    /// <summary>
    /// The point from which the enemy attacks.
    /// </summary>
    public Transform attackPoint;

    /// <summary>
    /// The radius of the enemy's attack.
    /// </summary>
    public float attackRadius = 2f;

    /// <summary>
    /// The layer containing objects the enemy can attack.
    /// </summary>
    public LayerMask AttackLayer;

    /// <summary>
    /// The maximum health of the enemy.
    /// </summary>
    public int maxHealth = 3;

    // Update is called once per frame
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
        if (Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            playerinRange = true;
        }
        else
        {
            playerinRange = false;
        }

        if (playerinRange)
        {
            if (transform.position.x < player.position.x && facingLeft)
            {
                // Enemy will face right when player is on the right side
                transform.eulerAngles = new Vector3(0, -180, 0);
                facingLeft = false;
            }
            else if (transform.position.x > player.position.x && !facingLeft)
            {
                // Enemy will face left when player is on the left side
                transform.eulerAngles = new Vector3(0, 0, 0);
                facingLeft = true;
            }

            if (Vector2.Distance(transform.position, player.position) > attackRange)
            {
                // If player is out of range, enemy will chase the player
                animator.SetBool("Attack", false);
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            }
            else
            {
                // If player is in range, enemy will attack the player
                animator.SetBool("Attack", true);
            }
        }
        else
        {
            // Patrol logic
            animator.SetBool("Attack", false);
            transform.Translate(Vector2.left * walkSpeed * Time.deltaTime);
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

    /// <summary>
    /// Triggers the enemy's attack, dealing damage to the player if in range.
    /// </summary>
    public void EnemyAttack()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, AttackLayer);
        if (collInfo)
        {
            if (collInfo.GetComponent<player>() != null)
            {
                collInfo.GetComponent<player>().PlayerTakeDamage(1);
            }
        }
    }

    /// <summary>
    /// Reduces the enemy's health by a specified amount.
    /// </summary>
    /// <param name="damage">The amount of damage to inflict.</param>
    public void EnemyTakeDamage(int damage)
    {
        if (maxHealth <= 0)
        {
            return;
        }
        maxHealth -= damage;
    }

    /// <summary>
    /// Destroys the enemy game object when its health reaches zero.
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
