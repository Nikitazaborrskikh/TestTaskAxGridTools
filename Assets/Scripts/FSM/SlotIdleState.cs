using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;
using UnityEngine;

[State("SlotIdle")]
public class SlotIdleState : FSMState
{
    [Enter]
    public void OnEnter()
    {
        Debug.Log("Enter SlotIdle");
        Settings.Model.Set("BtnStartEnable", true);
        Settings.Model.Set("BtnStopEnable", false);
    }

    [Bind("OnBtn")]
    public void OnBtn(string buttonName)
    {
        Debug.Log($"FSM OnBtn = '{buttonName}'");
        if (buttonName == "Start")
            Parent.Change("SlotSpinAccel");
    }
}

[State("SlotSpinAccel")]
public class SlotSpinAccelState : FSMState
{
    [Enter]
    public void OnEnter()
    {
        Debug.Log("Enter SlotSpinAccel -> send OnSlotSpinBegin");
        Settings.Model.Set("BtnStartEnable", false);
        Settings.Model.Set("BtnStopEnable", false);
        Settings.Invoke("OnSlotSpinBegin");
    }

    [One(3f)]
    public void EnableStop() => Parent.Change("SlotSpinCanStop");
}

[State("SlotSpinCanStop")]
public class SlotSpinCanStopState : FSMState
{
    [Enter]
    public void OnEnter()
    {
        Settings.Model.Set("BtnStartEnable", false);
        Settings.Model.Set("BtnStopEnable", true);
    }

    [Bind("OnBtn")]
    public void OnBtn(string buttonName)
    {
        if (buttonName == "Stop")
            Parent.Change("SlotStopping");
    }
}

[State("SlotStopping")]
public class SlotStoppingState : FSMState
{
    [Enter]
    public void OnEnter()
    {
        Settings.Model.Set("BtnStartEnable", false);
        Settings.Model.Set("BtnStopEnable", false);
        Settings.Invoke("OnSlotStopBegin");
    }

    [Bind("OnSlotStopped")]
    public void OnStopped(int resultId)
    {
        Settings.Model.Set("Slot.ResultId", resultId);
        Parent.Change("SlotIdle");
    }
}