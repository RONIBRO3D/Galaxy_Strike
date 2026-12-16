using UnityEngine;
using System.Collections;
using System;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
public class PlayerWepon : MonoBehaviour
{
    [SerializeField] GameObject[] Laser;
    [SerializeField] RectTransform Crosshair;
    [SerializeField] Transform TargetPoint;
    [SerializeField] float TargetDistence = 250f;
    bool isFiring = false;
    void Start()
    {
       Cursor.visible = false;
    }

    void Update()
    {
        FireProcessing();
        MoveCrosshair();
        MoveTargetPoint();
        AimLeaser();
    }

    public void OnFire(InputValue value)
    {
        isFiring = value.isPressed;
    }   

    void FireProcessing()
    {
        foreach (GameObject Laser in Laser)
        {
            var emissionModule = Laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isFiring;
        }
       
    }

    void MoveCrosshair()
    {
        if (Mouse.current != null)
        {
            Crosshair.position = Mouse.current.position.ReadValue();
        }
    }

    void MoveTargetPoint()
    {
        Vector3 targetPointPositoin = new Vector3(Crosshair.position.x, Crosshair.position.y, TargetDistence);
        TargetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPositoin);
    }

    void AimLeaser()
    {
        foreach (GameObject Laser in Laser)
        {
            Vector3 FireDirection = TargetPoint.position - this.transform.position;
            Quaternion RotationToTarget = Quaternion.LookRotation(FireDirection);
            Laser.transform.rotation = RotationToTarget;
        }
    }
}
