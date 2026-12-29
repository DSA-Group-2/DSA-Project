using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ShopProduct : Interactable
{
    private string productId;
    private VendingMachine machine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()   // para que el nombre de la tienda coincida con el modelo child de maquina
    {
        string[] parts = name.Split('_');
        productId = parts[0];
        promptMessage = "Comprar " + parts[1];
        machine = transform.parent.GetComponentInChildren<VendingMachine>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    protected override void Interact()
    {
        StartCoroutine(Upload());
    }

    IEnumerator Upload()  // https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/networking/unitywebrequest/post
    {
        string json = "{\"dni\":\"" + machine.username + "\",\"productList\":{\"" + productId + "\":1}}";
        using (UnityWebRequest www = UnityWebRequest.Post(machine.uri + "/user/order", json, "application/json"))
        {
            yield return www.SendWebRequest();      // sigo cuando conteste el server

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
                machine.coinsText.text = "Sin conexión";
            }
            else
            {
                Debug.Log("Comprado: " + productId);
                machine.LoadCoins();            // para sobreescribir las monedas
                StartCoroutine(Drop());         // empieza la animación de caer objeto
            }
        }
    }

    IEnumerator Drop()          // una función que permite parar y seguir luego
    {
        // copia del producto: el original se queda en la balda
        GameObject copy = Instantiate(gameObject, transform.parent);        // crear copia del objeto comprado
        Destroy(copy.GetComponent<ShopProduct>());      // quitarle este script, no lo borra
        Pickup pick = copy.AddComponent<Pickup>();              // hay que añadirle el script pickup antes de tirarlo
        pick.id = productId;                                    
        pick.promptMessage = "Coger producto";
        copy.layer = LayerMask.NameToLayer("Interactable");      // la layer interactable
        copy.GetComponent<Collider>().enabled = true;            // el collider encendido

        Vector3 front = transform.localPosition;        // posición de balda hacia delante
        front.z = 0.28f;
        Vector3 tray = transform.parent.Find("Punto_Bandeja").localPosition;    // balda final, find busca la posción del hijo

        // primero sale hacia delante
        while (copy.transform.localPosition != front)
        {
            copy.transform.localPosition = Vector3.MoveTowards(copy.transform.localPosition, front, 0.3f * Time.deltaTime);
            yield return null;      // espera un frame
        }

        float speed = 0f;
        while (copy.transform.localPosition != tray)
        {
            speed += 9.8f * Time.deltaTime;
            copy.transform.localPosition = Vector3.MoveTowards(copy.transform.localPosition, tray, speed * Time.deltaTime);
            yield return null;
        }
    }

}
