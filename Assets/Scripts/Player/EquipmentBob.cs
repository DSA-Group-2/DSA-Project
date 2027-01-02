using UnityEngine;

public class EquipmentBob : MonoBehaviour
{
    public Transform player;

    [Header("Movimiento al caminar")]
    public float bobSpeed = 8f;
    public float bobAmount = 0.025f;

    [Header("Respiracion")]
    public float breathingSpeed = 2f;
    public float breathingAmount = 0.005f;

    public float smooth = 10f;

    private Vector3 originalPosition;
    private Vector3 lastPlayerPosition;
    private float timer;

    void Start()
    {
        originalPosition = transform.localPosition;
        lastPlayerPosition = player.position;
    }

    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;

        Vector3 movement = player.position - lastPlayerPosition;
        lastPlayerPosition = player.position;

        movement.y = 0f;

        float speed = movement.magnitude / Time.deltaTime;

        Vector3 targetPosition = originalPosition;

        if (speed > 0.1f)
        {
            // Aumenta el balanceo al correr
            float multiplier = Mathf.Clamp(speed / 4f, 0.5f, 2f);

            timer += Time.deltaTime * bobSpeed * multiplier;

            targetPosition.x +=
                Mathf.Sin(timer) * bobAmount * multiplier;

            targetPosition.y +=
                Mathf.Cos(timer * 2f) * bobAmount * multiplier;
        }
        else
        {
            // Movimiento suave al estar quieto
            timer = 0f;

            targetPosition.y +=
                Mathf.Sin(Time.time * breathingSpeed)
                * breathingAmount;
        }

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * smooth
        );
    }
}