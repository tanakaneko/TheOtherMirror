using UnityEngine;

public class OpeningController: MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        End();
    }

    private void End(){
        LoadSceneManager.Instance.LoadIngame();
    }
}
