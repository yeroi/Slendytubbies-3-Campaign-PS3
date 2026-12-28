using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
public static class ChapterBuild {
 static string[] Paths(){
    var scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray();
    if(scenes.Length!=13 || !scenes.All(File.Exists))throw new System.Exception("Check enabled scenes "+scenes.Length);
    return scenes;
 }
 public static void Check(){
    foreach(string path in Paths()){
        var scene=EditorSceneManager.OpenScene(path);
        int missing=0;int objects=0;
        foreach(var root in scene.GetRootGameObjects())foreach(var tr in root.GetComponentsInChildren<Transform>(true)){
            objects++;foreach(var b in tr.GetComponents<Component>())if(!b)missing++;
        }
        Debug.Log("CHECK "+path+" objects="+objects+" missing="+missing);
    }
 }
 public static void PC(){Build(BuildTarget.StandaloneWindows64,"PCDS3/Campaign/Campaign.exe");}
 public static void PS3(){
 PlayerSettings.bundleVersion="1.0.2";
    EditorUserBuildSettings.sceBuildSubtarget=SCEBuildSubtarget.HddTitle;
    EditorUserBuildSettings.development=false;
    SL1TerrainBuild.ApplyTarget();
    Build(BuildTarget.PS3,"ExportDS3/SLTB30002");
 }
 static void Build(BuildTarget target,string dest){
    PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.defaultIsFullScreen=false;PlayerSettings.runInBackground=true;
    string path=Path.GetFullPath("../"+dest);Directory.CreateDirectory(Path.GetDirectoryName(path));
    string error=BuildPipeline.BuildPlayer(Paths(),path,target,BuildOptions.None);
    if(!string.IsNullOrEmpty(error))throw new System.Exception(error);
    Debug.Log("BUILD PASS "+target);
 }
}
