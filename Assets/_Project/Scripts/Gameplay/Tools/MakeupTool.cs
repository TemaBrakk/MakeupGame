using DG.Tweening;
using UnityEngine;

public abstract class MakeupTool : MonoBehaviour, IClickable
{
    public bool IsReadyToUse { get; protected set; }
    public bool IsInteractable => _currentAnimation == null;

    private Vector3 _originalPosition;
    protected float _stepDuration;
    protected Face _face;
    protected Hand _hand;
    protected Tween _currentAnimation;

    private void Awake()
    {
        _originalPosition = transform.position;
        _stepDuration = 0.5f;
    }

    public virtual void OnClick(Hand hand, Face face)
    {
        _hand = hand;
        _face = face;
    }

    public virtual MakeupTool GetTool()
    {
        if (IsInteractable)
            return this;

        return null;
    }

    public void PickUp()
    {
        if (!IsReadyToUse)
        {
            _hand.StartFollowToolPosition(this);
            IsReadyToUse = true;
            _currentAnimation = transform.DOMove(Vector3.zero, 1f)
                .OnComplete(() => _currentAnimation = null);
        }
    }

    public void OnDrag(Vector3 delta)
    {
        transform.position += delta;
    }

    public Tween ReturnToOriginalPosition()
    {
        _currentAnimation.Kill();
        Sequence animation = DOTween.Sequence();
        _currentAnimation = animation;

        return animation.Append(transform.DOMove(_originalPosition, 1f))
            .Join(transform.DORotate(Vector3.zero, _stepDuration))
            .AppendCallback(() => IsReadyToUse = false)
            .AppendCallback(() => _currentAnimation = null)
            .AppendCallback(() => _hand.ReturnToOriginalPosition());
    }

    public abstract void ApplyToFace();
}
