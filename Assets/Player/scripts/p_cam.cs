using UnityEngine;
using Alteruna;

public class p_cam : AttributesSync
{
    public float sensX;
    public float sensY;
    public Transform orientation;

    float xRotation;
    float yRotation;
    private p_health health;
    private Alteruna.Avatar avatar;
    private Camera playerCamera;
    private AudioListener audioListener;

    private void Start()
    {
        avatar = GetComponentInParent<Alteruna.Avatar>();
        playerCamera = GetComponent<Camera>();
        audioListener = GetComponent<AudioListener>();

        // Si no es mi jugador, desactivar completamente los componentes de cámara
        if (!avatar.IsMe)
        {
            if (playerCamera != null) playerCamera.enabled = false;
            if (audioListener != null) audioListener.enabled = false;
            enabled = false; // Desactiva este script
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        health = GetComponentInParent<p_health>();
    }

    private void Update()
    {
        if (health != null && health.isDead)
            return;

        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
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