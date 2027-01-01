using UnityEngine;

public class Candado : Interactable
{
    public static bool tieneLlave;      // la pone a true Llave.cs
    public static bool abierto;     

    public Transform puerta;        
    public float empuje = 2f; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tieneLlave = false;             // al empezar la partida, sin llave
        abierto = false;
        promptMessage = "Abrir candado";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void Interact()
    {
        if (abierto) return;                        // ya está quitado

        if (!tieneLlave)                            // sin llave
        {
            promptMessage = "Necesitas una llave";
            return;
        }

        abierto = true;
        gameObject.layer = LayerMask.NameToLayer("Default");   // ya no se puede apuntar

        foreach (Transform t in puerta.GetComponentsInChildren<Transform>())
        {
            if (t.name.StartsWith("Cadena") || t.name.StartsWith("Candado"))
                Caer(t.gameObject);
        }
    }

    void Caer(GameObject g)
    {
        if (g.GetComponent<Collider>() == null)
            g.AddComponent<BoxCollider>();          // hay que añadirle un collider para que no atraviese el suelo

        Rigidbody rb = g.AddComponent<Rigidbody>(); // hay que añadir rigidBody para que le afecta la gravedad

        Vector3 lado = (g.transform.position - transform.position).normalized;
        rb.AddForce(lado * empuje, ForceMode.Impulse);   // empujon hacia la direccion lado
    }
}
