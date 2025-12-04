using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 50;
    public int currentHealth;
    public AudioClip deathSound;

    private AudioSource audioSrc;
    private Animator anim;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        audioSrc = GetComponent<AudioSource>();
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        anim.SetTrigger("Hurt");

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;

        anim.SetTrigger("Die");
        if (deathSound)
            audioSrc.PlayOneShot(deathSound);

        GetComponent<Collider2D>().enabled = false;

        Destroy(gameObject, 2f);
    }
}
