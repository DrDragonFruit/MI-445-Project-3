using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class BigBoyEnemy : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Enemy Stats")]
    [Tooltip("Amount of hits the enemy can take")]
    [SerializeField] private int hP = 1;
    [Tooltip("How fast the enemy travels towards the player")]
    [SerializeField] private float speed = 1.0f;
    [Tooltip("How far from the enemy can the enemy see")]
    [SerializeField] private float visionRadius = 1.0f;
    [Tooltip("The amount of points rewarded on death")]
    [SerializeField] private float pointYield = 100.0f;
    [Tooltip("Turn speed in degrees/second")]
    [SerializeField] private float turnSpeed = 10.0f;
    [SerializeField] private float splatSize = 50.0f;
    [SerializeField] private bool isBarrel = false;
    [SerializeField] Animator animator;
    [SerializeField] PaintManager paintManager;
    [SerializeField] Transform enemyTransform;

    [Tooltip("When enemy is hit, it is knocked back")]
    [SerializeField] private bool knockbackEnemyOnHit = true;
    [Tooltip("Amount the enemy is knocked back on hit")]
    [SerializeField] private float knockbackAmount = 1.0f;

    [Header("Player")]
    [Tooltip("Player object of the game. Can be left empty if the enemy doesn't target the player")]
    [SerializeField] private GameObject player;
    [Tooltip("Whether the enemy targets/runs towards the player")]
    [SerializeField] bool targetPlayer = true;

    [Header("Hit Objects")]
    [Tooltip("Object used for detecting collisions for hitting the enemy")]
    [SerializeField] private GameObject hitObject = null;
    [Tooltip("Object used for detecting collisions for the player running into the front of the enemy")]
    [SerializeField] private GameObject attackObject = null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set player in both enemy spot objects
        // These are used to allow for different interactions depending on where the player hits the enemy
        if (hitObject != null)
        {
            hitObject.GetComponent<BigBoyHitSpot>().SetPlayer(player);
        } else
        {
            Debug.Log("Hit Object not attached!");
        }

        if (attackObject != null)
        {
            attackObject.GetComponent<BigBoyAttackSpot>().SetPlayer(player);
        } else
        {
            Debug.Log("Attack Object not attached!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Code that runs if enemy targets the player
        if (targetPlayer)
        {
            // Make sure that a player was set
            if (player != null)
            {
                // Get x and y values of both player and enemy for checking vision
                float playerX = player.transform.position.x;
                float playerY = player.transform.position.y;
                float x = this.transform.position.x;
                float y = this.transform.position.y;

                float playerDist = Mathf.Sqrt(Mathf.Pow(playerX - x,2) + Mathf.Pow(playerY - y, 2));

                if (playerDist <= visionRadius)
                {
                    // Calculate new coordinates and move the enemy
                    float angle = Mathf.Atan2(playerY - y, playerX - x);
                    float curAngle = transform.rotation.eulerAngles.z * Mathf.Deg2Rad;

                    // Fix angle so they are positive
                    if (angle > 2 * Mathf.PI)
                    {
                        angle -= 2 * Mathf.PI;
                    }
                    else if (angle < 0)
                    {
                        angle += 2 * Mathf.PI;
                    }

                    if (curAngle > 2 * Mathf.PI)
                    {
                        curAngle -= 2 * Mathf.PI;
                    } else if (curAngle < 0)
                    {
                        curAngle += 2 * Mathf.PI;
                    }

                    float diffAngle = angle - curAngle;

                    // Update angle to make it so the enemy turns over time, not instantly
                    if (diffAngle < 0)
                    {
                        angle = curAngle + Mathf.Max(diffAngle, -turnSpeed * Mathf.Deg2Rad) * Time.deltaTime;
                    } else if (diffAngle > 0)
                    {
                        angle = curAngle + Mathf.Min(diffAngle, turnSpeed * Mathf.Deg2Rad) * Time.deltaTime;
                    }

                    float newX = x + speed * Time.deltaTime * Mathf.Cos(angle);
                    float newY = y + speed * Time.deltaTime * Mathf.Sin(angle);

                    transform.position = new Vector3(newX, newY, transform.position.z);

                    transform.rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
                }
            } 
            else
            {
                Debug.Log("Player not set!");
            }
        }
    }

    // When enemy is hit, remove health and destroy enemy if needed
    public void Hit(bool takeDamage = true)
    {
        if (takeDamage)
            hP -= 1;

        if (hP <= 0)
        {
            Die();
        } 
        else if (knockbackEnemyOnHit)
        {
            Knockback();
        }
    }

    // When an enemy dies, update the score and create a paint splatter before destroying the enemy
    public void Die()
    {
        UpdateScore();
        SplatterPaint(enemyTransform, splatSize);
        Destroy(gameObject);
    }

    // Update the score based on point yield
    void UpdateScore()
    {
        Debug.Log(pointYield + " points obtained!");
    }

    // Create paint splatter on the ground
    public void SplatterPaint(Transform transform, float stampsize)
    {
        paintManager.CreateSplatter(enemyTransform, stampsize);
    }

    // Knockback the enemy a distance
    void Knockback()
    {
        // Make sure that a player was set
        if (player != null)
        {
            // Get x and y values of both player and enemy for checking vision
            float playerX = player.transform.position.x;
            float playerY = player.transform.position.y;
            float x = this.transform.position.x;
            float y = this.transform.position.y;

            // Calculate new coordinates and move the enemy
            float angle = Mathf.Atan2(playerY - y, playerX - x);

            float newX = x - knockbackAmount * Mathf.Cos(angle);
            float newY = y - knockbackAmount * Mathf.Sin(angle);

            transform.position = new Vector3(newX, newY, transform.position.z);

            transform.rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
        }
        else
        {
            Debug.Log("Player not set!");
        }
    }

    // Runs when the attackSpot object is hit by the player
    public void AttackCollision(Collision2D collision)
    {
        if ((collision.gameObject == player && GetComponent<GrappleableEnemy>().CanGrapple && !isBarrel) || (collision.gameObject.GetComponent<DodgerEnemy>() != null && GetComponent<GrappleableEnemy>().isThrown))
        {
            if (collision.gameObject.GetComponent<BasicEnemy>() != null)
            {
                Destroy(collision.gameObject);
                return;
            }

            // Stun the player for being hit and damage the enemy
            player.GetComponent<PlayerMovement>().StopMovement();
            Hit(false);

            // Reset velocity of enemy so it doesn't go flying off infinitely
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void Attack()
    {

    }
}
