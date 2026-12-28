using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.Networking;           // para hablar con el servidor


[System.Serializable]
public class ShopUser { public float dinero; }
public class VendingMachine : Interactable
{
    public TextMeshProUGUI coinsText;

    public float coins;
    //public string uri = "http://localhost:8080/dsaApp";  // por ahora (he tenido que crear tunel)
    [System.NonSerialized] public string uri = "https://dsa2.upc.edu/dsaApp";  
    public string username = "ElChavalPeca";   // de prueba

    // get para leer las monedas que tiene el usuario. (maquina)
    // post para comprar. (producto)

    private bool isOpen;        // compra activa si true
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
        promptMessage = "Comprar";
        SetOpen(false);
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(Camera.main.transform.position, transform.position);
        if (isOpen && distance > 7f)            // se cierra la compra cuando te alejas
            SetOpen(false);
    }

    protected override void Interact()
    {
        SetOpen(true);

        // The correct website page.
        StartCoroutine(GetRequest(uri + "/user/" + username));
    }

    void SetOpen(bool open)
    {
        isOpen = open;
        coinsText.gameObject.SetActive(open);
        coinsText.text = "Monedas: " + coins;
        gameObject.layer = LayerMask.NameToLayer(open ? "Default" : "Interactable");            // hay que cambiar la layer a default pk si no la maq. tapa los productos
        foreach (ShopProduct p in transform.parent.GetComponentsInChildren<ShopProduct>())
            p.GetComponent<Collider>().enabled = open;          // a cada objeto le enciendo el collider si nos ponemos a comprar
    }

    IEnumerator GetRequest(string uri)  // https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/networking/unitywebrequest/get
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {

                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    Debug.Log(pages[page] + ":\nReceived: " + webRequest.downloadHandler.text);
                    coins = JsonUtility.FromJson<ShopUser>(webRequest.downloadHandler.text).dinero;
                    coinsText.text = "Monedas: " + coins;
                    break;
            }
        }
    }

    public void LoadCoins()
    {
        StartCoroutine(GetRequest(uri + "/user/" + username));
    }
}
