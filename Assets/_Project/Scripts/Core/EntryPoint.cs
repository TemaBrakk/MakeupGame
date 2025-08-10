using UnityEngine;
using UnityEngine.UI;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private Hand _hand;
    [SerializeField] private Face _face;

    [SerializeField] private BookTab[] _bookTabs;

    [SerializeField] private Updater _updater;

    [SerializeField] private UI _ui;
    [SerializeField] private Button _menuButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _exitButton;
    [SerializeField] private GameObject _menuWindow;

    private MakeupBook _makeupBook;
    private IInputReader _inputReader;
    private MakeupController _makeupController;

    private void Awake()
    {
        InitializeUpdater();
        InitializeInputReader();
        InitializeBookTabs();
        InitializeMakeupController();
        InitializeUI();
    }

    private void InitializeUpdater()
    {
        _updater.Initialize();
    }

    private void InitializeInputReader()
    {
        _inputReader = new KeyboardInputReader();
        _updater.AddUptabale(_inputReader);
    }

    private void InitializeBookTabs()
    {
        _makeupBook = new MakeupBook();

        foreach (BookTab tab in _bookTabs)
            tab.Initialize(_makeupBook);
    }

    private void InitializeMakeupController()
    {
        _makeupController = new MakeupController();
        _makeupController.Initialize(_inputReader, _hand, _face);
        _updater.AddUptabale(_makeupController);
    }

    private void InitializeUI()
    {
        _ui = new UI();
        _ui.Initialize(_menuButton, _resumeButton, _exitButton, _menuWindow);
    }

    private void OnDestroy()
    {
        _ui.OnDestroy();
    }
}
