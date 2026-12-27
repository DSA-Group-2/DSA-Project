using UnityEngine;

public class ExtintorFumes : Interactable
{
    private ParticleSystem smoke;
    private bool used;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        smoke = GetComponentInChildren<ParticleSystem>();
        promptMessage = "Usar extintor";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void Interact()
    {
        if (used) return;
        used = true;
        smoke.Play();  
        promptMessage = "Extintor gastado";
    }
}
