using UnityEngine;
using UnityEngine.UI;

public class UIRepairButton : MonoBehaviour
{
    [SerializeField] private Button repairButton;

    void Awake()
    {
        if (repairButton == null)
        {
            repairButton = GetComponent<Button>();
        }

        repairButton.onClick.AddListener(OnRepairClicked);
    }

    void OnDestroy()
    {
        repairButton.onClick.RemoveListener(OnRepairClicked);
    }

    private void OnRepairClicked()
    {
        Debug.Log("🔘 Repair Button Clicked");

        var selected = ARObjectSelection.Instance?.GetSelectedObject();

        if (selected == null)
        {
            Debug.LogWarning("❌ Aucun objet sélectionné");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("❌ GameManager NULL");
            return;
        }

        GameManager.Instance.RepairObject(selected);
        ARObjectSelection.Instance.ClearSelection();
    }
}