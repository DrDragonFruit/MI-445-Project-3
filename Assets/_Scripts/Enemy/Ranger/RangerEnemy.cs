using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class RangerEnemy : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Enemy Stats")]
    [Tooltip("Amount of hits the enemy can take")]
    [SerializeField] private int hP = 1;
    [Tooltip("How fast the enemy travels towards the player")]
    [SerializeField] private float speed = 1.0f;
    [Tooltip("How far from the enemy can the enemy see")]
    [SerializeField] private float visionRadius = 20.0f;
    [Tooltip("The amount of points rewarded on death")]
    [SerializeField] private float pointYield = 100.0f;

    [Tooltip("When enemy is hit, it is knocked back")]
    [SerializeField] private bool knockbackEnemyOnHit = true;
    [Tooltip("Amount the enemy is knocked back on hit")]
    [SerializeField] private float knockbackAmount = 1.0f;

    [Header("Player")]
    [Tooltip("Player object of the game. Can be left empty if the enemy doesn't target the player")]
    [SerializeField] private GameObject player;
    [Tooltip("Whether the enemy targets the player")]
    [SerializeField] bool targetPlayer = true;
    [Tooltip("Whether the enemy moves or not")]
    [SerializeField] bool move = true;

    [Header("Attack")]
    [Tooltip("Object that's used to draw bullet (Should already be attached, but the object is a part of the enemy prefab)")]
    [SerializeField] public GameObject bullet = null;
    [Tooltip("Location where the bullet should spawn from (Should already be attached, but the object is a part of the enemy prefab)")]
    [SerializeField] public GameObject bulletStartLocation = null;
    [Tooltip("Object that's used to draw sniper line (Should already be attached, but the object is a part of the enemy prefab)")]
    [SerializeField] public GameObject rangeLine = null;
    [Tooltip("How many seconds between attacks")]
    [SerializeField] public float attackSpeed = 1.0f;
    [Tooltip("How fast the bullets fly")]
    [SerializeField] public float bulletSpeed = 1.0f;
    [Tooltip("How far a bullet will travel until it's automatically destroyed")]
    [SerializeField] public float bulletDistanceToDestruction = 20.0f;

    float curAttackTime = 0.0f;

    LineRenderer lineRenderer;

    bool showLine = false;

    //sound stuff
    [SerializeField] GameObject warnsound;
    [SerializeField] GameObject shootsound;
    [SerializeField] bool warned = false;
    [SerializeField] bool warnlock = false;
    [SerializeField] Transform transform;
    [SerializeField] SFXManager sfxmanager;

    void Start() 
    {
        sfxmanager = GameObject.Find("LevelAudioHandler").GetComponent<SFXManager>();
    }
    //sound stuff

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lineRenderer = rangeLine.GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()

    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, player.transform.position);
        lineRenderer.SetPosition(1, this.transform.position);

        lineRenderer.enabled = showLine;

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
                    showLine = true;
                    //Sound effect triggerer
                    warned = true;

                    // Calculate new coordinates and move the enemy
                    float angle = Mathf.Atan2(playerY - y, playerX - x);

                    if (move) {
                        float newX = x + speed * Time.deltaTime * Mathf.Cos(angle);
                        float newY = y + speed * Time.deltaTime * Mathf.Sin(angle);

                        transform.position = new Vector3(newX, newY, transform.position.z);
                    }

                    transform.rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
                    Attack(angle);
                } else
                {
                    showLine = false;
                }
            } 
            else
            {
                Debug.Log("Player not set!");
            }
        }
        if (warned != warnlock) 
        {
            sfxmanager.InstantiateSFX(transform, warnsound);
            warnlock = warned;
        }
    }

    // When enemy is hit, remove health and destroy enemy if needed
    void Hit()
    {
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
    void Die()
    {
        UpdateScore();
        SplatterPaint();
        Destroy(gameObject);
    }

    // Update the score based on point yield
    void UpdateScore()
    {
        Debug.Log(pointYield + " points obtained!");
    }

    // Create paint splatter on the ground
    void SplatterPaint()
    {
        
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


    private void OnCollisionEnter2D(Collision2D collision)
    {
        GrappleableEnemy enemy = GetComponent<GrappleableEnemy>();

        if (collision.gameObject == player && (enemy == null || enemy.CanGrapple))
        {
            player.GetComponent<PlayerMovement>().HitByEnemy();

            Hit();

            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void Attack(float angle)
    {
        curAttackTime += Time.deltaTime;

        if (bullet != null && bulletStartLocation != null)
        {
            if (curAttackTime >= attackSpeed)
            {
                curAttackTime = 0.0f;
                sfxmanager.InstantiateSFX(transform, shootsound);
                GameObject newBullet = Instantiate(bullet);
                newBullet.GetComponent<RangedAttack>().SetSpeed(bulletSpeed);
                newBullet.GetComponent<RangedAttack>().SetAngle(angle);
                newBullet.GetComponent<RangedAttack>().SetDistanceToDestruction(bulletDistanceToDestruction);
                newBullet.GetComponent<RangedAttack>().SetLocation(
                    bulletStartLocation.transform.position.x,
                    bulletStartLocation.transform.position.y,
                    bulletStartLocation.transform.position.z);
            }
        } else
        {
            Debug.Log("Bullet or bullet location not attached to ranged enemy!");
        }
    }
}
