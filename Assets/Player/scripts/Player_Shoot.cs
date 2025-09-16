using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Alteruna;

public class Player_Shoot : AttributesSync
{
    [SynchronizableField] public int health = 100;
    [SerializeField] private int damage = 50;
    public Alteruna.Avatar avatar;

    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private int playerSelfLayer;

    [Header("Efectos")]
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private GameObject shootEffect;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip dieSound;
    [SerializeField] private AudioClip respawnSound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip headshotSound;
    [SerializeField] private AudioSource audioSource;

    [Header("Configuración de efectos")]
    [SerializeField] private float effectDuration = 2f;
    [Header("UI")]
    [SerializeField] private string reviveCanvasName = "ReviveCanvas";
    public GameObject reviveCanvas;

    private bool canShoot = true;
    private Transform currentSpawnPoint;

    private void Start()
    {
        if (avatar.IsMe)
            avatar.gameObject.layer = playerSelfLayer;
        FindReviveCanvas();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!avatar.IsMe)
            return;

        if (Input.GetKeyDown(KeyCode.Mouse0) && canShoot)
            Shoot();

        Player_Respawn respawnScript = GetComponent<Player_Respawn>();
        if (respawnScript != null && respawnScript.lives > 0)
        {
            if (health <= 0 && Input.GetKeyDown(KeyCode.F))
            {
                Respawn();
            }
        }
    }
    void Shoot()
    {
        canShoot = false;

        PlayShootSound();
        CreateShootEffect();

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit,
                Mathf.Infinity, playerLayer))
        {
            Player_Shoot playerShoot = hit.transform.GetComponentInChildren<Player_Shoot>();
            if (playerShoot != null)
            {
                if (hit.collider.CompareTag("Head"))
                {
                    PlayHeadshotSound();
                    playerShoot.BroadcastRemoteMethod("Die");
                }
                else
                {
                    playerShoot.Hit(damage);
                }
            }

            if (explosionEffect != null)
            {
                GameObject effect = Instantiate(explosionEffect, hit.point, Quaternion.identity);
                Destroy(effect, effectDuration);
            }
        }
    }

    public void EnableShooting()
    {
        canShoot = true;
    }

    public void DisableShooting()
    {
        canShoot = false;
    }

    void PlayShootSound()
    {
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
        else if (shootSound != null)
        {
            AudioSource.PlayClipAtPoint(shootSound, transform.position);
        }
    }

    void PlayHeadshotSound()
    {
        if (headshotSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(headshotSound);
        }
        else if (headshotSound != null)
        {
            AudioSource.PlayClipAtPoint(headshotSound, transform.position);
        }
    }

    void CreateShootEffect()
    {
        GameObject effect = null;

        if (shootEffect != null && shootPoint != null)
        {
            effect = Instantiate(shootEffect, shootPoint.position, shootPoint.rotation);
        }
        else if (shootEffect != null)
        {
            effect = Instantiate(shootEffect, transform.position, transform.rotation);
        }

        if (effect != null)
        {
            Destroy(effect, effectDuration);
        }
    }

    public void Hit(int damageTaken)
    {
        Debug.Log("Hit");
        health -= damageTaken;

        PlayHitSound();

        if (health <= 0)
        {
            BroadcastRemoteMethod("Die");
        }
    }

    void PlayHitSound()
    {
        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
        else if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }
    }

    [SynchronizableMethod]
    void Die()
    {
        Debug.Log("Player Died");

        PlayDieSound();

        Player_Move moveScript = GetComponentInParent<Player_Move>();
        if (moveScript != null)
        {
            moveScript.enabled = false;
        }

        DisableShooting();
        Player_Respawn respawnScript = GetComponentInParent<Player_Respawn>();
        if (avatar.IsMe && reviveCanvas != null && respawnScript.lives > 1)
        {
            reviveCanvas.SetActive(true);
        }
        else reviveCanvas.SetActive(false);
    }

    void PlayDieSound()
    {
        if (dieSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(dieSound);
        }
        else if (dieSound != null)
        {
            AudioSource.PlayClipAtPoint(dieSound, transform.position);
        }
    }


    [SynchronizableMethod]
    public void Respawn()
    {
        if (reviveCanvas != null)
        {
            reviveCanvas.SetActive(false);
        }

        Player_Move moveScript = GetComponentInParent<Player_Move>();
        if (moveScript != null)
        {
            moveScript.enabled = true;
        }

        EnableShooting();

        health = 100;

        PlayRespawnSound();

        Debug.Log("Player Respawned");
    }

    void PlayRespawnSound()
    {
        if (respawnSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(respawnSound);
        }
        else if (respawnSound != null)
        {
            AudioSource.PlayClipAtPoint(respawnSound, transform.position);
        }
    }

    private void FindReviveCanvas()
    {
        Canvas[] allCanvases = Resources.FindObjectsOfTypeAll<Canvas>();

        foreach (Canvas canvas in allCanvases)
        {
            Transform reviveCanvasTransform = canvas.transform.Find(reviveCanvasName);
            if (reviveCanvasTransform != null)
            {
                reviveCanvas = reviveCanvasTransform.gameObject;
                Debug.Log("ReviveCanvas encontrado: " + reviveCanvas.name);
                break;
            }
        }

        if (reviveCanvas == null)
        {
            Debug.LogWarning("No se encontró el ReviveCanvas con nombre: " + reviveCanvasName);
        }
    }
}