using UnityEngine;

public class Llave : Interactable
{
    void Start()
    {
        promptMessage = "Coger llave";
    }

    protected override void Interact()
    {
        Candado.tieneLlave = true;   // apunta que ya tienes la llave
        Destroy(gameObject);         // la llave desaparece del suelo
    }
}