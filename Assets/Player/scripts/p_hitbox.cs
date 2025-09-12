using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public enum HitboxType { Body, Head }
    public HitboxType hitboxType = HitboxType.Body;

    private p_health health;

    void Start()
    {
        health = GetComponent<p_health>();
        if (health == null)
        {
            Debug.LogError("Hitbox no pudo encontrar p_health en: " + gameObject.name);
        }
    }

    public void ApplyDamage(int baseDamage)
    {
        if (health == null)
        {
            Debug.LogWarning("Health es null en Hitbox");
            return;
        }

        int multiplier = (hitboxType == HitboxType.Head) ? 2 : 1;
        int finalDamage = baseDamage * multiplier;

        Debug.Log($"Aplicando daño: {finalDamage} ({hitboxType})");
        health.TakeDamage(finalDamage);
    }
}