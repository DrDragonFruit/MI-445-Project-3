using UnityEngine;

public class GrappleableEnemy : MonoBehaviour
{
    private Rigidbody2D rb;
    private BasicEnemy basicEnemy;

    [SerializeField] private LayerMask wallLayers;

    public bool isThrown;
    public bool isHeld;
    public bool isBeingPulled;

    public bool CanGrapple => !isThrown && !isHeld && !isBeingPulled;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        basicEnemy = GetComponent<BasicEnemy>();
    }

    public void StartPull()
    {
        isBeingPulled = true;

        basicEnemy.enabled = false;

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
        basicEnemy.enabled = true;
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

        if ((wallLayers.value & (1 << collision.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
        }
    }
}