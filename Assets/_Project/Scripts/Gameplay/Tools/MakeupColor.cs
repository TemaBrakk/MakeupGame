using UnityEngine;

public class MakeupColor : MonoBehaviour, IClickable
{
    [SerializeField] private ColoredMakeupTool _tool;
    
    public Sprite Color;

    public void OnClick(Hand hand, Face face)
    {
        _tool.OnClick(hand, face);
        _tool.SetColor(this, hand);
    }

    public MakeupTool GetTool()
    {
        return _tool;
    }
}
