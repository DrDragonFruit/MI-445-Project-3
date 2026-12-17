using UnityEngine;

public class KickableEnemy : MonoBehaviour
{
    private Rigidbody2D rb;
    private RoombaEnemy roombaEnemy;

    [SerializeField] private LayerMask wallLayers;

    public bool isLaunched = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        roombaEnemy = GetComponent<RoombaEnemy>();
    }

    public void Launch(Vector2 direction, float speed)
    {
        isLaunched = true;

        if (roombaEnemy != null)
        {
            roombaEnemy.Launch();
        }

        transform.SetParent(null);

        rb.simulated = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearDamping = 0f;

        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isLaunched)
            return;

        bool hitWall = (wallLayers.value & (1 << collision.gameObject.layer)) != 0;

        bool hitEnemy = collision.gameObject.GetComponent<BasicEnemy>() != null || collision.gameObject.GetComponent<RangerEnemy>() != null || collision.gameObject.GetComponent<RoombaEnemy>() != null || collision.gameObject.GetComponent<BigBoyEnemy>() != null || gameObject.GetComponent<DodgerEnemy>() != null;

        if (hitEnemy)
        {
            if (collision.gameObject.GetComponent<BasicEnemy>() != null)
            {
                collision.gameObject.GetComponent<BasicEnemy>().Die();
            }
            if (collision.gameObject.GetComponent<RangerEnemy>() != null)
            {
                collision.gameObject.GetComponent<RangerEnemy>().Die();
            }
            if (collision.gameObject.GetComponent<RoombaEnemy>() != null)
            {
                collision.gameObject.GetComponent<RoombaEnemy>().Die();
            }
            if (collision.gameObject.GetComponent<BigBoyEnemy>() != null)
            {
                collision.gameObject.GetComponent<BigBoyEnemy>().Die();
            }
            if (collision.gameObject.GetComponent<DodgerEnemy>() != null)
            {
                collision.gameObject.GetComponent<DodgerEnemy>().Die();
            }
        }
        
        if (hitWall || hitEnemy)
        {
            if (roombaEnemy != null)
            {
                roombaEnemy.Die();
            }
        }
    }
}