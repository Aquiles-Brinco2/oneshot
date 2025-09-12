using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Alteruna;

public class Shooter : MonoBehaviour
{
    public Transform FirePoint;
    public Transform Muzzle;
    public GameObject FireEffect;
    public GameObject HitEffect;
    public AudioSource FireSound;
    public float range = 500f;
    private p_health health;
    public bool canShoot = true;
    private Alteruna.Avatar avatar;

    void Start()
    {
        avatar = GetComponentInParent<Alteruna.Avatar>();

        if (avatar != null && !avatar.IsMe)
        {
            enabled = false;
            return;
        }

        health = GetComponentInParent<p_health>();
        if (health == null)
        {
            health = GetComponentInChildren<p_health>();
        }
    }

    void Update()
    {
        if (health != null && health.isDead)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (!canShoot)
                return;

            canShoot = false;
            FireSound.Play();
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 shootDirection = FirePoint.forward;

        if (FireEffect != null)
        {
            GameObject fire = Instantiate(FireEffect, Muzzle.position, Muzzle.rotation);
            Destroy(fire, 1f);
        }

        RaycastHit hit;
        if (Physics.Raycast(FirePoint.position, shootDirection, out hit, range))
        {
            Debug.DrawRay(FirePoint.position, shootDirection * hit.distance, Color.red, 1f);
            Debug.Log("Disparo impactó: " + hit.collider.name);

            if (HitEffect != null)
            {
                GameObject impact = Instantiate(HitEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 1f);
            }

            Hitbox hitbox = hit.collider.GetComponent<Hitbox>();
            if (hitbox != null)
            {
                Debug.Log("Hitbox encontrada en: " + hit.collider.name);
                hitbox.ApplyDamage(1);
            }
            else
            {
                Debug.Log("No se encontró Hitbox en: " + hit.collider.name);
            }
        }
        else
        {
            Debug.DrawRay(FirePoint.position, shootDirection * range, Color.yellow, 1f);
            Debug.Log("Disparo no impactó");
        }
    }
}