public class LoofahTool : MakeupTool
{
    public override void OnClick(Hand hand, Face face)
    {
        base.OnClick(hand, face);
        ApplyToFace();
    }

    public override MakeupTool GetTool()
    {
        return null;
    }

    public override void ApplyToFace()
    {
        _face.RemoveMakeup();
        ReturnToOriginalPosition();
    }
}
