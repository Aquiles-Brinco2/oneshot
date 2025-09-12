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
    [SerializeField] private AudioSource audioSource;

    [Header("UI")]
    [SerializeField] private string reviveCanvasName = "ReviveCanvas"; 
    private GameObject reviveCanvas;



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
        
        if (health <= 0 && Input.GetKeyDown(KeyCode.F))
        {
            Respawn();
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
                playerShoot.Hit(damage);
            }

            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, hit.point, Quaternion.identity);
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

    void CreateShootEffect()
    {
        if (shootEffect != null && shootPoint != null)
        {
            Instantiate(shootEffect, shootPoint.position, shootPoint.rotation);
        }
        else if (shootEffect != null)
        {
            Instantiate(shootEffect, transform.position, transform.rotation);
        }
    }

    public void Hit(int damageTaken)
    {
        Debug.Log("Hit");
        health -= damageTaken;

        if (health <= 0)
        {
            BroadcastRemoteMethod("Die");
        }
    }

    [SynchronizableMethod]
    void Die()
    {
        Debug.Log("Player Died");
        Player_Move moveScript = GetComponentInParent<Player_Move>();
        if (moveScript != null)
        {
            moveScript.enabled = false;
        }
        
        DisableShooting();
        
        if (avatar.IsMe && reviveCanvas != null)
        {
            reviveCanvas.SetActive(true);
        }
    }

    IEnumerator RespawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        BroadcastRemoteMethod("Respawn");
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


        Debug.Log("Player Respawned");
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