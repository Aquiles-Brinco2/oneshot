using UnityEngine;

public class PlatformMover : MonoBehaviour
{
    public float moveSpeed = 2f;            // Velocidad del movimiento
    public float moveDistance = 3f;         // Distancia de subida y bajada

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool goingUp = true;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos + Vector3.up * moveDistance;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            goingUp = !goingUp;

            if (goingUp)
                targetPos = startPos + Vector3.up * moveDistance;
            else
                targetPos = startPos;
        }
    }
}
