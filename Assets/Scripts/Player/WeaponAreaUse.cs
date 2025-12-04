using UnityEngine;

public class WeaponAreaUse : MonoBehaviour
{
    [Header("Referencia al arma")]
    public Weapon weapon;  // el arma que se activa mientras el jugador está encima

    private PlayerCombat currentPlayer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerCombat player = collision.GetComponent<PlayerCombat>();

        if (player != null)
        {
            currentPlayer = player;
            player.PickupWeapon(weapon);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerCombat player = collision.GetComponent<PlayerCombat>();

        if (player != null && player == currentPlayer)
        {
            // Cuando el jugador sale del área, deja de usar esta arma
            player.currentWeapon = null;
            currentPlayer = null;
            Debug.Log("Jugador salió del arma → arma desactivada.");
        }
    }
}
