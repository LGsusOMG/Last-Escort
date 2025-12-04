using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Referencia al arma")]
    public Weapon weapon;   // arma que se asignará al jugador

    [Header("Opcional")]
    public bool destroyOnPickup = true;  // si quieres destruir el objeto en el suelo
    public AudioClip pickupSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerCombat player = collision.GetComponent<PlayerCombat>();

        if (player != null)
        {
            // Asignar el arma al jugador
            player.PickupWeapon(weapon);

            // Reproducir sonido de recogida
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            // Desactivar o destruir objeto
            if (destroyOnPickup)
                Destroy(gameObject);
            else
                gameObject.SetActive(false);
        }
    }
}
