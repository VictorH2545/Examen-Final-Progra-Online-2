using Fusion;
using UnityEngine;

public class Health : NetworkBehaviour
{
    [SerializeField] int maxHealth = 100;
    [Networked] public int _currentHealth { get; set; }

    public override void Spawned()
    {
        _currentHealth = maxHealth;
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void Rpc_TakeDamage(int damage, RpcInfo info = default)
    {
        _currentHealth -= damage;

        Debug.Log($"Took {info} damage, current health: {_currentHealth}");

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            HandleDeath(info.Source);
        }
    }

    private void HandleDeath(PlayerRef killer)
    {
        Debug.Log($"Player {Object.InputAuthority.PlayerId} was killed by Player {killer.PlayerId}");

    }

}
