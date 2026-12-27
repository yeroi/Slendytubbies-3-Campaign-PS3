using UnityEngine;
public class SimulateParticles : MonoBehaviour {
    public float warmupTime=10f;
    public ParticleSystem[] emitters;
    public virtual void Start() {
        if(emitters==null || emitters.Length==0) emitters=GetComponentsInChildren<ParticleSystem>(true);
        foreach(var ps in emitters) if(ps){ ps.Simulate(warmupTime,false,true); ps.Play(false); }
    }
}
