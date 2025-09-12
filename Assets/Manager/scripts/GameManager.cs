using UnityEngine;
using Alteruna;
using System.Collections;
using System.Collections.Generic;

public enum GameState
{
    WaitingPlayers,
    Intermedio,
    Playing,
    GameOver
}

public class GameManager : AttributesSync
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject intermedioCanvas;
    public TMPro.TextMeshProUGUI roundText;

    [Header("Spawns")]
    public Transform[] spawnPoints;

    [SynchronizableField] private GameState _currentState = GameState.WaitingPlayers;
    public GameState CurrentState
    {
        get => _currentState;
        set
        {
            _currentState = value;
            OnStateChanged(value);
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Suscribirse a cambios del estado
        OnStateChanged(_currentState);
    }

    public void SetState(GameState newState)
    {
        if (!Multiplayer.Instance.Me.IsHost) return;

        Debug.Log($"Cambiando estado a: {newState}");
        _currentState = newState;

        // Forzar sincronización del estado
        if (newState == GameState.Intermedio)
        {
            StartCoroutine(HandleIntermedio());
        }
    }

    // Este método se llama cuando el estado cambia (en todos los clientes)
    private void OnStateChanged(GameState newState)
    {
        Debug.Log($"Estado cambiado a: {newState}");

        switch (newState)
        {
            case GameState.Intermedio:
                StartCoroutine(HandleIntermedio());
                break;
            case GameState.Playing:
                // Ocultar canvas si está visible
                if (intermedioCanvas != null)
                    intermedioCanvas.SetActive(false);
                break;
            case GameState.GameOver:
                // Mostrar canvas final
                break;
        }
    }

    private IEnumerator HandleIntermedio()
    {
        if (intermedioCanvas != null)
            intermedioCanvas.SetActive(true);

        UpdateScoreUI();
        ResetPlayers();
        ResetAmmoPickups();

        yield return new WaitForSeconds(3f);

        if (intermedioCanvas != null)
            intermedioCanvas.SetActive(false);

        if (Multiplayer.Instance.Me.IsHost)
        {
            SetState(GameState.Playing);
        }
    }

    private void UpdateScoreUI()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.UpdateScoreUI();
        }
    }
    private void ResetPlayers()
    {
        Debug.Log("Resetear jugadores");
        p_health[] players = FindObjectsByType<p_health>(FindObjectsSortMode.None);
        Debug.Log("Jugadores encontrados: " + players.Length);
        var indices = new List<int> { 0, 1 };

        foreach (var p in players)
        {
            if (indices.Count == 0) break;

            int spawnIndex = indices[0];
            indices.RemoveAt(0);

            p.RespawnAt(spawnPoints[spawnIndex].position);
        }
    }

    private void ResetAmmoPickups()
    {
        foreach (var pickup in FindObjectsByType<AmmoPickup>(FindObjectsSortMode.None))
        {
            pickup.ResetPickup();
        }
    }
}