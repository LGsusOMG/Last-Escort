using UnityEngine;

public class WeaponPickupAttach : MonoBehaviour
{
    public Weapon weapon;          // arma en el suelo
    public AudioClip pickupSound;  // opcional

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerCombat player = collision.GetComponent<PlayerCombat>();

        if (player != null)
        {
            // Si ya tiene un arma equipada, eliminarla
            if (player.currentWeapon != null)
            {
                Destroy(player.currentWeapon.gameObject);
            }

            // Crear una instancia del arma pegada al jugador
            Transform holder = player.weaponHolder;  // punto donde se colocan las armas

            GameObject newWeapon = Instantiate(weapon.gameObject, holder.position, holder.rotation, holder);
            Weapon newWeaponScript = newWeapon.GetComponent<Weapon>();

            // Asignar el arma al jugador
            player.PickupWeapon(newWeaponScript);

            // Sonido de recoger
            if (pickupSound != null)
                AudioSource.PlayClipAtPoint(pickupSound, player.transform.position);

            // Desaparecer arma del suelo
            gameObject.SetActive(false);
        }
    }
}
