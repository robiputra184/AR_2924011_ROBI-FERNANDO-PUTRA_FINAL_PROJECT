using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MotherboardTracker : MonoBehaviour
{
    public ARTrackedImageManager imageManager;
    public GameObject prefab;
    public GameObject infoPanel;
    public ARObjectController controller;
    public bool useSimulation = true;   // true = pakai tombol Found/Lost
    public Transform simulatedMarker;

    GameObject model;

    void Update()
    {
        if (useSimulation || imageManager == null) return;

        foreach (var img in imageManager.trackables)
        {
            if (img.referenceImage.name == "Motherboard" &&
                img.trackingState == TrackingState.Tracking)
            {
                Show(img.transform);
                return;
            }
        }
        Hide();
    }

    void Show(Transform marker)
    {
        if (model == null)   // dibuat sekali saja, tidak dobel saat Recover
        {
            model = Instantiate(prefab, marker);
            controller.SetTarget(model.transform);
        }
        model.SetActive(true);
        infoPanel.SetActive(true);
    }

    public void SimulateFound()
    {
        Debug.Log("Found diklik");
        Show(simulatedMarker);
    }

    public void Hide()
    {
        if (model != null) model.SetActive(false);
        infoPanel.SetActive(false);
    }
}
