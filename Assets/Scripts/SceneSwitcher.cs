using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public Button changeSceneButton; 
    public string sceneName;

    void Start()
    {
        changeSceneButton.onClick.AddListener(ChangeScene);
    }


    void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
