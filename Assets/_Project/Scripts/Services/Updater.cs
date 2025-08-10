using System.Collections.Generic;
using UnityEngine;

public class Updater : MonoBehaviour
{
    private List<IUpdatable> _updatables;

    public void Initialize()
    {
        _updatables = new List<IUpdatable>();
    }

    private void Update()
    {
        foreach(IUpdatable updatable in _updatables)
            updatable.Update(Time.deltaTime);
    }

    public void AddUptabale(IUpdatable updatable)
    {
        _updatables.Add(updatable);
    }

    public void RemoveUptabale(IUpdatable updatable)
    {
        _updatables.Remove(updatable);
    }
}
