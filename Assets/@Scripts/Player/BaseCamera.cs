using UnityEngine;

public abstract class BaseCamera : MonoBehaviour
{
    [SerializeField] protected Camera _mainCamera;

    protected virtual void Awake()
    {
        CaptureCamera();
    }

    protected virtual void CaptureCamera()
    {
        if (_mainCamera != null)
        {
            SnapCameraToTransform();
            return;
        }

        if(Camera.main != null)
        {
            _mainCamera = Camera.main;
            SnapCameraToTransform();
            return;
        }

        GameObject cameraGameObject = new GameObject("Main Camera");
        _mainCamera = cameraGameObject.AddComponent<Camera>();
        SnapCameraToTransform();
    }

    protected virtual void SnapCameraToTransform()
    {
        if (_mainCamera != null)
        {
            _mainCamera.transform.SetParent(this.transform);
            _mainCamera.transform.localPosition = Vector3.zero;
            _mainCamera.transform.localRotation = Quaternion.identity;
        }
    }
}
