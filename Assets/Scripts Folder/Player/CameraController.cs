using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform cameraPivot;
    [SerializeField] Camera playerCamera;

    [Header("Camera Limits")]
    [SerializeField] float cameraMinY = -50f;
    [SerializeField] float cameraMaxY = 50f;

    [Header("Mouse")]
    [SerializeField] float mouseSensitivity = 150f;

    [Header("Recoil")]
    [SerializeField] float recoilRecoverySpeed = 10f;

    [Header("Camera Collision")]
    [SerializeField] LayerMask collisionLayers;       // Select environment layers (e.g., Default, Ground, Obstacles)
    [SerializeField] float cameraRadius = 0.2f;        // Thickness of sphere cast (prevents corner clipping)
    [SerializeField] float collisionSmoothTime = 15f;  // Smoothness of camera adjustment

    float xRotation;
    float recoilRotation;

    Vector3 defaultLocalPos;
    float defaultDistance;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Cache the camera's starting local position and distance relative to the pivot
        if (playerCamera != null)
        {
            defaultLocalPos = playerCamera.transform.localPosition;
            defaultDistance = defaultLocalPos.magnitude;
        }
    }

    void Update()
    {
        Look();
    }

    void LateUpdate()
    {
        // Handle camera collisions in LateUpdate so it runs after movement/look code
        HandleCameraCollision();
    }

    void Look()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        // Rotate player body left/right
        transform.Rotate(Vector3.up * mouseX);

        // Apply mouse pitch and clamp base rotation directly
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, cameraMinY, cameraMaxY);

        // Recoil recovery
        recoilRotation = Mathf.Lerp(
            recoilRotation,
            0f,
            recoilRecoverySpeed * Time.deltaTime
        );

        // Combine pitch and recoil, then clamp total
        float finalRotation = Mathf.Clamp(
            xRotation + recoilRotation,
            cameraMinY,
            cameraMaxY
        );

        cameraPivot.localRotation = Quaternion.Euler(finalRotation, 0f, 0f);
    }

    void HandleCameraCollision()
    {
        if (playerCamera == null) return;

        // Target position assuming no walls
        Vector3 targetLocalPos = defaultLocalPos;

        // Direction from pivot to camera in world space
        Vector3 rayDirection = cameraPivot.TransformDirection(defaultLocalPos.normalized);

        // SphereCast from pivot toward camera's target position
        if (Physics.SphereCast(cameraPivot.position, cameraRadius, rayDirection, out RaycastHit hit, defaultDistance, collisionLayers))
        {
            // Push camera closer to pivot based on hit distance
            float targetDistance = Mathf.Clamp(hit.distance, 0.1f, defaultDistance);
            targetLocalPos = defaultLocalPos.normalized * targetDistance;
        }

        // Smoothly interpolate camera to the desired collision distance
        playerCamera.transform.localPosition = Vector3.Lerp(
            playerCamera.transform.localPosition,
            targetLocalPos,
            Time.deltaTime * collisionSmoothTime
        );
    }

    public void AddRecoil(float amount)
    {
        recoilRotation += amount;
    }

    public void SetCamera(Camera newCamera)
    {
        playerCamera = newCamera;
    }
}