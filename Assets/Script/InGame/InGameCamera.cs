using UnityEngine;

public class InGameCamera : MonoBehaviour
{
    public void AddPosition(Vector3 d){
        transform.position = transform.position + d;
    }
}
