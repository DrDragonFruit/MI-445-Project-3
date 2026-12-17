using UnityEngine;

public class GrappleableEnemy : MonoBehaviour
{
    private Rigidbody2D rb;
    private BasicEnemy basicEnemy;
    private RangerEnemy rangerEnemy;
    private BigBoyEnemy bigBoyEnemy;
    private DodgerEnemy dodgerEnemy;
    private RoombaEnemy roombaEnemy;
    private Transform enemyTransform;

    [SerializeField] private LayerMask wallLayers;

    public bool isThrown;
    public bool isHeld;
    public bool isBeingPulled;

    public bool CanGrapple => !isThrown && !isHeld && !isBeingPulled;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        basicEnemy = GetComponent<BasicEnemy>();
        rangerEnemy = GetComponent<RangerEnemy>();
        bigBoyEnemy = GetComponent<BigBoyEnemy>();
        dodgerEnemy = GetComponent<DodgerEnemy>();
        roombaEnemy = GetComponent<RoombaEnemy>();

        enemyTransform = transform;
    }

    public void StartPull()
    {
        isBeingPulled = true;

        if (basicEnemy != null)
            basicEnemy.enabled = false;

        if (rangerEnemy != null)
        {
            rangerEnemy.enabled = false;

            if (rangerEnemy.rangeLine != null)
                rangerEnemy.rangeLine.GetComponent<LineRenderer>().enabled = false;
        }

        if (roombaEnemy != null)
        {
            roombaEnemy.enabled = false;
        }

        if (dodgerEnemy != null)
        {
            dodgerEnemy.enabled = false;
        }

        if (bigBoyEnemy != null)
        {
            bigBoyEnemy.enabled = false;
        }

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    public void PullTowards(Vector2 target, float speed)
    {
        rb.MovePosition(Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime));
    }

    public void CancelPull()
    {
        isBeingPulled = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (basicEnemy != null)
            basicEnemy.enabled = true;

        if (rangerEnemy != null)
            rangerEnemy.enabled = true;

        if (roombaEnemy != null)
            roombaEnemy.enabled = true;

        if (bigBoyEnemy != null)
            bigBoyEnemy.enabled = true;

        if (dodgerEnemy != null)
            dodgerEnemy.enabled = true;
    }

    public void PickUp(Transform holdPoint)
    {
        isBeingPulled = false;
        isHeld = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Throw(Vector2 direction, float speed)
    {
        isHeld = false;
        isThrown = true;

        transform.SetParent(null);

        rb.simulated = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearDamping = 0f;

        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isThrown)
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
            if (basicEnemy != null)
            basicEnemy.Die();

            if (rangerEnemy != null)
            rangerEnemy.Die();

            if (roombaEnemy != null)
            roombaEnemy.Die();

            if (bigBoyEnemy != null)
            bigBoyEnemy.Die();

            if (dodgerEnemy != null)
            dodgerEnemy.Die();
        }
    }
    public void Update()
    {
        if (isThrown)
        {
            if (basicEnemy != null)
            basicEnemy.SplatterPaint(enemyTransform, 10);

            if (rangerEnemy != null)
            rangerEnemy.SplatterPaint(enemyTransform, 10);

            if (roombaEnemy != null)
            roombaEnemy.SplatterPaint(enemyTransform, 10);

            if (bigBoyEnemy != null)
            bigBoyEnemy.SplatterPaint(enemyTransform, 10);

            if (dodgerEnemy != null)
            dodgerEnemy.SplatterPaint(enemyTransform, 10);
        }
    }
}