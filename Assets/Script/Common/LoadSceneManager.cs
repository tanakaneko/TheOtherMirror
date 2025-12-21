using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneManager : Singleton<LoadSceneManager>
{
    const string TITLE = "Title";
    const string INGAME = "InGame";

    public void LoadTitle(){
        SceneManager.LoadScene(TITLE);
    }

    public void Loadingame() { 
        SceneManager.LoadScene(INGAME);
    }
}
