using UnityEngine;

public class CoverIdleState : State
{
    private StateManager manager;

    public CoverIdleState(StateManager stateManager) : base(stateManager)
    {
        manager = stateManager;
    }

    public override State RunCurrentState()
    {
        Debug.Log("Running cover idle state");
        manager.coverScript.coverShootCheck();

        if (manager.coverScript.coverShooting) {

            manager.RigLayers[0].active = false;
            manager.animator.SetLayerWeight(1, 1f);


            


          }

        if (manager.coverScript.coverPeek) { 
        
             return manager.attackState.peekingState;



        }
        



        return this;

    }

    public override void OnEnter()
    {

        manager.RigLayers[0].active = false;
        manager.animator.SetBool("inCoverIdle", true);

    }

    public override void OnExit()
    {
        manager.animator.SetBool("inCoverIdle", false);
    }
}
