using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class KeypadBasement : Interactable
{
    [SerializeField] private Renderer[] luces;   
    [SerializeField] private Renderer luzEstado;  
    [SerializeField] private Interactable[] hojas;   // Hoja_Der y Hoja_Izq

    private int[] codigos = { 7, 3, 9, 0 };
    private int pos;

    private bool isOpen;      // teclado en uso

    private bool fallo;           // si alguna de las teclas estaba mal
    private bool abierta;         // si ya has acertado el código
    private float bloqueo = -1f;  // segundos de bloqueo que quedan (-1 = no bloqueado)

    private Color naranja = new Color(1f, 0.5f, 0f);


    void Start()
    {
        promptMessage = "Escribir codigo";
        SetOpen(false);
        Reiniciar();                         // las 5 luces en blanco
    }

    void Update()
    {
        float distance = Vector3.Distance(Camera.main.transform.position, transform.position);
        if (isOpen && distance > 7f)
            SetOpen(false);

        if (bloqueo >= 0)                 
        {
            bloqueo -= Time.deltaTime;       // descuenta el tiempo si esta bloqueada
            if (bloqueo < 0)        
                Reiniciar();                
        }
    }

    protected override void Interact()
    {
        SetOpen(true);
    }

    void SetOpen(bool open)
    {
        isOpen = open;
        if (!abierta)  // dentro del if pk si hemos acertado la luz verde ya no se ira ni se reiniciará
            Reiniciar();
        gameObject.layer = LayerMask.NameToLayer(open ? "Default" : "Interactable");   // si open==true es default. hay que cambiar la layer a default pk si no la maq. tapa los productos
        foreach (KeyButton p in GetComponentsInChildren<KeyButton>())   // activar todos los hijso (botones)
            p.GetComponent<Collider>().enabled = open;
    }

    public void Pulsar(int digito)
    {
        if (bloqueo >= 0 || abierta) return;      // bloqueado o ya abierto no hace nada

        if (digito != codigos[pos])     
            fallo = true;                         // lo apunto pero sigo

        Pintar(luces[pos], naranja);              // enciende la lucecita de esta tecla
        pos++;

        if (pos == codigos.Length)                // ya hay 4 teclas
        {
            if (fallo)
            {
                Pintar(luzEstado, Color.red);
                bloqueo = 1f;                     // 1 segundo sin poder teclear
            }
            else                                  // código correcto
            {
                Pintar(luzEstado, Color.green);
                abierta = true;
                BossDoor.codeOk = true;           // avisa a la puerta
            }
        }
    }

    void Reiniciar()
    {
        pos = 0;
        fallo = false;
        bloqueo = -1f;
        foreach (Renderer r in luces)
            Pintar(r, Color.white);
        Pintar(luzEstado, Color.white);
    }

    void Pintar(Renderer r, Color c)
    {
        if (r == null) return;
        r.material.color = c;
        r.material.EnableKeyword("_EMISSION");
        r.material.SetColor("_EmissionColor", c);
    }
}