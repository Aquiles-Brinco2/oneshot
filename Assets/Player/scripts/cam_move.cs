using UnityEngine;
using Alteruna;

public class cam_move : AttributesSync
{
    private Alteruna.Avatar avatar;
    public Transform cameraPosition;

    void Start()
    {
        avatar = GetComponentInParent<Alteruna.Avatar>();

        // Desactivar completamente la cámara si no es mi jugador
        if (!avatar.IsMe)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    void Update()
    {
        transform.position = cameraPosition.position;
    }

    private void UpdateAndSync()
    {
        if (avatar != null && avatar.IsOwner)
        {
            // Alteruna sincroniza automáticamente los [SynchronizableField]
            // pero puedes forzar con:
            if (this is AttributesSync attrSync)
            {
                // Intenta con diferentes métodos según tu versión
#if UNITY_EDITOR
                Debug.Log("Forzando sincronización");
#endif
            }
        }
    }
}