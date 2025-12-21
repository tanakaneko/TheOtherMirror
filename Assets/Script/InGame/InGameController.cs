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
   
    void Start()
    {
        objs = new List<InGameObject>();
        state = InGameState.Home;
        ChangeState(InGameState.Mirror); // ほんとは、当たり判定でやる（これは仮置き）
    }

    
    private void ChangeState(InGameState newState)
    {
        state = newState;
        End(); // 仮置き（ほんとはミラーのもろもろ終了後に呼ぶ）
        foreach (InGameObject obj in objs){
            switch(newState){
                case InGameState.Home:
                    obj.OnHome();
                    break;
                case InGameState.GameOver:
                    obj.OnGameOver();
                    break;
                case InGameState.Mirror:
                    obj.OnMirror();
                    break;
                case InGameState.Load:
                    obj.OnLoad();
                    break;
            }
        }
    }

    private void End(){
        LoadSceneManager.Instance.LoadTwinGame();
    }
}
