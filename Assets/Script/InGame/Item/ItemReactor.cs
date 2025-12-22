using UnityEngine;

// アイテムを受け取ることができるオブジェクト
public abstract class ItemReactor : MonoBehaviour
{
    public abstract void GetItem(Item item);
}
