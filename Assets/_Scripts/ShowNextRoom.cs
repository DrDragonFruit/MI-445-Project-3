using UnityEngine;

public class ShowNextRoom : MonoBehaviour
{
    [SerializeField] private PaintTracker paintTracker;
    private Transform canvasTransform;

    void Start()
    {
        canvasTransform = paintTracker.accessCurrentCanvas().transform;
    }
    void Update()
    {
        canvasTransform = paintTracker.accessCurrentCanvas().transform;

        Vector2 lookAt = (canvasTransform.position - transform.position).normalized;
        transform.up = lookAt;
    }
}
