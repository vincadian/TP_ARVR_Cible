
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

 

/// <summary>
/// AR placement controller.
/// First tap: places 5 aligned targets on a detected plane.
/// Subsequent taps: fires a ball forward from the AR camera.
/// Reset button: clears targets/balls and allows re-placement.
/// </summary>
public class ARStandPlacer : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private GameObject ballPrefab;

 

    [Header("AR References")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private ARRaycastManager raycastManager;

 

    [Header("Ball Settings")]
    [SerializeField] private float ballSpawnDistance = 0.3f;
    [SerializeField] private float ballSpeed = 5f;
    [SerializeField] private float ballLifetime = 5f;

 

    private static readonly Vector3[] TargetOffsets =
    {
        new Vector3(-0.4f, 0.12f, 0f),
        new Vector3(-0.2f, 0.12f, 0f),
        new Vector3( 0.0f, 0.12f, 0f),
        new Vector3( 0.2f, 0.12f, 0f),
        new Vector3( 0.4f, 0.12f, 0f),
    };

 

    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private readonly List<GameObject> spawnedTargets = new List<GameObject>();
    private readonly List<GameObject> spawnedBalls = new List<GameObject>();
    private bool standPlaced;
    private bool ignoreTapThisFrame;

 

    private void Awake()
    {
        if (arCamera == null) arCamera = Camera.main;
    }

 

    private void Update()
    {
        if (ignoreTapThisFrame)
        {
            ignoreTapThisFrame = false;
            return;
        }

 

        if (!TryGetTapPosition(out Vector2 screenPos)) return;

 

        // Ignore taps over UI (so the reset button doesn't also fire a ball).
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

 

        if (!standPlaced)
            TryPlaceStand(screenPos);
        else
            FireBall();
    }

 

    private bool TryGetTapPosition(out Vector2 position)
    {
        position = default;

 

        // Touch (device)
        Touchscreen touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
        {
            position = touch.primaryTouch.position.ReadValue();
            return true;
        }

 

        // Mouse (Editor / XR Simulation)
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            position = mouse.position.ReadValue();
            return true;
        }

 

        return false;
    }

 

    private void TryPlaceStand(Vector2 screenPos)
    {
        if (raycastManager == null)
        {
            Debug.LogError("[ARStandPlacer] ARRaycastManager reference missing.");
            return;
        }

 

        if (!raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon))
        {
            Debug.Log("[ARStandPlacer] Tap did not hit a detected plane.");
            return;
        }

 

        Pose hitPose = hits[0].pose;
        Vector3 planeNormal = hitPose.up;
        Vector3 right = Vector3.ProjectOnPlane(arCamera.transform.right, planeNormal).normalized;
        Vector3 forward = Vector3.Cross(planeNormal, right);
        Quaternion rotation = Quaternion.LookRotation(forward, planeNormal);

 

        foreach (Vector3 offset in TargetOffsets)
        {
            Vector3 worldPos = hitPose.position + rotation * offset;
            GameObject t = Instantiate(targetPrefab, worldPos, rotation);
            spawnedTargets.Add(t);
        }

 

        standPlaced = true;
        if (planeManager != null) planeManager.enabled = false;
        Debug.Log("[ARStandPlacer] Stand placed with 5 targets.");
    }

 

    private void FireBall()
    {
        if (ballPrefab == null || arCamera == null) return;

 

        Transform camT = arCamera.transform;
        Vector3 spawnPos = camT.position + camT.forward * ballSpawnDistance;

 

        GameObject ball = Instantiate(ballPrefab, spawnPos, camT.rotation);
        spawnedBalls.Add(ball);

 

        if (ball.TryGetComponent(out Rigidbody rb))
            rb.linearVelocity = camT.forward * ballSpeed;

 

        Destroy(ball, ballLifetime);
    }

 

    /// <summary>
    /// Hook this to the Reset Button's OnClick event in the Inspector.
    /// </summary>
    public void ResetStand()
    {
        foreach (GameObject t in spawnedTargets)
            if (t != null) Destroy(t);
        spawnedTargets.Clear();

 

        foreach (GameObject b in spawnedBalls)
            if (b != null) Destroy(b);
        spawnedBalls.Clear();

 

        standPlaced = false;
        if (planeManager != null) planeManager.enabled = true;
        ignoreTapThisFrame = true;
    }
}

