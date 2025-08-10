using DG.Tweening;
using UnityEngine;

public abstract class ColoredMakeupTool : MakeupTool
{
    [SerializeField] private SpriteRenderer _tail;

    protected MakeupColor _color;

    public void SetColor(MakeupColor color, Hand hand)
    {
        if (_currentAnimation != null)
            _currentAnimation.Kill();

        _color = color;

        IsReadyToUse = false;

        _hand.MoveToTool(this)
            .OnComplete(() => StartAnimation());
    }

    private void StartAnimation()
    {
        Vector2 offset = new Vector2(0f, 0.8f);
        Vector2 colorPosition = _color.transform.position;
        Vector3 rotation = new Vector3(0f, 0f, 180f);
        colorPosition += offset;
        float stepDuration = 0.3f;

        Sequence animation = DOTween.Sequence();
        _currentAnimation = animation;

        animation.AppendCallback(() => _hand.StartFollowToolPosition(this))
            .Append(transform.DOMove(colorPosition + offset, stepDuration))
            .Join(transform.DORotate(rotation, stepDuration))
            .Append(transform.DOMove(colorPosition, stepDuration))
            .Join(_tail.DOFade(0f, stepDuration))
            .AppendCallback(() => _tail.sprite = _color.GetComponent<SpriteRenderer>().sprite)
            .Append(transform.DOMove(colorPosition + offset, stepDuration))
            .Append(transform.DOMove(colorPosition, stepDuration))
            .Join(_tail.DOFade(1f, stepDuration))
            .Append(transform.DOMove(colorPosition + offset, stepDuration))
            .Append(transform.DORotate(Vector3.zero, stepDuration))
            .AppendCallback(() => PickUp());
    }
}
