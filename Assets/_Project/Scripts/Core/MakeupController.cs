using DG.Tweening;
using UnityEngine;

public class MakeupController : IUpdatable
{
    private IInputReader _inputReader;
    private Hand _hand;
    private Face _face;

    private MakeupTool _currentTool => _hand.Tool;
    private bool _dragging = false;

    public void Initialize(IInputReader inputReader, Hand hand, Face face)
    {
        _inputReader = inputReader;
        _hand = hand;
        _face = face;

        _inputReader.ClickDown += CheckClick;
        _inputReader.ClickUp += TryApplyTool;
    }

    public void Update(float deltaTime)
    {
        if (_dragging)
            MoveTool();
    }

    private void CheckClick()
    {
        RaycastHit2D hit = Physics2D.Raycast(_inputReader.MousePosition, Vector2.zero);

        if (hit)
        {
            IClickable item;

            if (hit.collider.TryGetComponent(out item))
            {
                HandleClick(item);
            }
        }
    }

    private void HandleClick(IClickable item)
    {
        if (_currentTool == null)
        {
            item.OnClick(_hand, _face);
        }
        else
        {
            if (_currentTool == item.GetTool())
            {
                _dragging = true;
                item.OnClick(_hand, _face);
            }
            else
            {
                if (item.GetTool() != null)
                {
                    _currentTool.ReturnToOriginalPosition()
                        .OnComplete(() => item.OnClick(_hand, _face));
                }
            }
        }
    }

    private void MoveTool()
    {
        Vector2 delta = _inputReader.DeltaMousePosition;
        _currentTool.OnDrag(delta);
    }

    private void TryApplyTool()
    {
        if (_currentTool == null)
            return;
        
        if (Vector2.Distance(_currentTool.transform.position, _face.transform.position) < 0.5f)
        {
            _currentTool.ApplyToFace();
        }

        _dragging = false;
    }

    private void OnDisable()
    {
        _inputReader.ClickDown -= CheckClick;
        _inputReader.ClickUp -= TryApplyTool;
    }
}
