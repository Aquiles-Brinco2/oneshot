using UnityEngine;
using Alteruna;
using System.Collections.Generic;
using TMPro;
public class Player_Respawn : AttributesSync
{
    [Header("Nombres de los objetos a los que teletransportarse")]
    [SerializeField] private string[] teleportTargetNames = new string[] { "SpawnPoint", "SpawnPoint2", "SpawnPoint3", "SpawnPoint4" };
    [SerializeField] private string losingCanvasName = "LosingCanvas";
    [SerializeField] private string livesTextName = "LivesText";

    private GameObject losingCanvas;
    private TextMeshProUGUI livesText;

    [SynchronizableField] public int lives = 2;

    private List<Transform> teleportTargets = new List<Transform>();
    private Alteruna.Avatar avatar;
    private Player_Shoot playerShoot;

    private void Start()
    {
        avatar = GetComponent<Alteruna.Avatar>();
        playerShoot = GetComponentInChildren<Player_Shoot>();
        FindTeleportTargets();

        if (avatar.IsMe)
        {
            FindLosingCanvas();
            FindLivesText();
            UpdateLivesUI();
        }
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
            if (lives > 0)
            {
                lives--;
                UpdateLivesUI();
                Teleport();
            }
            else
            {
                if (playerShoot != null && playerShoot.reviveCanvas != null)
                {
                    playerShoot.reviveCanvas.SetActive(false);
                }
                HandleGameOver();
            }
        }
    }
    void Teleport()
    {
        if (lives <= 0)
        {
            HandleGameOver();
            return;
        }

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
            playerShoot.BroadcastRemoteMethod("Respawn");
        }
    }

    public void HandleGameOver()
    {
        if (losingCanvas != null)
        {
            losingCanvas.SetActive(true);
        }

        Player_Move moveScript = GetComponent<Player_Move>();
        if (moveScript != null) moveScript.enabled = false;

        if (playerShoot != null)
        {
            playerShoot.DisableShooting();
        }

        enabled = false;

        Debug.Log("Juego terminado por muerte");
    }

    public void UpdateTeleportTargets(string[] newTargetNames)
    {
        teleportTargetNames = newTargetNames;
        FindTeleportTargets();
    }

    private void FindLosingCanvas()
    {
        Canvas[] allCanvases = Resources.FindObjectsOfTypeAll<Canvas>();

        foreach (Canvas canvas in allCanvases)
        {
            Transform losingCanvasTransform = canvas.transform.Find(losingCanvasName);
            if (losingCanvasTransform != null)
            {
                losingCanvas = losingCanvasTransform.gameObject;
                Debug.Log("LosingCanvas encontrado: " + losingCanvas.name);
                break;
            }
        }

        if (losingCanvas == null)
        {
            Debug.LogWarning("No se encontró el LosingCanvas con nombre: " + losingCanvasName);
        }
    }

    private void FindLivesText()
    {
        TextMeshProUGUI[] allTexts = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();

        foreach (TextMeshProUGUI text in allTexts)
        {
            if (text.gameObject.name == livesTextName)
            {
                livesText = text;
                Debug.Log("LivesText (TMP) encontrado: " + livesText.name);
                break;
            }
        }

        if (livesText == null)
        {
            Debug.LogWarning("No se encontró el TextMeshPro con nombre: " + livesTextName);

            UnityEngine.UI.Text[] fallbackTexts = Resources.FindObjectsOfTypeAll<UnityEngine.UI.Text>();
            foreach (UnityEngine.UI.Text text in fallbackTexts)
            {
                if (text.gameObject.name == livesTextName)
                {
                    Debug.Log("Encontrado texto UI normal, convirtiendo a TMP...");
                    break;
                }
            }
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText != null && avatar.IsMe)
        {
            livesText.text = "Vidas: " + lives;
            Debug.Log("UI actualizada: " + livesText.text);
        }
        else if (avatar.IsMe)
        {
            Debug.LogWarning("No se puede actualizar UI: livesText es null");
        }
    }
}