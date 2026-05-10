using UnityEngine;
using TMPro;

// Minimal HUD that shows cargo and gold using TextMeshPro.
public class SimpleHUD : MonoBehaviour
{
    [SerializeField] private PlayerCargo cargo;
    [SerializeField] private TMP_Text cargoLabel;
    [SerializeField] private TMP_Text goldLabel;

    private void OnEnable()
    {
        if (cargo != null) cargo.OnCargoChanged += Refresh;
        if (GameManager.Instance != null) GameManager.Instance.OnGoldChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (cargo != null) cargo.OnCargoChanged -= Refresh;
        if (GameManager.Instance != null) GameManager.Instance.OnGoldChanged -= Refresh;
    }

    private void Start()
    {
        // GameManager.Instance may not have existed in OnEnable on first load; rebind here.
        if (GameManager.Instance != null) GameManager.Instance.OnGoldChanged += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        if (cargoLabel != null && cargo != null)
        {
            cargoLabel.text = $"Cargo: {cargo.Current} / {cargo.Max}";
        }
        if (goldLabel != null && GameManager.Instance != null)
        {
            goldLabel.text = $"Gold: {GameManager.Instance.Gold}";
        }
    }
}
