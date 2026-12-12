using UnityEngine;

public class ReloadingState : State
{
    private StateManager manager;

    public ReloadingState(StateManager stateManager) : base(stateManager)
    {
        manager = stateManager;
    }

    public override void OnEnter()
    {
        Debug.Log("We entered the reloading state");
    }

    public override State RunCurrentState()
    {
        Debug.Log("Running reloading state");

        if (manager.animator.GetBool("isReloading"))
        {
            Debug.Log("We are in the reloading state");
            return this;
        }



        return manager.attackState.aimingState;




    }


    


}
