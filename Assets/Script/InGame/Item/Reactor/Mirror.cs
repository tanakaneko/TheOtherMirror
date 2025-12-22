using System;
using UnityEngine;

public class Mirror : ItemReactor
{
    [SerializeField] private ItemBag bag;
    Animator animator;

    private event Action onFinishEffect;

    private bool isOut;

    private void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        //animator.SetBool("effect", false);
    }

    protected override void OnEnter(Item item)
    {
        if(IsTargetItem(item)){
            isOut = false;
            animator.SetBool("effect", true);
            onFinishEffect += () => CloneItem(item);
            item.isBack = true;
        }
    }

    protected override void OnExit(Item item)
    {
        isOut = true;
        animator.SetBool("effect", false);
    }

    public override void DropItem(Item item)
    {
        isOut = true;
        animator.SetBool("effect", false);
    }

    protected override bool IsTargetItem(Item item)
    {
        return !item.isMirror;
    }

    private void CloneItem(Item item)
    {
        item.CancelGrab();
        var clone = GameObject.Instantiate(item.gameObject) as GameObject;
        clone.transform.parent = item.gameObject.transform.parent;
        Item cloneitem = clone.GetComponent<Item>();
        bag.StoreItem(cloneitem);
        cloneitem.CopyInit();
    }

    public void OnFinishEffect(){
        if (isOut) return;
        animator.SetBool("effect", false);
        onFinishEffect?.Invoke();
        onFinishEffect = null;
    }
}
