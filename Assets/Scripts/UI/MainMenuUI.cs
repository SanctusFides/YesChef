using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUi : MonoBehaviour
{

    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;



    private void Awake()
    {
        playButton.onClick.AddListener( () =>
        {
            Loader.Load(Loader.Scene.GameScene);
        });
        quitButton.onClick.AddListener( () =>
        {
            Application.Quit();
        });

        // this resets the timers for the mechanics, so game will reset functionality when going from pause back to main menu
        Time.timeScale = 1;
    }

}
