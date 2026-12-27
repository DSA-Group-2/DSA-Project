using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class PlayerLook : MonoBehaviour
{
    public Camera cam;
    private float xRotation = 0f;
    private float xSensitivity = 0.15f;
    private float ySensitivity = 0.15f;

    public void ProcessLook(Vector2 input)
    {
        float mouseX = input.x;
        float mouseY = input.y;
        //calculate camera rotation for looking up and down
        xRotation -= mouseY * ySensitivity;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f); //Limit the camera rotation to avoid flipping over

        //apply this to our camera transform
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        //rotate the player to look left and right
        transform.Rotate(Vector3.up * (mouseX) * xSensitivity);

    }

    public void SetSensitivity(float x, float y)
    {
        xSensitivity = x;
        ySensitivity = y;
    }
}
