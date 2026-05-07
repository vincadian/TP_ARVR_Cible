using UnityEngine;
using UnityEngine.UI;

public class RepairButtonUI : MonoBehaviour
{
    private RepairableObject target;

    void Start()
    {
        target = GetComponentInParent<RepairableObject>();

        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        if (target == null) return;

        target.Repair();
    }
}