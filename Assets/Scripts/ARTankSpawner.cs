using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class ARTankSpawner : MonoBehaviour
{
    public GameObject tankPrefab;
    private GameObject spawnedTank;
    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    private void Update()
    {
        Vector2 inputPosition = Vector2.zero;
        bool isInputActive = false;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            inputPosition = Input.GetTouch(0).position;
            isInputActive = true;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            inputPosition = Input.mousePosition;
            isInputActive = true;
        }

        if (isInputActive)
        {
            if (raycastManager.Raycast(inputPosition, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;

                if (spawnedTank == null)
                {
                    spawnedTank = Instantiate(tankPrefab, hitPose.position, hitPose.rotation);
                }
                else
                {
                    spawnedTank.transform.position = hitPose.position;
                    spawnedTank.transform.rotation = hitPose.rotation;
                }
            }
        }
    }
}
