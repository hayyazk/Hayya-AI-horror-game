using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AIJumpscare", story: "[AI] Jumpscare", category: "Action", id: "1b63f1bc37b0ba0283976a61df9b0e72")]
public partial class AIJumpscareAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null)
        {
            return Status.Failure;
        }

        AI.Value.StartJumpscare();

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

