// EnemySpawner.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// Sends in extra guards while the gate puzzle is running.
// The number puzzle calls StartSpawning() when the main rounds begin
// and StopSpawning() when the puzzle is solved.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public float firstSpawnDelay = 3f;
    public float spawnInterval = 8f;
    public int maxAlive = 2;                // never more than this many spawned guards at once

    [Header("Spawned Guards")]
    public bool huntPlayer = true;          // spawned guards know where the player is
    public bool removeBodies = true;        // dead spawned guards disappear after a while
    public float bodyRemoveDelay = 5f;

    private List<EnemyHealth> alive = new List<EnemyHealth>();
    private bool spawning = false;
    private Coroutine spawnRoutine;
    private Transform player;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>().transform;
    }

    public void StartSpawning()
    {
        if (spawning)
        {
            return;
        }

        spawning = true;
        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        spawning = false;

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }
    }

    // Waits, then keeps adding a guard every spawnInterval seconds if there is room.
    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(firstSpawnDelay);

        while (spawning)
        {
            ForgetDeadGuards();

            if (alive.Count < maxAlive)
            {
                SpawnOne();
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // Takes guards off the list once they are dead or their body has been removed.
    void ForgetDeadGuards()
    {
        for (int i = alive.Count - 1; i >= 0; i--)
        {
            if (alive[i] == null || alive[i].IsDead())
            {
                alive.RemoveAt(i);
            }
        }
    }

    void SpawnOne()
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Find the nearest walkable ground to the spawn point.
        if (!NavMesh.SamplePosition(point.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            return;
        }

        // Face the player.
        Quaternion facing = point.rotation;
        Vector3 toPlayer = player.position - hit.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.01f)
        {
            facing = Quaternion.LookRotation(toPlayer);
        }

        GameObject guard = Instantiate(enemyPrefab, hit.position, facing);

        if (huntPlayer)
        {
            // See everywhere, so the guard comes straight for the player.
            EnemyChase chase = guard.GetComponent<EnemyChase>();
            chase.viewDistance = 500f;
            chase.viewAngle = 360f;
        }

        EnemyHealth health = guard.GetComponent<EnemyHealth>();

        if (removeBodies)
        {
            health.removeBody = true;
            health.removeDelay = bodyRemoveDelay;
        }

        alive.Add(health);
    }
}
