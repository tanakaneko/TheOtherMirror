using UnityEngine;

public class ItemBag : MonoBehaviour
{
    [SerializeField] private ItemBox[] items = new ItemBox[5];

    public void StoreItem(Item item){
        bool isGet = false;
        for (int i = 0; i < items.Length; i++)
        {
            if (!items[i].isFull)
            {
                items[i].SetItem(item);
                isGet = true;
                break;
            }
        }
        if (!isGet)
        {
            // ŽèŽ‚¿ƒAƒCƒeƒ€‚ª‚¢‚Á‚Ï‚¢‚ÅŽæ“¾Ž¸”s
            Destroy(item.gameObject);
        }
    }
}
