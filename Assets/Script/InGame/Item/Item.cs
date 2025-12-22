using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class Item : MonoBehaviour, 
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler{
    
    // boolでboxに戻るか決めれる
    public event Action onGrab;
    public event Action onCancelGrab;
    public event Action<bool> onDrop;

    // 揺れるアニメーション用
    [SerializeField] private float moveDistance = 0.2f;
    [SerializeField] private float duration = 1.0f;

    private Tween _floatingTween;

    // 元のサイズを記憶しておく変数
    private Vector3 _originalScale;

    public bool isGrab { get; private set; }
    public bool isReactor { get; set; }

    public bool isMirror{  get; set; }

    public bool isBack{  get; set; }

    private enum ItemState{
        OnLoad,
        OnBag,
        OnGrab
    }

    private ItemState state;

    // ドラッグするときの
    private Vector3 offset;

    private void Start()
    {
        isBack = false;
        _floatingTween = transform.DOLocalMoveY(transform.localPosition.y + moveDistance, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(UnityEngine.Random.Range(0f, 1f));
        ChangeState(ItemState.OnLoad);
        // ゲーム開始時のサイズを基準として記憶する
        _originalScale = transform.localScale;
    }

    private void Update()
    {
        if (isGrab)
        {
            transform.position = GetMouseWorldPosition() + offset;
        }
    }

    public void CopyInit(){
        isMirror = true;
        ChangeState(ItemState.OnBag);
        _originalScale = transform.localScale;
        offset = Vector3.zero;
    }

    public void SetPosition(Vector2 pos){
        _floatingTween?.Kill();
        transform.position = pos;
        ChangeState(ItemState.OnBag);
        
    }

    private void ChangeState(ItemState newState){
        state = newState;
        switch(newState){
            case ItemState.OnLoad:
                _floatingTween.Play();
                break;
            case ItemState.OnBag:
                _floatingTween.Pause();
                break;
            case ItemState.OnGrab:
                _floatingTween.Pause();
                break;
        }
    }

    public void CancelGrab(){
        onCancelGrab?.Invoke();
        isGrab = false;
    }

    void OnDestroy()
    {
        _floatingTween?.Kill();
    }

    // サイズ変更
    [SerializeField, Tooltip("拡大する倍率（例: 1.2 で20%拡大）")]
    private float scaleFactor = 1.2f;

    [SerializeField, Tooltip("アニメーションにかかる時間")]
    private float size_duration = 0.3f;

    [SerializeField, Tooltip("使用するイージング（動きの質感）")]
    private Ease easeType = Ease.OutBack; // 少し弾むような動き

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (state != ItemState.OnBag) return;
        // 重要：連続でホバーされた時に挙動がおかしくならないよう、
        // このオブジェクトで実行中のスケールアニメーションを一旦停止・破棄する
        transform.DOKill(complete: true); // complete:trueで現在のTweenを完了状態にする

        // 目標のサイズを計算
        Vector3 targetScale = _originalScale * scaleFactor;

        // 拡大アニメーションを再生
        transform.DOScale(targetScale, size_duration).SetEase(easeType);
    }

    // マウスカーソルがオブジェクトから離れた時
    public void OnPointerExit(PointerEventData eventData)
    {
        if (state != ItemState.OnBag) return;
        // 実行中のアニメーションを停止
        transform.DOKill(complete: true);

        // 元のサイズに戻すアニメーションを再生
        transform.DOScale(_originalScale, duration).SetEase(easeType);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (state != ItemState.OnBag) return;
        isGrab = true;
        ChangeState(ItemState.OnGrab);
        onGrab?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (state != ItemState.OnGrab) return;
        isGrab = false;

        // マウスのスクリーン座標をワールド座標に変換
        Vector3 mouseWorldPos = GetMouseWorldPosition();

        // オブジェクトの現在地とマウス位置の差（オフセット）を計算
        offset = transform.position - mouseWorldPos;

        if (isReactor) {
            onDrop?.Invoke(isBack); 
        }
        else{
        // もしなにもないとこで離したら
            onCancelGrab?.Invoke();
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        // マウス座標を取得（2DなのでZ軸はカメラとの距離を考慮）
        Vector3 mousePoint = Input.mousePosition;

        // 2Dの場合、カメラのZ座標の絶対値を指定することが一般的
        mousePoint.z = Mathf.Abs(Camera.main.transform.position.z);

        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    
}
