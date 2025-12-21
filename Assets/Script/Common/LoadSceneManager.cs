using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneManager : Singleton<LoadSceneManager>
{
    const string TITLE = "Title";
    const string INGAME = "InGame";
    const string OPENING = "Opening";
    const string TWINGAME = "TwinGame";
    const string Ending = "Ending";

    public void LoadTitle(){
        SceneManager.LoadScene(TITLE);
    }

    public void LoadIngame() { 
        SceneManager.LoadScene(INGAME);
    }

    public void LoadOpening(){
        SceneManager.LoadScene(OPENING);
    }

    public void LoadTwinGame()
    {
        SceneManager.LoadScene(TWINGAME);
    }

    public void LoadEnding()
    {
        SceneManager.LoadScene(Ending);
    }
}
