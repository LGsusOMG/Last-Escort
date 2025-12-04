using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JoystickController : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Joystick Settings")]
    public float joystickRange = 100f;
    public float moveThreshold = 0.1f;

    [Header("References")]
    public RectTransform background;
    public RectTransform handle;

    private Vector2 inputVector = Vector2.zero;
    private Vector2 joystickCenter = Vector2.zero;

    public bool IsDragging { get; private set; }

    void Start()
    {
        joystickCenter = background.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 direction = eventData.position - joystickCenter;
        inputVector = (direction.magnitude > background.sizeDelta.x / 2f)
            ? direction.normalized
            : direction / (background.sizeDelta.x / 2f);

        // Mover el handle dentro del rango
        handle.anchoredPosition = inputVector * (background.sizeDelta.x / 2f);

        IsDragging = true;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
        IsDragging = false;
    }

    // Método para obtener la dirección del movimiento
    public Vector2 GetDirection()
    {
        if (inputVector.magnitude > moveThreshold)
            return inputVector;
        else
            return Vector2.zero;
    }

    // Método para obtener la dirección normalizada
    public Vector2 GetNormalizedDirection()
    {
        return inputVector.normalized;
    }
}