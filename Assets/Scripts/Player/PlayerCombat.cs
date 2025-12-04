using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Referencias")]
    public Animator anim;
    public Transform meleePoint;        // punto donde pega el cuchillo
    public Vector2 meleeSize = new Vector2(1f, 1f);
    public LayerMask enemyLayer;

    [Header("Ataque melee")]
    public int meleeDamage = 25;
    public float meleeRate = 0.8f;
    private float nextMeleeTime = 0f;

    [Header("Arma actual")]
    public Weapon currentWeapon;
    [Header("Arma equipada")]
    public Transform weaponHolder;  // Punto donde se sujetan las armas


    [Header("Disparo")]
    public Transform firePoint;  // donde salen las balas

    // ===============================
    void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    // ===============================
    public void MeleeButtonPressed()
    {
        if (Time.time >= nextMeleeTime)
            MeleeAttack();
    }

    // ===============================
    void MeleeAttack()
    {
        anim.SetTrigger("Melee");
        nextMeleeTime = Time.time + meleeRate;

        Invoke(nameof(DoMeleeDamage), 0.25f); // Delay para sincronizar con animación
    }

    // ===============================
    void DoMeleeDamage()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(meleePoint.position, meleeSize, 0, enemyLayer);

        foreach (var hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(meleeDamage);
        }
    }

    // ===============================
    public void FireButtonPressed()
    {
        if (currentWeapon != null)
            currentWeapon.Fire(firePoint);
    }

    // ===============================
    public void PickupWeapon(Weapon newWeapon)
    {
        currentWeapon = newWeapon;
        Debug.Log("Arma recogida: " + newWeapon.weaponName);
    }

    // ===============================
    void OnDrawGizmosSelected()
    {
        if (meleePoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(meleePoint.position, meleeSize);
        }
    }
}
