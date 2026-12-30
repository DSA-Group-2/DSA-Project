using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
public class PlayerLook : MonoBehaviour
{
    public Camera cam;
    private float xRotation = 0f;
    private float xSensitivity = 0.15f;
    private float ySensitivity = 0.15f;

    public float turnSpeed = 100f;   // grados por segundo
    private bool turning;
    private Quaternion bodyGoal;
    private Quaternion camGoal;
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

    void Update()
    {
        if (!turning) return;

        float step = turnSpeed * Time.deltaTime;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, bodyGoal, step);
        cam.transform.localRotation = Quaternion.RotateTowards(cam.transform.localRotation, camGoal, step);

        if (transform.rotation == bodyGoal && cam.transform.localRotation == camGoal)
            turning = false;
    }

    public void LookTowards(Vector3 target)
    {
        Vector3 goal = Quaternion.LookRotation(target - cam.transform.position).eulerAngles;
        bodyGoal = Quaternion.Euler(0f, goal.y, 0f);        // a los lados
        camGoal = Quaternion.Euler(goal.x, 0f, 0f);         // arriba y abajo
        xRotation = Mathf.DeltaAngle(0f, goal.x);
        turning = true;

    }
}
