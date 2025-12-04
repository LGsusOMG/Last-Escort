using UnityEngine;
using Pathfinding;

public class Zombie : MonoBehaviour
{
    [Header("Ajustes del Zombie")]
    public int maxHealth = 50;
    public int currentHealth;
    public float attackRange = 0.8f;
    public float stopDistance = 1.2f;   // distancia donde deja de caminar

    [Header("Ataque")]
    public int damage = 10;
    public float attackRate = 1.5f;
    private float nextAttackTime = 0f;

    [Header("Detección de ataque")]
    public Vector2 boxSize = new Vector2(1.2f, 1f);
    public Transform attackPoint;
    public LayerMask playerLayer;

    [Header("Sonidos")]
    public AudioClip sonidoAtaque;
    public AudioClip sonidoMuerte;
    public AudioClip sonidoGrunido;

    private AudioSource audioSrc;

    private Animator anim;
    private AIPath ai;
    private Transform player;

    private bool isDead = false;
    private bool isAttacking = false;

    private float nextGrunidoTime;

    // ===============================================================
    void Start()
    {
        anim = GetComponent<Animator>();
        ai = GetComponent<AIPath>();
        audioSrc = GetComponent<AudioSource>();

        player = GameObject.FindGameObjectWithTag("Player").transform;

        currentHealth = maxHealth;

        nextGrunidoTime = Time.time + Random.Range(3f, 7f);
    }

    // ===============================================================
    void Update()
    {
        if (isDead) return;

        float distance = Vector2.Distance(transform.position, player.position);

        // Volteo al jugador
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);

        // Gruñidos aleatorios
        if (Time.time >= nextGrunidoTime)
        {
            PlaySound(sonidoGrunido);
            nextGrunidoTime = Time.time + Random.Range(3f, 7f);
        }

        // Si está atacando → no moverse
        if (isAttacking)
        {
            ai.canMove = false;
            return;
        }

        // Si está cerca → detenerse y atacar
        if (distance <= stopDistance)
        {
            ai.canMove = false;
            anim.Play("zombie_idle");

            if (Time.time >= nextAttackTime)
                Attack();

            return;
        }

        // De lo contrario caminar
        Move();
    }

    // ===============================================================
    void Move()
    {
        if (isAttacking) return;

        ai.canMove = true;
        anim.Play("zombie_walk");

        anim.SetFloat("Speed", ai.velocity.magnitude);
    }

    // ===============================================================
    void Attack()
    {
        isAttacking = true;

        ai.canMove = false;
        anim.Play("zombie_attack");

        nextAttackTime = Time.time + attackRate;

        PlaySound(sonidoAtaque);

        Invoke(nameof(DoDamage), 0.35f);
        Invoke(nameof(EndAttack), 0.7f);
    }

    // ===============================================================
    void DoDamage()
    {
        Collider2D hit = Physics2D.OverlapBox(attackPoint.position, boxSize, 0, playerLayer);

        if (hit != null)
        {
            PlayerHealth health = hit.GetComponent<PlayerHealth>();
            if (health != null)
                health.TakeDamage(damage);
        }
    }

    // ===============================================================
    void EndAttack()
    {
        isAttacking = false;
    }

    // ===============================================================
    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        anim.Play("zombie_hurt");

        if (currentHealth <= 0)
            Die();
    }

    // ===============================================================
    void Die()
    {
        isDead = true;

        ai.canMove = false;

        anim.Play("zombie_muerte");

        PlaySound(sonidoMuerte);

        GetComponent<Collider2D>().enabled = false;

        Destroy(gameObject, 2.5f);
    }

    // ===============================================================
    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSrc.PlayOneShot(clip);
    }

    // ===============================================================
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, boxSize);
    }
}
