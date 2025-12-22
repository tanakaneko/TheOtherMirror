using UnityEngine;

// アイテムを受け取ることができるオブジェクト
public abstract class ItemReactor : MonoBehaviour
{
    public abstract void GetItem(Item item);
    protected abstract bool IsTargetItem(Item item);

    Item item = null;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject obj = collision.gameObject;
        Item _item = obj.GetComponent<Item>();
        if (_item != null)item = _item;
        item.isReactor = IsTargetItem(item);
        item.onDrop += () => GetItem(item);
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        GameObject obj = collision.gameObject;
        Item _item = obj.GetComponent<Item>();

        if (item == _item) {
            item.isReactor = false;
            item.onDrop -= () => GetItem(item);
            item = null;
        }
        
    }
}
