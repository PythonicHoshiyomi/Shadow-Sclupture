using UnityEngine;
using UnityEngine.InputSystem;

public class TransformObject : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float rotationSpeed = 0.2f;
    [SerializeField] private float scaleSpeed = 0.15f;
    [SerializeField] private float minimumScaleMultiplier = 0.1f;
    [SerializeField] private float maximumScaleMultiplier = 5f;

    private Vector3 initialScale;
    private float scaleMultiplier = 1f;
    private bool isDragging;

    private void Awake()
    {
        initialScale = transform.localScale;

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("TransformObject requires a camera to interact with.", this);
        }
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || targetCamera == null)
        {
            return;
        }

        bool isOverObject = IsCursorOverObject(mouse.position.ReadValue());
        if (mouse.leftButton.wasPressedThisFrame)
        {
            isDragging = isOverObject;
        }

        if (isDragging && mouse.leftButton.isPressed)
        {
            Rotate(mouse.delta.ReadValue());
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (isOverObject)
        {
            Scale(mouse.scroll.ReadValue().y);
        }
    }

    private bool IsCursorOverObject(Vector2 cursorPosition)
    {
        Ray ray = targetCamera.ScreenPointToRay(cursorPosition);
        return Physics.Raycast(ray, out RaycastHit hit)
            && (hit.transform == transform || hit.transform.IsChildOf(transform));
    }

    private void Rotate(Vector2 mouseDelta)
    {
        transform.Rotate(targetCamera.transform.up, -mouseDelta.x * rotationSpeed, Space.World);
        transform.Rotate(targetCamera.transform.right, mouseDelta.y * rotationSpeed, Space.World);
    }

    private void Scale(float scrollDelta)
    {
        if (scrollDelta == 0f)
        {
            return;
        }

        scaleMultiplier = Mathf.Clamp(
            scaleMultiplier + scrollDelta / 120f * scaleSpeed,
            minimumScaleMultiplier,
            maximumScaleMultiplier);
        transform.localScale = initialScale * scaleMultiplier;
    }
}
