using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{
    #region Fields
    [Header("References")]
    public GameObject zombiePrefab;
    public Transform spawnPoints;
    public Transform player;

    [Header("Spawn Rate (detik)")]
    public float startInterval = 4f;
    public float endInterval = 1f;
    [Range(0f, 0.5f)] public float randomness = 0.25f;

    [Header("Rules")]
    public int initialSpawn = 3;
    public int maxAlive = 15;
    public float minDistanceFromPlayer = 10f;
    public float occupiedRadius = 1f;
    public LayerMask enemyLayer;

    float cooldown;
    readonly List<GameObject> alive = new List<GameObject>();
    #endregion

    void Start()
    {
        for (int i = 0; i < initialSpawn; i++) TrySpawn();
        cooldown = startInterval;
    }

    void Update()
    {
        if (!GameState.Instance.IsPlaying) return;

        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        TrySpawn();
        cooldown = NextInterval();
    }

    void OnDrawGizmos()
    {
        if (spawnPoints == null) return;
        Gizmos.color = Color.red;
        foreach (Transform p in spawnPoints) Gizmos.DrawWireSphere(p.position, occupiedRadius);
    }

    #region Spawn
    float NextInterval()
    {
        float progress = 1f - Mathf.Clamp01(GameState.Instance.TimeLeft / GameState.Instance.playTime);
        float interval = Mathf.Lerp(startInterval, endInterval, progress);
        return interval * Random.Range(1f - randomness, 1f + randomness);
    }

    bool TrySpawn()
    {
        alive.RemoveAll(z => z == null);
        if (alive.Count >= maxAlive) return false;

        for (int attempt = 0; attempt < 5; attempt++)
        {
            Transform point = spawnPoints.GetChild(Random.Range(0, spawnPoints.childCount));

            if (Vector3.Distance(point.position, player.position) < minDistanceFromPlayer) continue;
            if (Physics.OverlapSphere(point.position, occupiedRadius, enemyLayer).Length > 0) continue;
            if (!NavMesh.SamplePosition(point.position, out NavMeshHit hit, 2f, NavMesh.AllAreas)) continue;

            GameObject zombie = Instantiate(zombiePrefab, hit.position, point.rotation);
            alive.Add(zombie);
            return true;
        }
        return false;
    }
    #endregion
}
