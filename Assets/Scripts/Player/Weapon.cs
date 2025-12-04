using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Ajustes del arma")]
    public string weaponName = "Pistol";
    public int damage = 10;
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;

    [Header("Balas")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 15f;

    [Header("Sonido")]
    public AudioClip shootSound;

    private AudioSource audioSrc;

    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    public void Fire(Transform firePoint)
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = firePoint.right * bulletSpeed;

        if (shootSound)
            audioSrc.PlayOneShot(shootSound);
    }
}
