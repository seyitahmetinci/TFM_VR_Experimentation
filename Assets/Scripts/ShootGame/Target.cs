using System;
using UnityEngine;

public class Target : MonoBehaviour, IShootable
{
    public event Action WasHit;
    public void TakeHit()
    {
        WasHit?.Invoke();
    }

}
