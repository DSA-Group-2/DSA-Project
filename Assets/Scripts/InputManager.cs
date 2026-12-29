using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using System.Collections.Generic;
using System.Collections;


public class InputManager : MonoBehaviour
{
    private PlayerInput PlayerInput;
    public PlayerInput.OnFootActions onFoot;

    private PlayerMotor motor;
    private PlayerLook look;
    private PlayerCombat combat;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {  
        PlayerInput = new PlayerInput();
        onFoot = PlayerInput.OnFoot;
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        combat = GetComponent<PlayerCombat>();


        onFoot.Jump.performed += ctx => motor.Jump();
        //onFoot.Jump.started += ctx => motor.Jump();
        //onFoot.Jump.canceled += ctx => motor.Jump();

        onFoot.Sprint.performed += ctx => motor.Sprint();
        onFoot.Crouch.performed += ctx => motor.Crouch();

        onFoot.Fire.performed += ctx => combat.StartFiring();
        onFoot.Fire.canceled += ctx => combat.StopFiring();

        onFoot.Aim.performed += ctx => combat.IsAiming = true;
        onFoot.Aim.canceled += ctx => combat.IsAiming = false;


    }

    private void FixedUpdate()
    {
        //tell the playermortor to move using the value from our movement action 
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }

    private void LateUpdate()
    {
        //tell the playerlook to look around using the value from our look action
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        onFoot.Enable();

        Cursor.lockState = CursorLockMode.Locked;

    }

    private void OnDisable()
    {
        onFoot.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

}
