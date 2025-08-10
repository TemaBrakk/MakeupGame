using System;
using UnityEngine;

public interface IInputReader : IUpdatable
{
    public Vector2 MousePosition { get; set; }
    public Vector2 DeltaMousePosition { get; set; }

    public event Action ClickDown;
    public event Action ClickUp;

    public void HandleClickDown();
    public void HandleClickUp();
    public void UpdateMousePosition();
}
