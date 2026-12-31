using UnityEngine;

public class TarjetaSalida : Interactable
{
    public static bool conseguida = false;   //dice si el jugador ya tiene la tarjeta

    protected override void Interact()
    {
        conseguida = true;
        Destroy(gameObject);    //Cuando el jugador vence al enmigo final al coger la tarjeta, esta desaparece del escenario y se activa la puerta de salida
    }
}