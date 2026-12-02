using UnityEngine;
using UnityEngine.Events;

public class EventTriggerTile : MonoBehaviour
{
    public UnityEvent onTileActivate;
    public bool needsPlayer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (needsPlayer)
        {
            if (collision.CompareTag("Player"))
            {
                onTileActivate.Invoke();
            }
        }
        else
        {
            onTileActivate.Invoke();
        }
    }
}
