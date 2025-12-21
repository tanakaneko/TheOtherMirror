using System;
using UnityEngine;

public class EventTrigger : MonoBehaviour
{
    public event Action onTrigger;

    public void TriggerInvoke(){
        onTrigger?.Invoke();
    }
}
