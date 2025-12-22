using UnityEngine;

public class Fence : ItemReactor
{
    [SerializeField] GameObject defaultObj;
    [SerializeField] GameObject brokenObj;

    private void Start()
    {
        defaultObj.SetActive(true);
        brokenObj.SetActive(false);
    }

    public override void DropItem(Item item)
    {
        // フェンスが壊れて通れるようになる（Collider無効）
        Destroy(item.gameObject);
        defaultObj.SetActive(false);
        brokenObj.SetActive(true);
        Collider2D collider2D = GetComponent<Collider2D>();
        if (collider2D != null) collider2D.enabled = false;
    }

    protected override bool IsTargetItem(Item item)
    {
        Ax ax = item as Ax;
        return ax != null;
    }
}
