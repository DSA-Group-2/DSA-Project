using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{

    private float health;
    private float lerpTimer;

    private Enemy enemy; //la vida la guarda el Enemy

    [Header("Health Bar")]
    public float maxHealth = 100;
    public float chipSpeed = 2f;
    public Image frontHealthBar;
    public Image backHealthBar;
    public TextMeshProUGUI healthText;

    public float barHeight = 0.7f;     //altura de la barra
    public float barForward = 0.4f;    //cuánto sale hacia el jugador la barra de vida

    [Header("Show Bar")]
    public float duration = 3f;

    private float durationTimer; 


    void Start()
    {
        enemy = GetComponentInParent<Enemy>();
        maxHealth = enemy.health;
        health = maxHealth;
        durationTimer = duration; 
    }

    void Update()
    {
        health = Mathf.Clamp(enemy.health, 0, maxHealth);
        UpdateHealthUI();

        durationTimer += Time.deltaTime;
        GetComponent<Canvas>().enabled = durationTimer < duration || Vector3.Distance(Camera.main.transform.position, enemy.transform.position) < 3f;
        transform.rotation = Camera.main.transform.rotation; //Para que siempre podamos ver la barra de vida desde cualquier ángulo.
        //transform.position = enemy.transform.position + Vector3.up * 0.7f - Camera.main.transform.forward * 0.4f;
        transform.position = enemy.transform.position + Vector3.up * barHeight - Camera.main.transform.forward * barForward;
    }

    public void UpdateHealthUI()
    {
        // Debug.Log(health);
        float fillF = frontHealthBar.fillAmount;
        float fillB = backHealthBar.fillAmount;
        float hFraction = health / maxHealth;

        if (fillB > hFraction)
        {
            frontHealthBar.fillAmount = hFraction;
            backHealthBar.color = Color.white;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            backHealthBar.fillAmount = Mathf.Lerp(fillB, hFraction, percentComplete);
        }


        if (fillF < hFraction)
        {
            backHealthBar.color = Color.green;
            backHealthBar.fillAmount = hFraction;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            frontHealthBar.fillAmount = Mathf.Lerp(fillF, hFraction, percentComplete);
        }

        healthText.text = Mathf.Round(health) + "/" + Mathf.Round(maxHealth);
    }

    //Al recibir daño
    public void TakeDamage()
    {
        lerpTimer = 0f;
        durationTimer = 0;
    }
}