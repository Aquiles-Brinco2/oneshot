using System.Collections;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public float cooldownTime = 5f;

    public GameObject readyEffect;
    public GameObject cooldownEffect;
    bool isOnCooldown = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isOnCooldown)
            return;

        Player_Shoot playerShoot = other.GetComponentInChildren<Player_Shoot>();
        if (playerShoot != null && playerShoot.avatar.IsMe)
        {
            playerShoot.EnableShooting();

            StartCoroutine(Cooldown());
        }
    }

    IEnumerator Cooldown()
    {
        isOnCooldown = true;
        if (readyEffect != null) readyEffect.SetActive(false);
        if (cooldownEffect != null) cooldownEffect.SetActive(true);

        yield return new WaitForSeconds(cooldownTime);

        if (readyEffect != null) readyEffect.SetActive(true);
        if (cooldownEffect != null) cooldownEffect.SetActive(false);

        isOnCooldown = false;
    }

    public void ResetPickup()
    {
        isOnCooldown = false;
    }
}