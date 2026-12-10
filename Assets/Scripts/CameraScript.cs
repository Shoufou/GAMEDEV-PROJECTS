using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 0.6f, 0f);

    [Header("Mouse")]
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 70f;

    [Header("Distance and collision")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private float collisionRadius = 0.25f;
    [SerializeField] private float returnSpeed = 8f;
    [SerializeField] private LayerMask collisionLayers = ~0;

    private float yaw;
    private float pitch = 15f;
    private float currentDistance;

    private void Start()
    {
        yaw = player.eulerAngles.y;
        currentDistance = distance;
        GetComponent<Camera>().nearClipPlane = 0.1f;
    }

    private void OnEnable()
    {
        SetCursorLocked(true);
    }

    private void OnDisable()
    {
        SetCursorLocked(false);
    }

    private void LateUpdate()
    {
        ReadMouse();

        // Turn the player to face the same way as the camera
        player.rotation = Quaternion.Euler(0f, yaw, 0f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = player.position + pivotOffset;
        Vector3 backward = rotation * Vector3.back;

        float allowed = GetAllowedDistance(pivot, backward);

        // Snap in when blocked, ease back out when clear
        if (allowed < currentDistance)
            currentDistance = allowed;
        else
            currentDistance = Mathf.Lerp(currentDistance, allowed, returnSpeed * Time.deltaTime);

        transform.SetPositionAndRotation(pivot + backward * currentDistance, rotation);
    }

    private void ReadMouse()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetCursorLocked(false);

        if (Mouse.current == null) return;

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            // Click to take control again
            if (Mouse.current.leftButton.wasPressedThisFrame)
                SetCursorLocked(true);
            return;
        }

        // Mouse delta is already per frame, so no Time.deltaTime here
        Vector2 delta = Mouse.current.delta.ReadValue() * sensitivity;
        yaw += delta.x;
        pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);
    }

    private float GetAllowedDistance(Vector3 pivot, Vector3 direction)
    {
        float closest = distance;

        RaycastHit[] hits = Physics.SphereCastAll(
            pivot, collisionRadius, direction, distance,
            collisionLayers, QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            // Ignore the player's own colliders
            if (hit.transform.IsChildOf(player)) continue;

            closest = Mathf.Min(closest, hit.distance);
        }

        return closest;
    }

    private void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
