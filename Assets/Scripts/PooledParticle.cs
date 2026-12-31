using UnityEngine;
using System;

[RequireComponent(typeof(ParticleSystem))]
public class PooledParticle : MonoBehaviour
{
    private ParticleSystem ps;
    private Action<PooledParticle> onReturnToPool;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        var main = ps.main;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void Play(Vector3 pos, Action<PooledParticle> returnAction)
    {
        transform.position = pos;
        onReturnToPool = returnAction;
        ps.Clear();
        ps.Play();
    }

    private void OnParticleSystemStopped()
    {
        onReturnToPool?.Invoke(this);
    }
}
