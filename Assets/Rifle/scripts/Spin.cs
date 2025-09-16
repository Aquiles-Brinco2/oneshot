using UnityEngine;

public class Spin : MonoBehaviour
{
    public Transform target;
    public float speed = 10f;

    void Update()
    {
        transform.RotateAround(target.position, Vector3.up, speed * Time.deltaTime);
    }
}