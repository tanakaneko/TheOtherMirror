using UnityEngine;

public class Player : InGameObject
{
    [SerializeField] private float speed = 0.001f;
    [SerializeField] private InGameCamera cam;
    [SerializeField] private ItemBag bag;

    private enum PlayerState{
        Walk,
        Stop,
    }

    [SerializeField] private bool isCamera;

    PlayerState state;

    public override void OnHome()
    {
        state = PlayerState.Walk;
    }

    public override void OnLoad()
    {
        isCamera = true;
    }

    public override void OnMirror()
    {
        isCamera = false;
        //state = PlayerState.Stop;
    }

    public override void OnGameOver()
    {
        state = PlayerState.Stop;
    }

    public void Update()
    {
        if(state == PlayerState.Walk)
        {
            transform.position = transform.position + new Vector3(speed, 0, 0);
            if(isCamera)cam.AddPosition(new Vector3(speed, 0, 0));
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EventTrigger trigger = collision.gameObject.GetComponent<EventTrigger>();
        if(trigger != null){
            trigger.TriggerInvoke();
            return;
        }
        Item item = collision.gameObject.GetComponent<Item>();
        if (item != null)
        {
            if (item.isGrab) return;
            bag.StoreItem(item);
            return;
        }
    }
}
