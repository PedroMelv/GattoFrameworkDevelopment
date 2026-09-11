using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerLocomotion : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 7.5f;
    private float currentSpeed;

    private bool isSprinting = false;

    [SerializeField] private float gravity = -9.81f;

    private Vector2 inputDirection;

    private Vector3 motionVelocity;

    private CharacterController characterController;
    private OrientationHelper orientationHelper;

    protected void Awake()
    {
        characterController = GetComponent<CharacterController>();
        orientationHelper = OrientationHelper.GetOrCreate("PlayerCameraOrientation");
    }


    private void Update()
    {
        CalculateSpeed();
        CalculateMotion();
        ApplyMotion();
    }

    private void CalculateSpeed()
    {
        currentSpeed = isSprinting ? sprintSpeed : walkSpeed;
    }

    private void CalculateMotion()
    {
        Vector3 movementMotion = orientationHelper.Forward * inputDirection.y + orientationHelper.Right * inputDirection.x;

        float yVelocity = motionVelocity.y;

        motionVelocity = movementMotion.normalized * currentSpeed;

        if(!characterController.isGrounded)
            motionVelocity.y = yVelocity + (gravity * Time.deltaTime);
    }

    private void ApplyMotion()
    {
        characterController.Move(motionVelocity * Time.deltaTime);
    }

    public void MoveInput(InputAction.CallbackContext context)
    {
        inputDirection = context.ReadValue<Vector2>();
    }
    public void SprintInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isSprinting = true;
        }
        else if (context.canceled)
        {
            isSprinting = false;
        }
    }
}
