using UnityEngine;

public class Instanciador : MonoBehaviour
{
    public GameObject prefab;
    public Transform refPoint;

    void Start()
    {
        if (prefab != null && refPoint != null)
        {
            Instantiate(prefab, refPoint.position, Quaternion.identity);
        }
    }
}
