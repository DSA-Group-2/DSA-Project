using UnityEngine;

public class PuertaSalida : Interactable
{
    public GameObject panelPassed;
    public Transform otraHoja;
    public float openDistance = 1f;    
    public float speed = 0.7f;          

    private bool isOpen;
    private Vector3 openPos;
    private Vector3 otraOpenPos;

    void Start()
    {
        openPos = transform.localPosition + Vector3.right * openDistance;
        otraOpenPos = otraHoja.localPosition + Vector3.left * openDistance;   
    }

    void Update()
    {
        if (isOpen == false)
        {
            promptMessage = TarjetaSalida.conseguida ? "Use exit card" : "You need the exit card";
            return;  
        }

        transform.localPosition = Vector3.MoveTowards(transform.localPosition, openPos, speed * Time.deltaTime);
        otraHoja.localPosition = Vector3.MoveTowards(otraHoja.localPosition, otraOpenPos, speed * Time.deltaTime);

        if (transform.localPosition == openPos)    
        {
            panelPassed.SetActive(true);
            FindAnyObjectByType<InputManager>().enabled = false;
            Time.timeScale = 0f;
        }
    }

    protected override void Interact()
    {
        if (TarjetaSalida.conseguida) isOpen = true;
    }
}