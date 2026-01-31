using System;
using UnityEngine;

public class PopupController : MonoBehaviour
{
    public GameObject popup;
    public Camera mainCamera;
    public float offset = 0.4f;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
        popup.SetActive(false);
    }

    public void ShowPopup(GameObject trigger)
    {
        popup.SetActive(true);
        PlaceAboveTrigger(trigger);
    }

    public void HidePopup()
    {
        if (popup)
            popup.SetActive(false);
    }
    
    private void PlaceAboveTrigger(GameObject trigger)
    {
        float triggerHalfHeight = 0;
        Renderer renderer = trigger.GetComponent<Renderer>();
        if (renderer)
            triggerHalfHeight = renderer.bounds.size.y / 2;
        
        Vector3 targetPosition = new Vector3(
            trigger.transform.position.x,
            triggerHalfHeight + trigger.transform.position.y + transform.localScale.y / 2 + offset,
            trigger.transform.position.z);
        Vector3 worldPosition = mainCamera.WorldToScreenPoint(targetPosition);
        transform.position = worldPosition;
    }
    
}
