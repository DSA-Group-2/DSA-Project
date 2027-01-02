using System.Collections.Generic;
using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    public float explosionDelay = 3f;
    public float explosionRadius = 4f;
    public float damage = 40f;
    public GameObject explosionEffect;
    public GameObject smokeEffect;
    public AudioClip explosionSound;

    void Start()
    {
        Invoke(nameof(Explode), explosionDelay);
    }

    void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(
            transform.position, explosionRadius);

        HashSet<Enemy> damagedEnemies = new HashSet<Enemy>();

        foreach (Collider col in colliders)
        {
            Enemy enemy = col.GetComponentInParent<Enemy>();

            if (enemy != null &&
                enemy.type == EnemyType.Zombie &&
                enemy.health > 0 &&
                damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
                Debug.Log(enemy.name + " - Vida restante: " + enemy.health);
            }
        }

        Debug.Log("Granada explotada");

        if (explosionEffect != null)
        {
            Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );
        }

        if (smokeEffect != null)
        {
            Instantiate(
                smokeEffect,
                transform.position,
                Quaternion.identity
            );
        }

        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(
                explosionSound,
                transform.position,
                0.7f
            );
        }
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            float distance = Vector3.Distance(
                transform.position,
                player.transform.position
            );

            if (distance < 10f)
            {
                CameraShake shake =
                    player.GetComponentInChildren<CameraShake>();

                if (shake != null)
                {
                    float intensity = 0.08f * (1f - distance / 10f);

                    shake.Shake(intensity, 0.25f);
                }
            }
        }

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, explosionRadius);
    }
}