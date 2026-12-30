using System.Collections;
using UnityEngine;

public class AbrirCofre : Interactable
{
    public Animator animator;
    public GameObject monedas;           
    public ParticleSystem efectoMonedas; 
    public float cantidadMonedas = 50f;  

    [Header("Configuración")]
    public float retrasoRecoger = 0f; 

    private bool isOpen = false;
    private Inventory inventory;

    void Start()
    {
        if (string.IsNullOrEmpty(promptMessage))
            promptMessage = "Abrir cofre";

       
        inventory = FindAnyObjectByType<Inventory>();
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
    }
}