using DG.Tweening;
using UnityEngine;

public class Hand : MonoBehaviour
{
    public MakeupTool Tool => _tool;

    private Vector3 _originalPosition;
    private Tween _currentAnimation;
    private MakeupTool _tool;

    private void Awake()
    {
        _originalPosition = transform.position;
    }

    private void Update()
    {
        FollowToolPosition();
    }

    private void FollowToolPosition()
    {
        if (_tool == null)
            return;

        Vector3 toolPosition = _tool.transform.position;
        toolPosition.z = transform.position.z;
        transform.position = toolPosition;
    }

    public Tween MoveToTool(MakeupTool tool)
    {
        float duration = 0f;
        
        if (_tool != tool)
            duration = 1f;

        Vector3 toolPosition = tool.transform.position;
        toolPosition.z = transform.position.z;

        _currentAnimation.Kill();
        _currentAnimation = transform.DOMove(toolPosition, duration);
        return _currentAnimation;
    }

    public void StartFollowToolPosition(MakeupTool tool)
    {
        _tool = tool;
    }

    public void ReturnToOriginalPosition()
    {
        _tool = null;
        _currentAnimation.Kill();
        _currentAnimation = transform.DOMove(_originalPosition, 1f);
    }
}
