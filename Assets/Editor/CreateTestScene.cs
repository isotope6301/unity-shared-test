using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 動作確認用シーンを生成するエディタースクリプト。
/// バッチモードから CreateTestScene.Create を実行して使う。
/// </summary>
public static class CreateTestScene
{
    public static void Create()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "HelloCube";
        cube.transform.position = Vector3.zero;
        cube.AddComponent<HelloShinju>();

        Camera camera = Camera.main;
        if (camera != null)
        {
            camera.transform.position = new Vector3(0f, 1.5f, -5f);
            camera.transform.LookAt(Vector3.zero);
        }

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("CreateTestScene: Assets/Scenes/Main.unity を作成したのじゃ。");
    }
}
