using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using TMPro;

public class ARObjectSelection : MonoBehaviour
{
    public static ARObjectSelection Instance { get; private set; }

    [Header("AR")]
    [SerializeField] private ARRaycastManager raycastManager;
    private Camera arCamera;
    private static List<ARRaycastHit> hits = new();

    [Header("UI World")]
    [SerializeField] private GameObject worldCanvas;
    [SerializeField] private TextMeshProUGUI uiText;
    [SerializeField] private Vector3 offset = new(0.2f, 0.2f, 0f);

    private GameObject selectedObject;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        arCamera = Camera.main;

        if (worldCanvas != null)
            worldCanvas.SetActive(false);
    }

    void Update()
    {
        HandleInput();
        UpdateWorldCanvas();
    }

    void HandleInput()
    {
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            HandleRay(Touchscreen.current.primaryTouch.position.ReadValue());
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleRay(Mouse.current.position.ReadValue());
        }
    }

    void HandleRay(Vector2 screenPos)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            SelectObject(
                hit.collider.attachedRigidbody != null
                    ? hit.collider.attachedRigidbody.gameObject
                    : hit.collider.gameObject
            );

            return;
        }

        Deselect();
    }

    void SelectObject(GameObject obj)
    {
        if (obj == null) return;

        selectedObject = obj;

        Debug.Log("🎯 Selected: " + obj.name);

        if (worldCanvas != null)
        {
            worldCanvas.SetActive(true);

            if (uiText != null)
                uiText.text = "Réparer " + obj.name;
        }
    }

    void Deselect()
    {
        selectedObject = null;

        if (worldCanvas != null)
            worldCanvas.SetActive(false);
    }

    void UpdateWorldCanvas()
    {
        if (selectedObject == null || worldCanvas == null)
            return;

        worldCanvas.transform.position =
            selectedObject.transform.position +
            selectedObject.transform.up * offset.y +
            selectedObject.transform.right * offset.x;

        worldCanvas.transform.LookAt(arCamera.transform);
        worldCanvas.transform.Rotate(0, 180f, 0);
    }

    public GameObject GetSelectedObject()
    {
        return selectedObject;
    }

    public void ClearSelection()
    {
        Deselect();
    }
}