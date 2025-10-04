using UnityEngine;

public class ExplosionShot : Shot
{
    [SerializeField] private GameObject explosionEffect;
    public float explosionRadius = 5f;
    public float explosionForce = 50f;
    public float upwardModifier = 1f;

    private void OnCollisionEnter(Collision collision)
    {
        Explode();
        Destroy(gameObject);
    }

    private void Explode()
    {
        // Show explosion effect
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        // Get all colliders in the explosion radius
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in colliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (hit.CompareTag("Target") && rb != null)
            {
                var ragdoll = hit.GetComponent<Ragdoll>();
                if (ragdoll != null)
                {
                    ragdoll.EnableRagdoll();
                    foreach (var body in ragdoll._rigidbodies)
                    {
                        body.AddExplosionForce(explosionForce, transform.position, explosionRadius, upwardModifier, ForceMode.Impulse);
                    }
                }
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, upwardModifier, ForceMode.Impulse);
            }
        }
    }
}
