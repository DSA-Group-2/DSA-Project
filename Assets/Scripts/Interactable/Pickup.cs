using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;


public class Pickup : Interactable
{
    public string id;
    public string uri = "http://localhost:8080/dsaApp";  // por ahora (he tenido que crear tunel)
    public string username = "ElChavalPeca";   // de prueba
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        promptMessage = "Coger objeto";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void Interact()
    {
        Inventory inv = FindAnyObjectByType<Inventory>();       // sirve para buscar el objeto en la escena y guardarlo en una variable
        inv.Add(id);            // suma 1 a ese objeto
        StartCoroutine(Upload());
    }

    IEnumerator Upload()  // https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/networking/unitywebrequest/post
    {
        string url = uri + "/user/" + username + "/item/" + id + "/poner";
        string json = "{\"username\":\"" + username + "\",\"item\":\"" + id + "\"}";
        using (UnityWebRequest www = UnityWebRequest.Post(url, json, "application/json"))
        {
            yield return www.SendWebRequest();      // sigo cuando conteste el server

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log("cogido con exito");
                Destroy(gameObject);    // desaparece del suelo (lo tenemos en el inventario, lo hemos cogido)
            }
        }
    }
}
