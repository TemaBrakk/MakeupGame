using DG.Tweening;
using UnityEngine;

public class EyeBrushTool : ColoredMakeupTool
{
    private Vector2 _startPosition = new Vector2(-1f, 1.2f);
    private Vector2 _middlePosition = new Vector2(0f, 1.2f);
    private Vector2 _endPosition = new Vector2(1f, 1.2f);

    public override void ApplyToFace()
    {
        Sequence animation = DOTween.Sequence();
        _currentAnimation = animation;

        animation.Append(transform.DOMove(_startPosition, _stepDuration))
            .Append(transform.DOMove(_middlePosition, _stepDuration).SetEase(Ease.Linear))
            .Join(_face.FadeEyeShadows(0f))
            .AppendCallback(() => _face.ApplyEyeShadows(_color.Color))
            .Append(transform.DOMove(_endPosition, _stepDuration).SetEase(Ease.Linear))
            .Join(_face.FadeEyeShadows(1f))
            .OnComplete(() => ReturnToOriginalPosition());
    }
}
