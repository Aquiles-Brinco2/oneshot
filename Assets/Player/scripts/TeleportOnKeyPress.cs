using UnityEngine;
using Alteruna;

public class TeleportOnKeyPress : MonoBehaviour
{
    [Header("Nombre del objeto al que teletransportarse")]
    [SerializeField] private string teleportTargetName = "TeleportDestination";

    private Transform teleportTarget;
    private Alteruna.Avatar avatar;

    private void Start()
    {
        avatar = GetComponent<Alteruna.Avatar>();

        GameObject foundTarget = GameObject.Find(teleportTargetName);
        if (foundTarget != null)
        {
            teleportTarget = foundTarget.transform;
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto de teletransporte con nombre: " + teleportTargetName);
        }
    }

    private void Update()
    {
        if (avatar == null || !avatar.IsMe || teleportTarget == null)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            Teleport();
        }
    }

    void Teleport()
    {
        CharacterController controller = GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;

        transform.position = teleportTarget.position;

        if (controller != null) controller.enabled = true;

        Debug.Log("Teletransportado a: " + teleportTarget.name);
    }
}
