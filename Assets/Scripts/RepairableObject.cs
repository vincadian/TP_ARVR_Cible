using UnityEngine;

public class RepairableObject : MonoBehaviour
{
    public void Repair()
    {
        Debug.Log("✔ Réparé: " + gameObject.name);

        GameManager.Instance.RepairObject(gameObject);
    }
}