using UnityEngine;
using DG.Tweening;

public class CreamTool : MakeupTool
{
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

        Vector3 offset = new Vector3(0f, 1f, 0f);
        animation.Append(transform.DOMove(transform.position + offset, _stepDuration))
            .Append(transform.DORotate(new Vector3(0f, 0f, -90f), _stepDuration))
            .Append(_face.FadeAcne())
            .Append(transform.DORotate(new Vector3(0f, 0f, 0f), _stepDuration))
            .OnComplete(() => ReturnToOriginalPosition());
    }
}
