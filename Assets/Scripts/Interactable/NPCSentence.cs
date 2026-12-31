using UnityEngine;
using TMPro;

public class NPCSentence : Interactable
{
    public string line;         // frase del superviviente

    public GameObject bubble;           // bocadillo del superviviente
    public TextMeshProUGUI lineText;    // texto del bocadillo
    public string[] lines;              // las frases, en orden

    private int current;                // en que frase estoy


    private InputManager input;         // controles del jugador
    private PlayerLook look;            // cámara del jugador

    void Start()
    {
        promptMessage = "Hablar";
        bubble.SetActive(false);
        input = FindAnyObjectByType<InputManager>();
        //look = input.GetComponent<PlayerLook>();
    }

    void Update()
    {
        if (bubble.activeSelf)          // cuando el bocadillo esta activo te sigue con la mirada (camara). ultima linea
            bubble.transform.rotation = Camera.main.transform.rotation;
    }

    protected override void Interact()
    {
        CancelInvoke();                         // por si quedaba un cierre pendiente
        bubble.SetActive(true);
        if (current == 0)
        {
            //look.LookTowards(bubble.transform.position);
        }
        lineText.text = lines[current];         // dice la frase que toca

        if (current < lines.Length - 1)         // si no es la última...
            current++;                          // ...la próxima vez, la siguiente

        Invoke(nameof(Close), 3f);              // a los 3 segundos se cierra
    }

    void Close()
    {
        bubble.SetActive(false);
        input.enabled = true;
    }
}