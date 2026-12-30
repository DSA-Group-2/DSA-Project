using UnityEngine;

public class SoltarTarjeta : MonoBehaviour
{
    public GameObject tarjeta;
    private Enemy enemy;
    private bool soltada = false;

    void Start()
    {
        enemy = GetComponent<Enemy>();
        TarjetaSalida.conseguida = false;   //Al iniciar el juego, la tarjeta no se ha conseguido
    }

    void Update()
    {
        if (soltada == false && enemy.health <= 0)
        {
            soltada = true;     //Una vez muere el enemigo final, la tarjeta aparece en el escenario y no se puede volver a soltar
            Instantiate(tarjeta, transform.position + transform.forward, Quaternion.identity);
        }
    }
}