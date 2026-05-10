using System;
using UnityEngine;

// Tracks how many cargo units the player is carrying.
public class PlayerCargo : MonoBehaviour
{
    [SerializeField] private int startingCargo = 10;
    [SerializeField] private int maxCargo = 50;

    public int Current { get; private set; }
    public int Max => maxCargo;

    public event Action OnCargoChanged;

    private void Awake()
    {
        Current = Mathf.Clamp(startingCargo, 0, maxCargo);
    }

    public void AddCargo(int amount)
    {
        if (amount <= 0) return;
        Current = Mathf.Min(Current + amount, maxCargo);
        OnCargoChanged?.Invoke();
    }

    // Removes up to 'amount' cargo and returns how much was actually removed.
    public int RemoveAll()
    {
        int sold = Current;
        Current = 0;
        OnCargoChanged?.Invoke();
        return sold;
    }
}
