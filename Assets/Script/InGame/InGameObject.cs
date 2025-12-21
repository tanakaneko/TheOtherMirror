using UnityEngine;

public abstract class InGameObject : MonoBehaviour
{
    public virtual void OnHome() { }
    public virtual void OnLoad() { }
    public virtual void OnMirror() { }

    public virtual void OnGameOver() { }

}
