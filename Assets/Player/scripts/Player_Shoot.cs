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

    private bool canShoot = true;
    private Transform currentSpawnPoint;

    private void Start()
    {
        if (avatar.IsMe)
            avatar.gameObject.layer = playerSelfLayer;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!avatar.IsMe)
            return;

        if (Input.GetKeyDown(KeyCode.Mouse0) && canShoot)
            Shoot();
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
        StartCoroutine(RespawnAfterDelay(2f));
    }

    IEnumerator RespawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        BroadcastRemoteMethod("Respawn");
    }

    [SynchronizableMethod]
    public void Respawn()
    {
        if (currentSpawnPoint != null && SpawnManager.Instance != null)
        {
            SpawnManager.Instance.ReturnSpawnPoint(currentSpawnPoint);
        }

        if (SpawnManager.Instance != null)
        {
            currentSpawnPoint = SpawnManager.Instance.GetRandomSpawnPoint();

            CharacterController controller = GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }

            transform.position = currentSpawnPoint.position;
            transform.rotation = currentSpawnPoint.rotation;

            if (controller != null)
            {
                controller.enabled = true;
            }
        }

        health = 100;

        Player_Move moveScript = GetComponentInParent<Player_Move>();
        if (moveScript != null)
        {
            moveScript.enabled = true;
        }

        canShoot = true;

        Debug.Log("Player Respawned at: " + transform.position);
    }
}