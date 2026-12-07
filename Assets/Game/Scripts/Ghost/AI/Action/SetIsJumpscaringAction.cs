using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetIsJumpscaring", story: "Set [IsJumpscaring] from [AIController]", category: "Action", id: "073b9d3925dbe8bdb62948402b450f2a")]
public partial class SetIsJumpscaringAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> IsJumpscaring;
    [SerializeReference] public BlackboardVariable<GhostAIController> AIController;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AIController.Value == null)
        {
            return Status.Failure;
        }

        IsJumpscaring.Value = AIController.Value.IsJumpscaring;
        
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

