using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetCanSeeTarget", story: "Set [CanSeeTarget] from [AI]", category: "Action", id: "727c8e1d1035bcb3c12a2573d50669c2")]
public partial class SetCanSeeTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> CanSeeTarget;
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null && AI.Value.SightPerception == null)
        {
            return Status.Failure;
        }

        CanSeeTarget.Value = AI.Value.SightPerception.CanSeePlayer;
        
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

