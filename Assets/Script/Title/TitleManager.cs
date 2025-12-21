using UnityEngine;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private ClickableUI startUI;

    private void Start()
    {
        startUI.onClick += () => LoadSceneManager.Instance.LoadOpening();
    }
}
