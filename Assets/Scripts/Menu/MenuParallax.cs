using UnityEngine;
using UnityEngine.InputSystem;
 
public class MenuParallax : MonoBehaviour
{
    public float offsetMultiplier = 1f;
    public float smoothTime = .3f;
 
    private Vector3 startPosition;
    private Vector3 velocity;
 
    private void Start()
    {
        startPosition = transform.position;
    }
 
    private void Update()
    {
        Vector2 screenPos;
        if (Mouse.current != null)
        {
            screenPos = Mouse.current.position.ReadValue();
        }
#if ENABLE_LEGACY_INPUT_MANAGER
        else
        {
            screenPos = UnityEngine.Input.mousePosition;
        }
#else
        else
        {
            screenPos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        }
#endif

        Vector2 offset = Camera.main.ScreenToViewportPoint(screenPos);
        Vector3 target = startPosition + (Vector3)(offset * offsetMultiplier);
        transform.position = Vector3.SmoothDamp(transform.position, target, ref velocity, smoothTime);
    }
}