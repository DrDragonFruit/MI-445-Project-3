using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class RangedAttack : MonoBehaviour
{
    private float angle = 0.0f;
    private float speed = 1.0f;
    private float distanceToDestruction = 20.0f;
    private float distanceTraveled = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (distanceTraveled >= distanceToDestruction)
        {
            Destroy(gameObject);
        }

        float x = this.transform.position.x;
        float y = this.transform.position.y;
        float newX = this.transform.position.x + speed * Time.deltaTime * Mathf.Cos(angle);
        float newY = this.transform.position.y + speed * Time.deltaTime * Mathf.Sin(angle);

        transform.position = new Vector3(newX, newY, this.transform.position.z);

        transform.rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);

        float updateDist = Mathf.Sqrt(Mathf.Pow(newX - x, 2) + Mathf.Pow(newY - y, 2));
        distanceTraveled += updateDist;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }

    public void SetAngle(float newAngle)
    {
        angle = newAngle;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void SetDistanceToDestruction(float newDistanceToDestruction)
    {
        distanceToDestruction = newDistanceToDestruction;
    }

    public void SetLocation(float x, float y, float z)
    {
        transform.position = new Vector3(x, y, z);
    }
}
