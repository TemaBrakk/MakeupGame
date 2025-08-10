using UnityEngine;

public class MakeupBook
{
    private GameObject _currentPage;
    private GameObject _currentPageTab;

    public void SetActivePage(GameObject page, GameObject tab)
    {
        if (_currentPage != null && _currentPageTab)
        {
            _currentPage.SetActive(false);
            _currentPageTab.SetActive(false);
        }

        _currentPage = page;
        _currentPageTab = tab;

        _currentPage.SetActive(true);
        _currentPageTab.SetActive(true);
    }
}