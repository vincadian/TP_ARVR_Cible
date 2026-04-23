using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject caissePrefab;
    [SerializeField] private GameObject ballPrefab;

    [Header("Points de spawn")]
    [SerializeField] private Transform[] caisseSpawns;
    [SerializeField] private Transform[] ballSpawns;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;

    private List<GameObject> currentCaisses = new List<GameObject>();
    private List<GameObject> currentBalls = new List<GameObject>();

    // Stocke la rotation initiale des caisses
    private Dictionary<GameObject, Quaternion> initialRotations = new Dictionary<GameObject, Quaternion>();

    void Start()
    {
        SpawnAll();
    }

    void Update()
    {
        int tombees = 0;

        foreach (var c in currentCaisses)
        {
            if (c == null) continue;

            Quaternion startRot = initialRotations[c];

            float angle = Quaternion.Angle(c.transform.rotation, startRot);

            // Si la caisse est inclinée de plus de 40°
            if (angle > 40f)
                tombees++;
        }

        if (scoreText != null)
            scoreText.text = $"Caisses tombées : {tombees} / {currentCaisses.Count}";
    }

    public void ResetGame()
    {
        foreach (var c in currentCaisses)
            if (c != null) Destroy(c);

        foreach (var b in currentBalls)
            if (b != null) Destroy(b);

        currentCaisses.Clear();
        currentBalls.Clear();
        initialRotations.Clear();

        SpawnAll();
    }

    private void SpawnAll()
    {
        // Spawn des caisses
        foreach (Transform s in caisseSpawns)
        {
            GameObject caisse = Instantiate(caissePrefab, s.position, s.rotation);

            currentCaisses.Add(caisse);

            // Sauvegarde de la rotation initiale (ex : X = 90°)
            initialRotations[caisse] = caisse.transform.rotation;
        }

        // Spawn des balles
        foreach (Transform s in ballSpawns)
        {
            GameObject ball = Instantiate(ballPrefab, s.position, s.rotation);

            currentBalls.Add(ball);
        }
    }
}