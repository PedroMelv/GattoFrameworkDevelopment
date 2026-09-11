using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCamera : BaseCamera
{
    [SerializeField] private float mouseSensitivity = 100f;
    [Space]
    [SerializeField] private float maxVerticalAngle = 90f;
    [SerializeField] private float minVerticalAngle = -90f;

    [Space]

    [SerializeField] private Transform followTarget;

    public OrientationHelper orientationHelper;


    private float xInput;
    private float yInput;

    private void Start()
    {
        orientationHelper = OrientationHelper.GetOrCreate("PlayerCameraOrientation");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void MouseInput(InputAction.CallbackContext context)
    {
        Vector2 mouseDelta = context.ReadValue<Vector2>();
        xInput += mouseDelta.x * mouseSensitivity;
        yInput -= mouseDelta.y * mouseSensitivity;
    }

    public void Update()
    {
        MoveCamera();
    }

    public void LateUpdate()
    {
        HandleCamera();
    }

    private void MoveCamera()
    {
        transform.position = followTarget.position;
    }

    private void HandleCamera()
    {
        if (_mainCamera == null)
            return;

        yInput = Mathf.Clamp(yInput, minVerticalAngle, maxVerticalAngle);


        transform.localRotation = Quaternion.Euler(0f, xInput, 0f);
        _mainCamera.transform.localRotation = Quaternion.Euler(yInput, 0f, 0f);

        orientationHelper.SetOrientation(transform.forward, transform.right, transform.up);
    }
}
