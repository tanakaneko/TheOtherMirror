using UnityEngine;

public class ItemBox : MonoBehaviour
{
    private Item item;
    public bool isFull{  get; private set; }

    public void SetItem(Item item){
        this.item = item;
        isFull = true;
        item.SetPosition(transform.position);
    }

    public void Update() 
    {
        if(isFull){
            item.SetPosition(transform.position);
        }
    }
}
