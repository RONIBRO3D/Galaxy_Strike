using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float ControlSpeed = 5f;
    [SerializeField] private float XClampRange = 5f;
    [SerializeField] private float YClampRange = 5f;

   [SerializeField] private float ControlPitchFactor = 5f;
    [SerializeField] private float ControlRollFactor = 5f;
    [SerializeField] private float RotationSpeed = 20f;
 
    Vector2 movement;
    void Update()
    {
        ProcessTranslatoin();
        ProcessRotation();
    }
    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    private void ProcessTranslatoin()
    {
        float Xoffset = ControlSpeed * Time.deltaTime * movement.x;
        float Yoffset = ControlSpeed * Time.deltaTime * movement.y;

        float RawXPos = transform.localPosition.x + Xoffset;
        float ClampedXPos = Mathf.Clamp(RawXPos, -XClampRange, XClampRange);
        float RawYPos = transform.localPosition.y + Yoffset;
        float ClampedYPos = Mathf.Clamp(RawYPos, -YClampRange, YClampRange);

        transform.localPosition = new Vector3(ClampedXPos, ClampedYPos, 0);
    }

    private void ProcessRotation()
    {
        float pitch = -movement.y * ControlPitchFactor;
        float roll = -movement.x * ControlRollFactor;
        Quaternion targetRotation = Quaternion.Euler(pitch, 0, roll);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * RotationSpeed);

    }
}
