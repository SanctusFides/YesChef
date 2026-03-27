using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader
{
    public enum Scene
    {
        MainMenuScene,
        GameScene,
        LoadingScene
    }

    private static Scene targetScene;
    
    public static void Load(Scene targetScene)
    {
        // set the targetscene and show the loading screen and while loading screen runs, the loadercallback function will be run to begin loading targetscene
        Loader.targetScene = targetScene;
        SceneManager.LoadScene(Scene.LoadingScene.ToString());
    }

    // is set to run in LoaderCallBack.cs when the loading screen is instantiated and displayed, this loads the set scene prior to loading screen displaying
    public static void LoaderCallback()
    {
        SceneManager.LoadScene(targetScene.ToString());
    }
}
