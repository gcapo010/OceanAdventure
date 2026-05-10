using UnityEngine;

// Trigger volume on the dock. When the player enters, all cargo is sold.
[RequireComponent(typeof(Collider))]
public class DockSellZone : MonoBehaviour
{
    [SerializeField] private int goldPerCargo = 10;
    [SerializeField] private string playerTag = "Player";

    private void Reset()
    {
        // Make sure the collider is a trigger by default when the script is added.
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        var cargo = other.GetComponentInParent<PlayerCargo>();
        if (cargo == null || cargo.Current <= 0) return;

        int sold = cargo.RemoveAll();
        int payout = sold * goldPerCargo;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(payout);
        }

        Debug.Log($"Sold {sold} cargo for {payout} gold.");
    }
}
