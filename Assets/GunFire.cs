using UnityEngine;

public class Shot : MonoBehaviour
{
    public GameObject projectilePrefab;  // The prefab of the projectile to shoot
    public Transform firePoint;          // The point where the projectile will be fired from
    public Transform firePointFX;
    public float projectileSpeed = 20f;  // Speed of the projectile
    public ParticleSystem muzzleFlashParticle; // Assigné si tu as un ParticleSystem pour le muzzle
    public GameObject muzzleFlashPrefab;       // Ou assigner un prefab simple à instancier
    public float muzzleFlashDuration = 0.15f;

    void Update()
    {
        // Check if the player presses the fire button (default is left mouse button or spacebar)
        if (Input.GetButtonDown("Fire1"))
        {
            FireShot();
        }
    }

    void FireShot()
    {
        if (muzzleFlashParticle != null)
        {
            // Instancier et jouer le système de particules à la position et rotation du firePoint
            ParticleSystem ps = Instantiate(muzzleFlashParticle, firePointFX.position, firePointFX.rotation);
            ps.transform.parent = firePointFX.transform;

            ps.transform.localPosition = Vector3.zero;
            ps.transform.localRotation = Quaternion.identity;

            ps.Play();
            Destroy(ps.gameObject, ps.main.duration + 0.1f);
        }
        else if (muzzleFlashPrefab != null)
        {
            // Instancier un simple prefab visuel et le détruire après muzzleFlashDuration
            GameObject mf = Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation);
            Destroy(mf, muzzleFlashDuration);
        }
        // Instantiate the projectile at the fire point's position and rotation
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);


        // Get the Rigidbody component of the projectile to apply physics
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        Destroy(projectile, 5f); // Destroys the projectile after 5 seconds

        if (rb != null)
        {
            // Apply force to the projectile to make it move forward
            rb.linearVelocity = firePoint.forward * projectileSpeed;
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject); // Destroy enemy on collision
            Destroy(gameObject);           // Destroy the projectile
        }
    }
}