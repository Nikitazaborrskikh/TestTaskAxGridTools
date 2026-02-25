using AxGrid.Base;
using AxGrid.Model;
using UnityEngine;

public class SlotVfx : MonoBehaviourExtBind
{
    [SerializeField] private ParticleSystem particles;

    [OnAwake]
    private void AwakeInit()
    {
        if (particles == null)
            particles = GetComponentInChildren<ParticleSystem>(true);
    }
    
    [Bind("OnSlotStopped")]
    private void OnSlotStopped(int resultId)
    {
        if (particles == null) return;

        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particles.Play(true);
    }
}