using AxGrid;
using AxGrid.Base;
using AxGrid.FSM;
using UnityEngine;

public class InitSlotFsm : MonoBehaviourExt
{
    [OnAwake]
    private void Create()
    {
        Settings.Fsm = new FSM();
        Settings.Fsm.Add(new SlotIdleState());
        Settings.Fsm.Add(new SlotSpinAccelState());
        Settings.Fsm.Add(new SlotSpinCanStopState());
        Settings.Fsm.Add(new SlotStoppingState());
    }

    [OnStart]
    private void StartFsm()
    {
        Debug.Log("FSM START SlotIdle");
        Settings.Fsm.Start("SlotIdle");
    }

    [OnUpdate]
    private void UpdateFsm()
    {
        Settings.Fsm.Update(Time.deltaTime);
    }
}