using UnityEngine;

public class BookTab : MonoBehaviour, IClickable
{
    [SerializeField] private GameObject _page;
    [SerializeField] private GameObject _tab;
    
    private MakeupBook _makeupBook;

    public void Initialize(MakeupBook makeupBook)
    {
        _makeupBook = makeupBook;
    }

    public void OnClick(Hand hand, Face face)
    {
        hand.ReturnToOriginalPosition();
        _makeupBook.SetActivePage(_page, _tab);
    }

    public MakeupTool GetTool()
    {
        return null;
    }
}
