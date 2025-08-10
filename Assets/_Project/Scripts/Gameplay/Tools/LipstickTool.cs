using DG.Tweening;
using UnityEngine;

public class LipstickTool : MakeupTool
{
    public Sprite Color;

    private Vector2 _startPosition = new Vector2(-0.5f, 1f);
    private Vector2 _middlePosition = new Vector2(0f, 1f);
    private Vector2 _endPosition = new Vector2(0.5f, 1f);

    private float _durationOfStep = 0.5f;

    public override void OnClick(Hand hand, Face face)
    {
        base.OnClick(hand, face);
        _hand.MoveToTool(this)
            .OnComplete(() => PickUp());
    }

    public override void ApplyToFace()
    {
        Sequence animation = DOTween.Sequence();
        _currentAnimation = animation;

        animation.Append(transform.DOMove(_startPosition, _durationOfStep))
            .Append(transform.DOMove(_middlePosition, _durationOfStep).SetEase(Ease.Linear))
            .Join(_face.FadeLips(0f))
            .AppendCallback(() => _face.ApplyLips(Color))
            .Append(transform.DOMove(_endPosition, _durationOfStep).SetEase(Ease.Linear))
            .Join(_face.FadeLips(1f))
            .OnComplete(() => ReturnToOriginalPosition());
    }
}
