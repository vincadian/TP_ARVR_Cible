using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Progress")]
    [SerializeField] private int totalToRepair = 3;
    private int repairedCount = 0;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI progressText;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        Debug.Log($"progressText null ? {progressText == null}");
        Debug.Log($"GameManager.Instance existe ? {Instance != null}");
    
        UpdateUI();
    }

    public void RepairObject(GameObject obj)
    {
        if (obj == null)
        {
            Debug.LogWarning("RepairObject: obj NULL");
            return;
        }

        repairedCount++;

        Debug.Log($"✔ Réparé: {obj.name} | {repairedCount}/{totalToRepair}");

        Renderer r = obj.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = Color.green;
            }

        UpdateUI();

        if (repairedCount >= totalToRepair)
        {
            Debug.Log("🎉 Tous les objets réparés !");
        }
    }

    private void UpdateUI()
    {
        if (progressText == null)
        {
            Debug.LogError("❌ progressText NON assigné dans GameManager");
            return;
        }

        progressText.text = $"{repairedCount} / {totalToRepair}";
    }
}