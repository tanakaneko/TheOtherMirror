using UnityEngine;

public class ItemBox : MonoBehaviour
{
    private Item item;
    public bool isFull{  get; private set; }
    private bool isLeave;

    public void SetItem(Item item){
        this.item = item;
        isFull = true;
        isLeave = false;
        item.onGrab += () => { isLeave = true; };
        item.onCancelGrab += () => { isLeave = false; };
        item.onDrop += (isBack) => { 
            isLeave = !isBack;
            isFull = isBack;
        };
        item.SetPosition(transform.position);
    }

    public void Update() 
    {
        if(isFull && !isLeave){
            if (item == null) { 
                isFull = false;
                return;
            }
            item.SetPosition(transform.position);
        }
    }
}
