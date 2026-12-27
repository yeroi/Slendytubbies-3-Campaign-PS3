using UnityEngine;
public class Scale : MonoBehaviour {
    public ParticleSystem[] particleEmitters;
    public float scale = 1f;
    private Vector3[] baseScale;
    public virtual void UpdateScale() {
        if(particleEmitters == null || particleEmitters.Length == 0) particleEmitters=GetComponentsInChildren<ParticleSystem>(true);
        if(baseScale == null || baseScale.Length != particleEmitters.Length) {
            baseScale = new Vector3[particleEmitters.Length];
            for(int i=0;i<baseScale.Length;i++) if(particleEmitters[i]) baseScale[i]=particleEmitters[i].transform.localScale;
        }
        for(int i=0;i<baseScale.Length;i++) if(particleEmitters[i]) {
            var main=particleEmitters[i];
            main.scalingMode=ParticleSystemScalingMode.Local;
            particleEmitters[i].transform.localScale=baseScale[i]*scale;
        }
    }
}
