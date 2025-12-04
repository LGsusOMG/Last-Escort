using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraFollowTilemap : MonoBehaviour
{
    public Transform target;       // Tu jugador
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    public Tilemap map;            // Tu Tilemap del nivel

    private float minX, maxX, minY, maxY;
    private Vector3 velocity = Vector3.zero;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;

        if (map != null)
        {
            SetCameraBounds();
        }
        else
        {
            Debug.LogWarning("Asigna un Tilemap al script de la cámara.");
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;

        // Suavizado
        Vector3 smoothed = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothSpeed);

        // Aplicar límites
        float clampedX = Mathf.Clamp(smoothed.x, minX, maxX);
        float clampedY = Mathf.Clamp(smoothed.y, minY, maxY);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    // ---------------------------
    // OBTENER LIMITES DEL TILEMAP
    // ---------------------------
    void SetCameraBounds()
    {
        // Obtener los bounds en coordenadas locales del tilemap
        BoundsInt bounds = map.cellBounds;

        // Convertir esquinas a world space
        Vector3 min = map.CellToWorld(bounds.min);
        Vector3 max = map.CellToWorld(bounds.max);

        // Tamaño de la cámara para evitar que se salga
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        // Ajustar límites considerando el tamaño de la cámara
        minX = min.x + camWidth;
        maxX = max.x - camWidth;
        minY = min.y + camHeight;
        maxY = max.y - camHeight;
    }
}
