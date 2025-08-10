using System;
using UnityEngine;

public class KeyboardInputReader : IInputReader
{
    public Vector2 MousePosition { get; set; }
    public Vector2 DeltaMousePosition { get; set; }

    public event Action ClickDown;
    public event Action ClickUp;

    private Vector2 _lastFrameMousePosition;

    public void Update(float deltaTime)
    {
        HandleClickDown();
        HandleClickUp();
        UpdateMousePosition();
    }

    public void HandleClickDown()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
            ClickDown?.Invoke();
    }

    public void HandleClickUp()
    {
        if (Input.GetKeyUp(KeyCode.Mouse0))
            ClickUp?.Invoke();
    }

    public void UpdateMousePosition()
    {
        MousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        DeltaMousePosition = MousePosition - _lastFrameMousePosition;
        _lastFrameMousePosition = MousePosition;
    }
}
