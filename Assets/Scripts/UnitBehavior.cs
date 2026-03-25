using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class UnitBehavior : MonoBehaviour
{
    public enum UnitState
    {
        Idle,
        Patrol,
        Mine,
        Guard,
        Gather,
        ReturnToBase
    }

    public NavMeshAgent agent;

    [Header("Effects")]
    public ParticleSystem miningParticles;
    public TextMeshPro guardText;
    public TextMeshPro sleepText;
    public TextMeshPro gatherText;

    [Header("Patrol")]
    public Transform patrolZone;
    public float patrolRadius = 3f;
    public float patrolDelay = 1.5f;

    [Header("State")]
    public UnitState currentState = UnitState.Idle;

    private float fadeTimer = 0f;
    private float patrolTimer = 0f;
    private bool patrolPointSet = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        HideAllEffects();
    }

    void Update()
    {
        HandleEffects();
        HandlePatrol();
        HandleFade();
    }

    public void SetState(UnitState newState)
    {
        currentState = newState;
        patrolTimer = 0f;
        patrolPointSet = false;

        HideAllEffects();
    }

    void HideAllEffects()
    {
        if (miningParticles != null)
            miningParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (guardText != null)
            guardText.gameObject.SetActive(false);

        if (sleepText != null)
            sleepText.gameObject.SetActive(false);

        if (gatherText != null)
            gatherText.gameObject.SetActive(false);
    }

    bool IsStopped()
    {
        if (agent == null) return false;
        if (agent.pathPending) return false;
        if (agent.remainingDistance > 0.6f) return false;
        return agent.velocity.sqrMagnitude < 0.01f;
    }

    void HandleEffects()
    {
        if (currentState == UnitState.Mine)
        {
            if (IsStopped() && miningParticles != null && !miningParticles.isPlaying)
                miningParticles.Play();

            if (!IsStopped() && miningParticles != null && miningParticles.isPlaying)
                miningParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        else if (currentState == UnitState.Guard)
        {
            if (guardText != null)
                guardText.gameObject.SetActive(IsStopped());
        }
        else if (currentState == UnitState.Gather)
        {
            if (gatherText != null)
                gatherText.gameObject.SetActive(IsStopped());
        }
        else if (currentState == UnitState.ReturnToBase)
        {
            if (sleepText != null)
                sleepText.gameObject.SetActive(IsStopped());
        }
        else
        {
            HideAllEffects();
        }
    }

    void HandlePatrol()
    {
        if (currentState != UnitState.Patrol || patrolZone == null || agent == null)
            return;

        if (!patrolPointSet && IsStopped())
        {
            patrolTimer += Time.deltaTime;

            if (patrolTimer >= patrolDelay)
            {
                Vector3 randomPoint = patrolZone.position + new Vector3(
                    Random.Range(-patrolRadius, patrolRadius),
                    0f,
                    Random.Range(-patrolRadius, patrolRadius)
                );

                agent.SetDestination(randomPoint);
                patrolPointSet = true;
                patrolTimer = 0f;
            }
        }

        if (patrolPointSet && IsStopped())
        {
            patrolPointSet = false;
        }
    }

    void HandleFade()
    {
        fadeTimer += Time.deltaTime * 2f;
        float alpha = (Mathf.Sin(fadeTimer) + 1f) / 2f;

        if (guardText != null && guardText.gameObject.activeSelf)
        {
            Color c = guardText.color;
            c.a = alpha;
            guardText.color = c;
        }

        if (sleepText != null && sleepText.gameObject.activeSelf)
        {
            Color c = sleepText.color;
            c.a = alpha;
            sleepText.color = c;
        }

        if (gatherText != null && gatherText.gameObject.activeSelf)
        {
            Color c = gatherText.color;
            c.a = alpha;
            gatherText.color = c;
        }
    }
}