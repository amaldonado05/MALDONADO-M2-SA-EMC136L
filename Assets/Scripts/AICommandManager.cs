using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class AICommandManager : MonoBehaviour
{
    public NavMeshAgent[] agents;
    public UnitBehavior[] unitBehaviors;

    public Transform patrolZone;
    public Transform mineZone;
    public Transform guardZone;
    public Transform gatherZone;
    public Transform baseZone;

    public TextMeshProUGUI commandText;

    public void SendToPatrol()
    {
        if (commandText != null)
            commandText.text = "Current Command: Patrol";

        SendAgentsTo(patrolZone.position);

        for (int i = 0; i < unitBehaviors.Length; i++)
        {
            if (unitBehaviors[i] != null)
            {
                unitBehaviors[i].patrolZone = patrolZone;
                unitBehaviors[i].SetState(UnitBehavior.UnitState.Patrol);
            }
        }
    }

    public void SendToMine()
    {
        if (commandText != null)
            commandText.text = "Current Command: Mine";

        SendAgentsTo(mineZone.position);

        for (int i = 0; i < unitBehaviors.Length; i++)
        {
            if (unitBehaviors[i] != null)
                unitBehaviors[i].SetState(UnitBehavior.UnitState.Mine);
        }
    }

    public void SendToGuard()
    {
        if (commandText != null)
            commandText.text = "Current Command: Guard";

        SendAgentsTo(guardZone.position);

        for (int i = 0; i < unitBehaviors.Length; i++)
        {
            if (unitBehaviors[i] != null)
                unitBehaviors[i].SetState(UnitBehavior.UnitState.Guard);
        }
    }

    public void SendToGather()
    {
        if (commandText != null)
            commandText.text = "Current Command: Gather";

        SendAgentsTo(gatherZone.position);

        for (int i = 0; i < unitBehaviors.Length; i++)
        {
            if (unitBehaviors[i] != null)
                unitBehaviors[i].SetState(UnitBehavior.UnitState.Gather);
        }
    }

    public void ReturnToBase()
    {
        if (commandText != null)
            commandText.text = "Current Command: Return to Base";

        SendAgentsTo(baseZone.position);

        for (int i = 0; i < unitBehaviors.Length; i++)
        {
            if (unitBehaviors[i] != null)
                unitBehaviors[i].SetState(UnitBehavior.UnitState.ReturnToBase);
        }
    }

    void SendAgentsTo(Vector3 targetPosition)
    {
        for (int i = 0; i < agents.Length; i++)
        {
            if (agents[i] != null && agents[i].isActiveAndEnabled)
            {
                Vector3 offset = new Vector3((i % 3) * 1.5f, 0, (i / 3) * 1.5f);
                agents[i].SetDestination(targetPosition + offset);
            }
        }
    }
}