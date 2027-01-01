using UnityEngine;
using UnityEngine.UI;

public class DoorBasement : Interactable
{
    public Transform destino;      // objeto vaico donde apareces
    public Image fundido;          // imagen negra a pantalla completa
    public float duracion = 0.5f;  // segundos de cada fundido
    private InputManager input;

    private float timer = -1f;     // -1 no hay viaje en marcha
    private bool movido;           // ya te he movido o no

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frameo
    void Update()
    {
        if (timer < 0) return;  // una funcion normal se ejectua en un solo frame, para evitasrme un IEnumerator usamos temporizadores en funciones "simples"
        timer += Time.deltaTime;        // si el timer es -1 hacemos pasar el tiempo, no ocurre nada

        if (timer < duracion)
        {
            fundido.color = new Color(0, 0, 0, timer / duracion);
        }
        else if (!movido)
        {
            fundido.color = new Color(0, 0, 0, 1);
            Teleport();
            movido = true;
        }
        else if (timer < duracion * 2)
        {
            fundido.color = new Color(0, 0, 0, 1 - (timer - duracion) / duracion);
        }
        else
        {
            fundido.color = new Color(0, 0, 0, 0);
            input.enabled = true;
            timer = -1f;
        }
    }

    protected override void Interact()
    {
        timer = 0f;
        movido = false;
    }

    void Teleport()
    {// aqui no es inputManager, la poscion del player la guarda el cc
        input = FindAnyObjectByType<InputManager>();
        input.enabled = false;
        CharacterController cc = input.GetComponent<CharacterController>();
        cc.enabled = false;
        input.transform.position = destino.position;
        input.transform.rotation = destino.rotation;
        cc.enabled = true;
        input.enabled = true;

    }
}
