using UnityEngine;

public class PeekingState : State
{
    public StateManager manager;

    public PeekingState(StateManager stateManager) : base(stateManager)
    {
        manager = stateManager;
    }

    public override State RunCurrentState()
    {
        Debug.Log("Running peeking state");
        if(!manager.coverScript.coverPeek) {
            return manager.attackState.coverIdleState;
        }

        manager.coverScript.coverShootCheck();


        //manager.RigLayers[0].active = true;
        //manager.myGun.leftHandIK.weight = 1f;
        //manager.myGun.gunAimConstraint.weight = manager.myGun.initialgunAimWeight;
        //Debug.Log("Changing weights");

        //manager.myGun.RightShoulderAimConstraint.weight = manager.myGun.initialRightShoulderWeight;
        //var sourcesEnd = manager.myGun.spineAim.data.sourceObjects;
        //sourcesEnd.SetWeight(0, 1);
        //manager.myGun.spineAim.data.sourceObjects = sourcesEnd;


        return this;


        


    }


    public override void OnEnter()
    {
        manager.RigLayers[0].active = true;

        manager.animator.SetBool("isPeeking", true);


    }
}
