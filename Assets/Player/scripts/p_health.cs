using System.Collections;
using System.Collections.Generic;
using Alteruna;
using UnityEngine;

public class p_health : AttributesSync
{
    [SynchronizableField] public int maxHealth = 2;
    [SynchronizableField] private int currentHealth;
    [SynchronizableField] public bool isDead;

    private Alteruna.Avatar avatar;
    private p_move movement;
    private Shooter shooter;

    void Start()
    {
        avatar = GetComponentInParent<Alteruna.Avatar>();

        if (avatar == null)
        {
            Debug.LogError("Avatar no encontrado");
            return;
        }

        if (!avatar.IsMe) return;

        movement = GetComponentInParent<p_move>();
        shooter = GetComponentInParent<Shooter>();

        if (avatar.IsOwner)
        {
            if (Multiplayer.Instance != null && Multiplayer.Instance.Me != null)
            {
                if (Multiplayer.Instance.Me.IsHost)
                {
                    gameObject.tag = "Player1";
                }
                else
                {
                    gameObject.tag = "Player2";
                }

                currentHealth = maxHealth;
                isDead = false;

                Debug.Log($"Jugador creado con tag: {gameObject.tag}");
            }
        }
    }

    public void TakeDamage(int finalDamage)
    {
        Debug.Log($"Recibiendo daño: {finalDamage}");

        if (isDead) return;

        currentHealth -= finalDamage;

        Debug.Log(gameObject.name + " recibió daño. Vida restante: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Debug.Log(gameObject.name + " ha muerto.");
        isDead = true;

        if (movement != null) movement.enabled = false;
        if (shooter != null) shooter.enabled = false;

        // Solo el host maneja la lógica del juego
        if (Multiplayer.Instance.Me.IsHost)
        {
            p_health[] players = FindObjectsByType<p_health>(FindObjectsSortMode.None);
            int winningPlayerIndex = -1;

            foreach (var player in players)
            {
                if (!player.isDead)
                {
                    if (player.CompareTag("Player1"))
                        winningPlayerIndex = 0;
                    else if (player.CompareTag("Player2"))
                        winningPlayerIndex = 1;
                    break;
                }
            }

            if (winningPlayerIndex != -1 && ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(winningPlayerIndex);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Intermedio);
            }
        }
    }
    public void RespawnAt(Vector3 position)
    {
        Debug.Log("Respawn");
        if (avatar == null || !avatar.IsOwner) return;
        Debug.Log("Respawn con avatar");

        transform.position = position;
        currentHealth = maxHealth;
        isDead = false;

        if (shooter != null) shooter.enabled = true;
        if (movement != null) movement.enabled = true;
    }
}