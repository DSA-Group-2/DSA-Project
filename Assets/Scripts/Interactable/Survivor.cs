using UnityEngine;
using TMPro;

public class Survivor : Interactable
{
    [System.Serializable]
    public class Choice
    {
        public string text;         // mi respuesta
        public int next;            // a que frase salta
    }

    [System.Serializable]
    public class Node
    {
        public string line;         // frase del superviviente
        public Choice[] choices;    // mis respuestas
    }

    public GameObject panel;            // mis respuestas en pantalla
    public GameObject bubble;           // bocadillo del superviviente
    public TextMeshProUGUI lineText;    // texto del bocadillo
    public GameObject[] buttons;
    public Node[] nodes;                // la conversación entera

    private int current;                // en que frase estoy
    private InputManager input;         // controles del jugador
    private PlayerLook look;            // cámara del jugador

    void Start()
    {
        promptMessage = "Hablar";
        panel.SetActive(false);         // al inicio se esconde todo
        bubble.SetActive(false);
        input = FindAnyObjectByType<InputManager>();
        look = input.GetComponent<PlayerLook>();
    }

    void Update()
    {
        if (bubble.activeSelf)          // cuando el bocadillo esta activo te sigue con la mirada (camara). ultima linea
            bubble.transform.rotation = Camera.main.transform.rotation;
    }

    protected override void Interact()
    {
        bubble.SetActive(true);         
        look.LookTowards(bubble.transform.position);
        Show(0);
    }

    void Show(int i)
    {
        CancelInvoke();
        current = i;
        Node node = nodes[i];
        bool hasChoices = node.choices.Length > 0;

        lineText.text = node.line;
        panel.SetActive(hasChoices);
        input.enabled = !hasChoices;        // quieto mientras elijo

        for (int c = 0; c < buttons.Length; c++)
        {
            bool used = c < node.choices.Length;    // respuesta para este boton?
            buttons[c].SetActive(used);
            if (used)
                buttons[c].GetComponentInChildren<TextMeshProUGUI>().text = node.choices[c].text;
        }

        if (!hasChoices)
            Invoke(nameof(Close), 3f);      // cierra la ultima frase al cabo de 3s si no hay más respuestas, si no se llama a choose
    }

    public void Choose(int c)
    {
        int next = nodes[current].choices[c].next;
        if (next == -1)         // ultima
            Close();
        else
            Show(next);
    }

    void Close()
    {
        panel.SetActive(false);
        bubble.SetActive(false);
        input.enabled = true;
    }
}