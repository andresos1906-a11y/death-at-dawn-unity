
using UnityEditor; using UnityEngine;
public static class BuildScript {
 public static void BuildAndroid(){
  PlayerSettings.companyName="MARK META LABS"; PlayerSettings.productName="Death at Dawn";
  PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.markmetalabs.deathatdawnunity");
  PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel24;
  PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
  EditorUserBuildSettings.buildAppBundle=false;
  var opts=new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Main.unity"},locationPathName="Build/Android/DeathAtDawnUnity.apk",target=BuildTarget.Android,options=BuildOptions.None};
  var r=BuildPipeline.BuildPlayer(opts); Debug.Log("Build result: "+r.summary.result);
  if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
 }
}
