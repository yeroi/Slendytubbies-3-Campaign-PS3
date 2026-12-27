using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ApocalypseLAN {
    
    public sealed class PartidaLAN : MonoBehaviour {
        static PartidaLAN instancia;
        Duo duo;
        Sala sala {get{return duo.net;}}
        Companero avatar;
        playerFPS jugador;
        int escena=-1,aviso,ultimoAviso,mask,follow=-1;
        float envio,siguienteBusqueda,caduca,localCaduca,followAt;
        Vector3 punto,marca;
        GameObject[] items;
        bool saveSet,hadSave;
        string save;
        string[] names={"MainMenu","Loading","Chapter 0_0","Chapter 1_0","Chapter 1_1","Chapter 2_0","Chapter 2_0_1","Chapter 2_1","Chapter 3_0","Chapter 3_0_1","Chapter 3_1","Chapter 3_1_1","Credits"};
        public static bool Juntos {get{return instancia&&instancia.duo!=null&&instancia.duo.Online;}}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear(){if(!instancia)new GameObject("LAN").AddComponent<PartidaLAN>();}
        void Awake(){instancia=this;DontDestroyOnLoad(gameObject);duo=new Duo();}
        void Restore(){
            if(!saveSet)return;
            if(hadSave)PlayerPrefs.SetString("Chapter",save);else PlayerPrefs.DeleteKey("Chapter");
            saveSet=false;PlayerPrefs.Save();
        }
        void OnDestroy(){if(instancia==this){Restore();duo.Leave();instancia=null;}}
        void OnApplicationQuit(){Restore();duo.Leave();}
        void Update(){
            int actual=SceneManager.GetActiveScene().buildIndex;
            if(actual!=escena){
                if(avatar!=null)avatar.Limpiar();avatar=null;jugador=null;
                caduca=localCaduca=envio=siguienteBusqueda=0;follow=-1;items=null;mask=0;
                if(actual==0&&duo.running){Restore();duo.Leave();}
                escena=actual;
            }
            if(duo.Tick(2,escena==0&&PlayerPrefs.HasKey("Language"))){
                var menu=FindObjectOfType<MainMenu>();
                if(!menu){duo.Leave();return;}
                if(!duo.Host){saveSet=true;hadSave=PlayerPrefs.HasKey("Chapter");save=PlayerPrefs.GetString("Chapter");}
                menu.StartNewGame();
            }
            if(!Juntos||sala.remoto==null){
                if(avatar!=null)avatar.Aplicar(null);
                if(!duo.running)Restore();
                return;
            }
            var otro=sala.remoto;
            if(escena<2||escena>=names.Length)return;
            if(!duo.Host&&otro.escena>=2&&otro.escena<names.Length&&otro.escena!=escena){
                if(follow!=otro.escena){follow=otro.escena;followAt=Time.realtimeSinceStartup+4;}
                else if(Time.realtimeSinceStartup>followAt){
                    PlayerPrefs.SetString("Chapter",names[follow]);follow=-1;
                    Time.timeScale=1;SceneManager.LoadScene(1);return;
                }
            }else follow=-1;
            if(items==null){
                items=new GameObject[0];
                if(FindObjectOfType<CustardCounter>()){
                    items=GameObject.FindGameObjectsWithTag("Custard");
                    System.Array.Sort(items,delegate(GameObject x,GameObject y){
                        var a=x.transform.position;var b=y.transform.position;
                        int t=a.x.CompareTo(b.x);if(t!=0)return t;t=a.z.CompareTo(b.z);return t!=0?t:a.y.CompareTo(b.y);
                    });
                }
            }
            for(int i=0;i<items.Length&&i<30;i++){
                if(!items[i]||!items[i].activeInHierarchy)mask|=1<<i;
                else if(otro.escena==escena&&(otro.mascara&(1<<i))!=0){items[i].SetActive(false);mask|=1<<i;}
            }
            if((!jugador || avatar==null || !avatar.Valido) && Time.unscaledTime>=siguienteBusqueda) {
                siguienteBusqueda=Time.unscaledTime+0.5f;
                if(avatar!=null) avatar.Limpiar();
                jugador=FindObjectOfType<playerFPS>();
                avatar=jugador ? new Companero(jugador) : null;
            }
            if(!jugador)return;
            if(!duo.open && (Input.GetKeyDown(KeyCode.F6)||Input.GetKeyDown(KeyCode.Joystick1Button9))){
                var cam=Camera.main;
                RaycastHit hit;
                punto=jugador.transform.position;
                if(cam && Physics.Raycast(cam.ViewportPointToRay(new Vector3(0.5f,0.5f,0)),out hit,35f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                    punto=hit.point;
                aviso++; localCaduca=Time.unscaledTime+12;
            }
            if(otro.aviso!=ultimoAviso) {
                ultimoAviso=otro.aviso;
                if(otro.escena==escena && otro.aviso>0){
                    marca=new Vector3(otro.punto[0],otro.punto[1],otro.punto[2]);
                    caduca=Time.unscaledTime+12;
                }
            }
        }
        void LateUpdate(){
            if(duo.open){Cursor.lockState=CursorLockMode.None; Cursor.visible=true;}
            if(sala==null || !sala.conectado) return;
            var otro=sala.remoto;
            if(avatar!=null && avatar.Valido) avatar.Aplicar(otro!=null && otro.escena==escena?otro:null);
            if(Time.unscaledTime<envio)return;
            envio=Time.unscaledTime+0.04f;
            var e=duo.Pack(escena);e.aviso=aviso;e.mascara=mask;
            e.punto[0]=punto.x;e.punto[1]=punto.y;e.punto[2]=punto.z;
            if(avatar!=null && avatar.Valido) avatar.Escribir(e);
            sala.local=e;
        }
        void Etiqueta(Vector3 mundo,string texto,Color color){
            var cam=Camera.main; if(!cam)return;
            Vector3 p=cam.WorldToScreenPoint(mundo);
            if(p.z<=0)return;
            Color old=GUI.contentColor; GUI.contentColor=color;
            GUI.Box(new Rect(Mathf.Clamp(p.x-88,0,Screen.width-176),Mathf.Clamp(Screen.height-p.y-15,0,Screen.height-30),176,26),texto);
            GUI.contentColor=old;
        }
        void OnGUI(){
            GUI.depth=-30000;
            var otro=sala==null?null:sala.remoto;
            if(otro!=null && otro.escena==escena && jugador) {
                if(avatar!=null && avatar.Valido && avatar.Raiz.gameObject.activeSelf)
                    Etiqueta(avatar.Raiz.position+Vector3.up*2.15f,"Compañero  ·  "+Vector3.Distance(jugador.transform.position,avatar.Raiz.position).ToString("0.0")+" m",Color.cyan);
                if(Time.unscaledTime<caduca) Etiqueta(marca,"Señal del compañero",Color.yellow);
                if(Time.unscaledTime<localCaduca) Etiqueta(punto,"Tu señal",Color.white);
            }
            if(escena==0||duo.open||sala!=null)duo.Draw("CAMPAÑA",!PlayerPrefs.HasKey("Language")?"Elige primero el idioma en el menú":escena==0?"2 jugadores    /    El anfitrión inicia una partida":"F6 o R3    /    Señalar al compañero");
        }
    }
}
