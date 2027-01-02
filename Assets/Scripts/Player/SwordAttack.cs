using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwordAttack : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject swordInHand;
    public Camera playerCamera;

    [Header("Ataque")]
    public float damage = 25f;
    public float attackRange = 3f;
    public float attackCooldown = 0.6f;

    [Header("Efectos")]
    public AudioClip swingSound;
    public AudioClip hitSound;
    public GameObject hitEffect;
    private bool isAttacking;
    private Quaternion originalRotation;

    private InputManager input;

    void Start()
    {
        input = GetComponent<InputManager>();
        originalRotation = swordInHand.transform.localRotation;
    }

    void Update()
    {
        // No atacar con el inventario abierto
        if (input != null && !input.enabled) return;

        // Solo atacar si la espada está equipada
        if (!swordInHand.activeInHierarchy) return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            !isAttacking)
        {
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        isAttacking = true;

        if (swingSound != null)
        {
            AudioSource.PlayClipAtPoint(
                swingSound,
                playerCamera.transform.position,
                0.6f
            );
        }

        // Rotación de la espada durante el golpe
        Quaternion attackRotation =
            originalRotation * Quaternion.Euler(20, -60, 70);

        float elapsed = 0f;

        // Movimiento de ataque
        while (elapsed < 0.15f)
        {
            elapsed += Time.deltaTime;

            swordInHand.transform.localRotation =
                Quaternion.Slerp(
                    originalRotation,
                    attackRotation,
                    elapsed / 0.15f
                );

            yield return null;
        }

        // Aplicar daño
        if (swordInHand.activeInHierarchy &&
            (input == null || input.enabled))
        {
            HitEnemy();
        }

        elapsed = 0f;

        // Volver a la posición original
        while (elapsed < 0.25f)
        {
            elapsed += Time.deltaTime;

            swordInHand.transform.localRotation =
                Quaternion.Slerp(
                    attackRotation,
                    originalRotation,
                    elapsed / 0.25f
                );

            yield return null;
        }

        swordInHand.transform.localRotation = originalRotation;

        yield return new WaitForSeconds(
            Mathf.Max(0f, attackCooldown - 0.4f)
        );

        isAttacking = false;
    }

    void HitEnemy()
    {
        RaycastHit[] hits = Physics.RaycastAll(
            playerCamera.transform.position,
            playerCamera.transform.forward,
            attackRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        System.Array.Sort(hits,
            (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            // Ignorar los colliders del propio jugador
            if (hit.transform.IsChildOf(transform))
                continue;

            Enemy enemy = hit.collider.GetComponentInParent<Enemy>();

            if (enemy != null && enemy.health > 0)
            {
                enemy.TakeDamage(damage);

                if (hitSound != null)
                {
                    AudioSource.PlayClipAtPoint(
                        hitSound,
                        hit.point,
                        0.8f
                    );
                }

                if (hitEffect != null)
                {
                    Instantiate(
                        hitEffect,
                        hit.point + hit.normal * 0.02f,
                        Quaternion.LookRotation(hit.normal)
                    );
                }

                Debug.Log("Golpe con espada. Vida restante: "
                    + enemy.health);
            }

            // No atravesar paredes ni otros obstáculos
            break;
        }
    }
}