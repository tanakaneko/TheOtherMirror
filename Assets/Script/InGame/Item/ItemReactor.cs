using System;
using Unity.VisualScripting;
using UnityEngine;

// アイテムを受け取ることができるオブジェクト
public abstract class ItemReactor : MonoBehaviour
{
    public abstract void DropItem(Item item);
    protected abstract bool IsTargetItem(Item item);

    protected virtual void OnEnter(Item item) { }
    protected virtual void OnExit(Item item) { }

    Item item = null;

    private Action<bool> _drop;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject obj = collision.gameObject;
        Item _item = obj.GetComponent<Item>();
        if (_item != null) {
            item = _item;
            OnEnter(item);
            item.isReactor = IsTargetItem(item);
            _drop = (isBack) => DropItem(item);
            item.onDrop += _drop;
        }
        
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        GameObject obj = collision.gameObject;
        Item _item = obj.GetComponent<Item>();

        if (item == _item) {
            OnExit(item);
            item.isReactor = false;
            item.onDrop -= _drop;
            item = null;
        }
        
    }
}
