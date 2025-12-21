using System;
using UnityEngine;

public class MirrorMovieController : InGameObject
{
    public event Action onEnd;

    public override void OnMirror()
    {
        onEnd?.Invoke();   
    }

}
