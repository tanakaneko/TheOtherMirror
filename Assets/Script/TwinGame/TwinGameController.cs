using UnityEngine;

public class TwinGameController : MonoBehaviour
{
    void Start()
    {
        End(); // ‰¼’u‚«
    }

    void End(){
        LoadSceneManager.Instance.LoadEnding();
    }
}
