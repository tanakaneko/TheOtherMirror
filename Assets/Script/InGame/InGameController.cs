using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class InGameController : MonoBehaviour
{
    private enum InGameState{
        // いる場所で振る舞いが変わる
        Home,
        Load,
        Mirror,
        GameOver
    }

    InGameState state;

    [SerializeField] private List<InGameObject> objs;

    [SerializeField] EventTrigger loadTrigger;
    [SerializeField] EventTrigger mirrorTrigger;
    [SerializeField] List<EventTrigger> gameOverTriggers;

    [SerializeField] MirrorMovieController mirrormov;
   
    void Start()
    {
        if(objs == null)objs = new List<InGameObject>();
        state = InGameState.Home;
        loadTrigger.onTrigger += () => ChangeState(InGameState.Load);
        mirrorTrigger.onTrigger += () => ChangeState(InGameState.Mirror);
        gameOverTriggers.ForEach((trigger) => trigger.onTrigger += () => ChangeState(InGameState.GameOver));
        mirrormov.onEnd += () => End();
        //ChangeState(InGameState.Mirror); // ほんとは、当たり判定でやる（これは仮置き）
    }

    
    private void ChangeState(InGameState newState)
    {
        state = newState;
        switch(newState){
            case InGameState.Home:
                objs.ForEach((obj) => obj.OnHome());
                break;
            case InGameState.GameOver:
                objs.ForEach((obj) => obj.OnGameOver());
                break;
            case InGameState.Mirror:
                objs.ForEach((obj) => obj.OnMirror());
                break;
            case InGameState.Load:
                objs.ForEach((obj) => obj.OnLoad());   
                break;
        }
    }

    private void End(){
        LoadSceneManager.Instance.LoadTwinGame();
    }
}
