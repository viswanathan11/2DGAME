using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// This class controls the player's behavior, including movement, attacks, health, and interactions with the game world.
/// </summary>
public class player : MonoBehaviour
{
    private bool isWon = false;

    /// <summary>
    /// The y-coordinate below which the player is considered to have fallen off the level.
    /// </summary>
    public float fallThreshold = -15f;

    /// <summary>
    /// The UI panel displayed when the player wins the game.
    /// </summary>
    public GameObject gameVictoryUi;

    /// <summary>
    /// The UI panel displayed when the player dies.
    /// </summary>
    public GameObject gameOverUI;

    /// <summary>
    /// The number of coins the player has collected.
    /// </summary>
    public int currentCoin = 0;

    /// <summary>
    /// The UI text element that displays the current coin count.
    /// </summary>
    public Text CurrentCoinText;

    /// <summary>
    /// The UI text element that displays the player's maximum health.
    /// </summary>
    public Text MaxHealthText;

    /// <summary>
    /// The animator component for the player.
    /// </summary>
    public Animator animator;

    private float movement;

    /// <summary>
    /// The player's movement speed.
    /// </summary>
    public float speed = 7f;

    /// <summary>
    /// The height of the player's jump.
    /// </summary>
    public float jumpHeight = 10f;

    private bool facingRight = true;

    /// <summary>
    /// The Rigidbody2D component for the player.
    /// </summary>
    public Rigidbody2D rb;

    private bool isGround = true;

    /// <summary>
    /// The point from which the player's attacks originate.
    /// </summary>
    public Transform attackPoint;

    /// <summary>
    /// The radius of the player's attack.
    /// </summary>
    public float attackRadius = 1.5f;

    /// <summary>
    /// The layer containing objects the player can attack.
    /// </summary>
    public LayerMask targetLayer;

    /// <summary>
    /// The player's maximum health.
    /// </summary>
    public int maxHealth = 15;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Start method called");
        FindObjectOfType<sound>().backgroundmusic();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Update method called");
        if (isWon)
        {
            animator.SetFloat("Run", 0);
            movement = 0;
            speed = 0;
            return;
        }
        CurrentCoinText.text = currentCoin.ToString();
        if (maxHealth <= 0)
        {
            Die();
        }
        MaxHealthText.text = maxHealth.ToString();
        movement = Input.GetAxis("Horizontal");
        if (movement < 0f && facingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;
        }
        else if (movement > 0f && !facingRight)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) && isGround)
        {
            jump();
            isGround = false;
            animator.SetBool("Jump", true);
        }
        animator.SetFloat("Run", Mathf.Abs(movement));

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("Attack button pressed");
            int randomIndex = Random.Range(0, 3);
            if (randomIndex == 0)
            {
                FindObjectOfType<sound>().Sword();
                animator.SetTrigger("Attack1");
            }
            else if (randomIndex == 1)
            {
                FindObjectOfType<sound>().Sword();
                animator.SetTrigger("Attack2");
            }
            else
            {
                FindObjectOfType<sound>().Sword();
                animator.SetTrigger("Attack3");
            }
            Attack();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("Roll button pressed");
            StartCoroutine(PerformRoll());
        }

        if (transform.position.y < fallThreshold)
        {
            Die();
        }
    }

    private void FixedUpdate()
    {
        transform.position += new Vector3(movement, 0f, 0f) * Time.fixedDeltaTime * speed;
    }

    /// <summary>
    /// Makes the player jump.
    /// </summary>
    void jump()
    {
        Debug.Log("Jump method called");
        Vector2 velocity = rb.velocity;
        velocity.y = jumpHeight;
        rb.velocity = velocity;
    }

    /// <summary>
    /// Executes the player's attack, dealing damage to any enemies within range.
    /// </summary>
    public void Attack()
    {
        Debug.Log("Attack method called");
        Collider2D hitInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, targetLayer);
        if (hitInfo)
        {
            Debug.Log("Hit detected: " + hitInfo.name);
            if (hitInfo.GetComponent<enemyknight>() != null)
            {
                hitInfo.GetComponent<enemyknight>().EnemyTakeDamage(1);
            }
            if (hitInfo.GetComponent<samurai>() != null)
            {
                hitInfo.GetComponent<samurai>().EnemyTakeDamage(1);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
            animator.SetBool("Jump", false);
        }
        if (collision.gameObject.CompareTag("KEY"))
        {
            gameVictoryUi.SetActive(true);
            isWon = true;
            Destroy(collision.gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
        {
            return;
        }
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            currentCoin++;
            collision.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collect");
            Destroy(collision.gameObject, 1f);
            FindObjectOfType<sound>().Coinsound();
        }
        if (collision.gameObject.CompareTag("Trap"))
        {
            Die();
        }
    }

    /// <summary>
    /// Reduces the player's health by a specified amount.
    /// </summary>
    /// <param name="damage">The amount of damage to inflict.</param>
    public void PlayerTakeDamage(int damage)
    {
        if (maxHealth <= 0)
        {
            return;
        }
        maxHealth -= damage;
    }

    /// <summary>
    /// Handles the player's death.
    /// </summary>
    void Die()
    {
        Debug.Log("Player died");
        Destroy(this.gameObject);
        gameOverUI.SetActive(true);
    }

    private IEnumerator PerformRoll()
    {
        animator.SetBool("Roll", true);
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        animator.SetBool("Roll", false);
    }
}

