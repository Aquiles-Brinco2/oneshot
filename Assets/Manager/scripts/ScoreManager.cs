using UnityEngine;
using Alteruna;
using TMPro;
using UnityEngine.UI;

public class ScoreManager : AttributesSync
{
    public static ScoreManager Instance;

    [Header("Scores")]
    [SynchronizableField] public int scoreA = 0;
    [SynchronizableField] public int scoreB = 0;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI winnerText;
    public GameObject gameOverCanvas;

    [Header("Game Settings")]
    public int maxRounds = 5;
    [SynchronizableField] private int currentRound = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateScoreUI();
        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);
    }

    // Método para agregar puntos (solo debe ser llamado por el host)
    public void AddScore(int playerIndex, int points = 1)
    {
        if (!Multiplayer.Instance.Me.IsHost) return;

        if (playerIndex == 0)
        {
            scoreA += points;
        }
        else if (playerIndex == 1)
        {
            scoreB += points;
        }

        Commit();
        CheckGameOver();
        UpdateScoreUI();
    }

    // Método para incrementar la ronda
    public void NextRound()
    {
        if (!Multiplayer.Instance.Me.IsHost) return;

        currentRound++;
        Commit();
        UpdateScoreUI();

        if (currentRound > maxRounds)
        {
            CheckGameOver();
        }
    }

    // Verificar si el juego ha terminado
    private void CheckGameOver()
    {
        if (!Multiplayer.Instance.Me.IsHost) return;

        // Verificar si algún jugador alcanzó la mayoría de rondas
        int roundsToWin = Mathf.CeilToInt(maxRounds / 2f);

        if (scoreA >= roundsToWin || scoreB >= roundsToWin || currentRound > maxRounds)
        {
            GameManager.Instance.SetState(GameState.GameOver);
            ShowGameOver();
        }
    }

    // Mostrar pantalla de game over
    [SynchronizableMethod]
    public void ShowGameOver()
    {
        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(true);

            string winner = "";
            if (scoreA > scoreB)
                winner = "Jugador A";
            else if (scoreB > scoreA)
                winner = "Jugador B";
            else
                winner = "Empate";

            winnerText.text = $"Ganador: {winner}\nFinal: {scoreA} - {scoreB}";
        }
    }

    // Resetear scores para nueva partida
    public void ResetScores()
    {
        if (!Multiplayer.Instance.Me.IsHost) return;

        scoreA = 0;
        scoreB = 0;
        currentRound = 1;
        Commit();

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);

        UpdateScoreUI();
    }

    // Actualizar UI de score
    public void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Jugador A: {scoreA} - Jugador B: {scoreB}";
        }

        if (roundText != null)
        {
            roundText.text = $"Ronda {currentRound}/{maxRounds}";
        }
    }


    // Propiedades públicas para acceder a los scores
    public int ScoreA => scoreA;
    public int ScoreB => scoreB;
    public int CurrentRound => currentRound;
}