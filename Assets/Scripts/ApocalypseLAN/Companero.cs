using UnityEngine;
using System.Collections.Generic;

namespace ApocalypseLAN {
    // Solo se copian huesos, mallas y materiales. La cámara, la IA y el control son locales.
    internal sealed class Companero {
        readonly Transform origen, copia;
        readonly List<Transform> huesos=new List<Transform>(), replicas=new List<Transform>();
        readonly Dictionary<Transform,Transform> mapa=new Dictionary<Transform,Transform>();
        public Transform Raiz { get {return copia;} }
        public bool Valido {get {return origen && copia;}}
        Transform Rama(Transform t) {
            if(!t || t==origen || !t.IsChildOf(origen)) return copia;
            Transform encontrado;
            if(mapa.TryGetValue(t,out encontrado)) return encontrado;
            Transform padre=Rama(t.parent);
            var f=new GameObject(t.name).transform;
            f.SetParent(padre,false); f.localPosition=t.localPosition;
            f.localRotation=t.localRotation; f.localScale=t.localScale;
            mapa.Add(t,f);
            if(huesos.Count<Estado.MaxHuesos){huesos.Add(t);replicas.Add(f);}
            return f;
        }
        public Companero(playerFPS jugador) {
            origen=jugador.transform;
            copia=new GameObject("Compañero LAN").transform;
            copia.gameObject.SetActive(false);
            int cuerpos=0;
            if(jugador.model) foreach(var src in jugador.model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) {
                if(!src.sharedMesh) continue;
                var r=Rama(src.transform).gameObject.AddComponent<SkinnedMeshRenderer>();
                r.sharedMesh=src.sharedMesh; r.sharedMaterials=src.sharedMaterials;
                r.rootBone=Rama(src.rootBone);
                var bones=src.bones;
                for(int i=0;i<bones.Length;i++) bones[i]=Rama(bones[i]);
                r.bones=bones; r.localBounds=src.localBounds; r.updateWhenOffscreen=true;
                cuerpos++;
            }
            if(cuerpos==0) {
                var m=GameObject.CreatePrimitive(PrimitiveType.Capsule);
                m.transform.SetParent(copia,false); m.transform.localPosition=Vector3.up*0.5f;
                m.transform.localScale=Vector3.one*0.5f;
                Object.Destroy(m.GetComponent<Collider>());
            }
        }
        static void Guardar(float[] v,int i,Quaternion q) {
            v[i]=q.x;v[i+1]=q.y;v[i+2]=q.z;v[i+3]=q.w;
        }
        static Quaternion Leer(float[] v,int i) {
            var q=new Quaternion(v[i],v[i+1],v[i+2],v[i+3]);
            float m=Mathf.Sqrt(Quaternion.Dot(q,q));
            return m<0.00001f ? Quaternion.identity : new Quaternion(q.x/m,q.y/m,q.z/m,q.w/m);
        }
        public void Escribir(Estado e) {
            var p=origen.position; var s=origen.lossyScale;
            e.visible=origen.gameObject.activeInHierarchy;
            e.raiz[0]=p.x;e.raiz[1]=p.y;e.raiz[2]=p.z;
            Guardar(e.raiz,3,origen.rotation);
            e.raiz[7]=s.x;e.raiz[8]=s.y;e.raiz[9]=s.z;
            e.pose=new float[huesos.Count*4];
            for(int i=0;i<huesos.Count;i++) Guardar(e.pose,4*i,huesos[i]?huesos[i].localRotation:Quaternion.identity);
        }
        public void Aplicar(Estado e) {
            if(!copia) return;
            if(e==null || !e.visible){copia.gameObject.SetActive(false);return;}
            var r=e.raiz;
            var posicion=new Vector3(r[0],r[1],r[2]);
            float a=(!copia.gameObject.activeSelf || (copia.position-posicion).sqrMagnitude>16)?1f:1-Mathf.Exp(-16*Time.unscaledDeltaTime);
            copia.position=Vector3.Lerp(copia.position,posicion,a);
            copia.rotation=Quaternion.Slerp(copia.rotation,Leer(r,3),a);
            copia.localScale=new Vector3(r[7],r[8],r[9]);
            if(e.pose.Length==replicas.Count*4) for(int i=0;i<replicas.Count;i++)
                replicas[i].localRotation=Quaternion.Slerp(replicas[i].localRotation,Leer(e.pose,4*i),a);
            // Evita que las dos mallas cubran la cámara al aparecer en el mismo sitio.
            copia.gameObject.SetActive((origen.position-posicion).sqrMagnitude>0.16f);
        }
        public void Limpiar(){ if(copia) Object.Destroy(copia.gameObject); }
    }
}