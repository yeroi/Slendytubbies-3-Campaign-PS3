using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Owns the transition independently of the menu object that started it.
public sealed class ChapterTransition : MonoBehaviour {
    static ChapterTransition current;
    string destination, error;
    float started;
    public static bool Busy {get{return current;}}
    public static void Load(string scene){
        if(current)return;
        var go=new GameObject("Scene transition");
        current=go.AddComponent<ChapterTransition>();
        DontDestroyOnLoad(go);
        current.destination=scene;
        current.StartCoroutine(current.Run());
    }
    IEnumerator Run(){
        Time.timeScale=1f;
        started=Time.realtimeSinceStartup;
        Debug.Log("[Transition] requested "+destination);
        yield return null;
        if(string.IsNullOrEmpty(destination)||!Application.CanStreamedLevelBeLoaded(destination)){
            error="Scene unavailable: "+destination;
            Debug.LogError("[Transition] "+error);
            yield break;
        }
        AsyncOperation load=null;
        try{load=SceneManager.LoadSceneAsync(destination);}
        catch(System.Exception e){error=e.Message;Debug.LogException(e);}
        if(load==null){
            if(string.IsNullOrEmpty(error))error="Could not start scene loading.";
            yield break;
        }
        while(!load.isDone)yield return null;
        Debug.Log("[Transition] activated "+SceneManager.GetActiveScene().name+
            " managed bytes="+System.GC.GetTotalMemory(false));
        if(destination=="Loading"){
            yield return Resources.UnloadUnusedAssets();
            System.GC.Collect();
            Debug.Log("[Transition] loading cleanup managed bytes="+System.GC.GetTotalMemory(false));
        }
        Time.timeScale=1f;
        yield return null;
        if(destination!="Loading" && destination!="MainMenu" && destination!="Credits"){
            foreach(var fade in FindObjectsOfType<FadeScreen>())
                if(fade)fade.ClearImmediately();
        }
        yield return null;
        Debug.Log("[Transition] complete "+destination+" in "+(Time.realtimeSinceStartup-started)+"s");
        current=null;Destroy(gameObject);
    }
    void OnGUI(){
        GUI.depth=-32000;
        float w=System.Math.Min(440,Screen.width-24);
        var r=new Rect((Screen.width-w)/2,Screen.height/2-50,w,100);
        GUI.Box(r,"");
        GUI.Label(new Rect(r.x+12,r.y+10,w-24,30),string.IsNullOrEmpty(error)?"Loading...":error);
        if(!string.IsNullOrEmpty(error)){
            if(PadPointer.Button(new Rect(r.x+12,r.y+52,w-24,34),"Back to menu")
                ||Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Joystick1Button1)){
                current=null;Destroy(gameObject);Load("MainMenu");
            }
        }
    }
    void OnDestroy(){if(current==this)current=null;}
}
