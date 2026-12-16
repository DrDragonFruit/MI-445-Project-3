using UnityEngine;

public class BigBoyAttackSpot : MonoBehaviour
{
    [SerializeField] private GameObject enemy = null;
    private GameObject player = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetPlayer(GameObject newPlayer)
    {
        player = newPlayer;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (player != null && collision.gameObject == player)
        {
            enemy.GetComponent<BigBoyEnemy>().AttackCollision(collision);
        }
    }
}
