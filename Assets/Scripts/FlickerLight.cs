using UnityEngine;

public class FlickerLight : MonoBehaviour
{
    [SerializeField] private float minTime = 0.05f;
    [SerializeField] private float maxTime = 0.4f;

    private Light lamp;
    private float nextChange;

    void Awake()
    {
        lamp = GetComponent<Light>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time < nextChange) return;     // si aun no ha pasado el tiempo suficiente espera

        lamp.enabled = !lamp.enabled;           // cambia el estado de la luz
        nextChange = Time.time + Random.Range(minTime, maxTime);        // actualiza el siguiente cambio, a un valor entre el min y max
    }
}
