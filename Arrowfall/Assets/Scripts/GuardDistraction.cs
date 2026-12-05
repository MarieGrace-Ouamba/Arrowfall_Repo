// GuardDistraction.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// Controls the two guards outside the player's shed.
// While the lanterns are whole, the guards watch the shed door with their normal
// EnemyChase script, so opening the door in front of them gets the player caught.
// When the player shoots a lantern, this script takes the guards over: it switches
// their EnemyChase off and walks them to the broken lantern.
// It does not change the shared EnemyChase script.

using UnityEngine;
using UnityEngine.AI;

public class GuardDistraction : MonoBehaviour
{
    [Header("Guards")]
    public EnemyChase[] guards;             // the two shed guards

    [Header("Lure")]
    public float arriveDistance = 2.5f;     // how close to the lantern the guards stop

    private bool distracted = false;
    private string[] currentAnimation;      // the animation each guard is playing

    public bool IsDistracted()
    {
        return distracted;
    }

    // Called by ShootableLantern when a lantern is shot.
    public void OnLanternBroken(Transform lantern)
    {
        if (distracted)
        {
            return;
        }

        distracted = true;
        currentAnimation = new string[guards.Length];

        // The lantern hangs in the air, so walk to the nearest ground point under it.
        Vector3 destination = lantern.position;
        if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 8f, NavMesh.AllAreas))
        {
            destination = hit.position;
        }

        for (int i = 0; i < guards.Length; i++)
        {
            // Stop the guard watching the door. From here on this script moves it.
            guards[i].enabled = false;

            NavMeshAgent agent = guards[i].GetComponent<NavMeshAgent>();

            // A guard that was killed has its agent switched off, so leave it alone.
            if (agent.enabled && agent.isOnNavMesh)
            {
                agent.updateRotation = true;
                agent.stoppingDistance = arriveDistance;
                agent.isStopped = false;
                agent.SetDestination(destination);
            }

            PlayAnimation(i, "Walk");
        }
    }

    void Update()
    {
        if (!distracted)
        {
            return;
        }

        // Walk until the guard reaches the lantern, then stand still.
        for (int i = 0; i < guards.Length; i++)
        {
            NavMeshAgent agent = guards[i].GetComponent<NavMeshAgent>();

            if (!agent.enabled || !agent.isOnNavMesh)
            {
                continue;
            }

            bool arrived = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f;

            if (arrived)
            {
                PlayAnimation(i, "Idle");
            }
            else
            {
                PlayAnimation(i, "Walk");
            }
        }
    }

    // Switches a guard to an animation, and restarts it if it does not loop.
    void PlayAnimation(int index, string state)
    {
        Animator animator = guards[index].GetComponentInChildren<Animator>();

        // Skip animations this guard model does not have.
        if (!animator.HasState(0, Animator.StringToHash(state)))
        {
            return;
        }

        string statePath = "Base Layer." + state;

        if (currentAnimation[index] != state)
        {
            animator.CrossFadeInFixedTime(statePath, 0.15f, 0);
            currentAnimation[index] = state;
            return;
        }

        if (animator.IsInTransition(0))
        {
            return;
        }

        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        if (info.IsName(statePath) && !info.loop && info.normalizedTime >= 1f)
        {
            animator.Play(statePath, 0, 0f);
        }
    }
}
