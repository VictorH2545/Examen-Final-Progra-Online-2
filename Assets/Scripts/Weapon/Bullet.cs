using Fusion;
using System.Threading.Tasks;
using UnityEngine;


public class Bullet : NetworkBehaviour
{
    [SerializeField] private float speed = 100f;
    [SerializeField] private float lifetime = 1f;
    [SerializeField] public int damage;
    [SerializeField] private NetworkPrefabRef decalPrefab;
    [SerializeField] private NetworkPrefabRef particlesPrefab;
    private Rigidbody rb;

    public override void Spawned()
    {
        rb = GetComponent<Rigidbody>();
        if (Object.HasStateAuthority) rb.linearVelocity = speed * transform.forward;
        DespawnAfterTime();
    }

    private async void DespawnAfterTime()
    {
        await Task.Delay((int)(lifetime * 1000));
        if (Object != null && Object.HasStateAuthority) Runner.Despawn(Object);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_SpawnParticles(Vector3 position)
    {
        if (particlesPrefab.IsValid)
        {
            var particlesObj = Runner.Spawn(particlesPrefab, position, Quaternion.identity); // Spawn the particle system at the contact point
            if (particlesObj != null)
            {
                var ps = particlesObj.GetComponent<ParticleSystem>();
                if (ps != null) ps.Play();
            }
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_SpawnDecal(Vector3 position, Quaternion rotation)
    {
        if (decalPrefab.IsValid)
        {
            var decalObj = Runner.Spawn(decalPrefab, position, rotation); // Spawn the decal at the contact point
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (Object != null && Object.HasStateAuthority)
        {
            ContactPoint contact = collision.GetContact(0);

            if (collision.gameObject.CompareTag("Wall"))
            {
                Vector3 spawnPos = contact.point + contact.normal * 0.01f; // Slightly offset to avoid z-fighting
                Quaternion decalRotation = Quaternion.LookRotation(-contact.normal); // Rotate to face the surface
                RPC_SpawnDecal(spawnPos, decalRotation); // Spawn decal at the contact point
                Runner.Despawn(Object);
            }

            else if (collision.gameObject.CompareTag("Player"))
            {
                if (collision.gameObject.TryGetComponent<Health>(out Health health))
                {
                    health.Rpc_TakeDamage(damage);
                }
                RPC_SpawnParticles(contact.point); // Spawn hit particles at the contact point
                Runner.Despawn(Object); // Despawn the bullet after hitting a player
            }

        }
    }


}