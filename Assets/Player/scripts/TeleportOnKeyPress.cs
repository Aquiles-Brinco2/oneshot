using UnityEngine;
using Alteruna;
using System.Collections.Generic;

public class TeleportOnKeyPress : MonoBehaviour
{
    [Header("Nombres de los objetos a los que teletransportarse")]
    [SerializeField] private string[] teleportTargetNames = new string[] { "SpawnPoint", "SpawnPoint2", "SpawnPoint3", "SpawnPoint4" };

    private List<Transform> teleportTargets = new List<Transform>();
    private Alteruna.Avatar avatar;
    private Player_Shoot playerShoot; 

    private void Start()
    {
        avatar = GetComponent<Alteruna.Avatar>();
        playerShoot = GetComponentInChildren<Player_Shoot>(); 
        FindTeleportTargets();
    }

    private void FindTeleportTargets()
    {
        teleportTargets.Clear();
        
        foreach (string targetName in teleportTargetNames)
        {
            GameObject foundTarget = GameObject.Find(targetName);
            if (foundTarget != null)
            {
                teleportTargets.Add(foundTarget.transform);
                Debug.Log("Encontrado target: " + targetName);
            }
            else
            {
                Debug.LogWarning("No se encontró el objeto de teletransporte con nombre: " + targetName);
            }
        }

        Debug.Log("Total de targets encontrados: " + teleportTargets.Count);
    }

    private void Update()
    {
        if (avatar == null || !avatar.IsMe || teleportTargets.Count == 0)
            return;

        if (playerShoot.health <= 0 && Input.GetKeyDown(KeyCode.F))
        {
            Teleport();
        }
    }

    void Teleport()
    {
        int randomIndex = Random.Range(0, teleportTargets.Count);
        Transform selectedTarget = teleportTargets[randomIndex];

        CharacterController controller = GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;

        transform.position = selectedTarget.position;
        transform.rotation = selectedTarget.rotation;

        if (controller != null) controller.enabled = true;

        Debug.Log("Teletransportado a: " + selectedTarget.name);

        if (playerShoot != null)
        {
            playerShoot.Respawn();
        }
    }

    public void UpdateTeleportTargets(string[] newTargetNames)
    {
        teleportTargetNames = newTargetNames;
        FindTeleportTargets();
    }
}