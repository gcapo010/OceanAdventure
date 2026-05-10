using System;
using UnityEngine;

// Holds singleplayer-only economy state. Simple singleton for easy access.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int startingGold = 0;

    public int Gold { get; private set; }

    public event Action OnGoldChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Gold = startingGold;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        Gold += amount;
        OnGoldChanged?.Invoke();
    }
}
