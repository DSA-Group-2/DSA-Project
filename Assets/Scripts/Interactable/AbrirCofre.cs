using System.Collections;
using TMPro;
using UnityEngine;

public class AbrirCofre : Interactable
{
    public Animator animator;
    public GameObject monedas;           
    public ParticleSystem efectoMonedas; 
    public float cantidadMonedas = 50f;  // 50 oro, 30 plata, 15 bronce

    [Header("Configuración")]
    public float retrasoRecoger = 0.1f;

    [Header("Texto flotante (+X)")]
    public TextMeshProUGUI textoGanancia;
    public Color colorTexto = Color.yellow; // dorado, plateado o bronce
    public float duracionTexto = 1.2f;
    public float distanciaSubida = 60f;   

    private bool isOpen = false;
    private Inventory inventory;

    void Start()
    {
        if (string.IsNullOrEmpty(promptMessage))
            promptMessage = "Abrir cofre";

        inventory = FindAnyObjectByType<Inventory>();

        if (textoGanancia != null)
            textoGanancia.gameObject.SetActive(false);
    }

    protected override void Interact()
    {
        if (isOpen) return;
        isOpen = true;

        animator.SetTrigger("Abrir");
        promptMessage = "";

        StartCoroutine(RecogerMonedasRoutine());
    }

    IEnumerator RecogerMonedasRoutine()
    {
        yield return new WaitForSeconds(retrasoRecoger);

        if (efectoMonedas != null)
            efectoMonedas.Play();

        if (monedas != null)
            monedas.SetActive(false);

        if (inventory != null)
            inventory.coins += cantidadMonedas;

        if (textoGanancia != null)
            StartCoroutine(MostrarTextoGanancia());
    }

    IEnumerator MostrarTextoGanancia()
    {
        textoGanancia.gameObject.SetActive(true);
        textoGanancia.text = "+" + cantidadMonedas;
        textoGanancia.color = new Color(colorTexto.r, colorTexto.g, colorTexto.b, 1f);

        RectTransform rt = textoGanancia.rectTransform;
        Vector2 posInicial = rt.anchoredPosition;
        Vector2 posFinal = posInicial + new Vector2(0, distanciaSubida);

        float tiempo = 0f;
        while (tiempo < duracionTexto)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracionTexto;

            rt.anchoredPosition = Vector2.Lerp(posInicial, posFinal, t);

            float alpha = Mathf.Lerp(1f, 0f, t);
            textoGanancia.color = new Color(colorTexto.r, colorTexto.g, colorTexto.b, alpha);

            yield return null;
        }

        rt.anchoredPosition = posInicial;
        textoGanancia.gameObject.SetActive(false);
    }
}