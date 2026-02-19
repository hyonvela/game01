using UnityEngine;

public class Tracker_script1 : MonoBehaviour
{
    private GameObject tracker;
    private Material grassMaterial;

    void Start()
    {
        grassMaterial = GetComponent<Renderer>().material;
        tracker = GameObject.Find("tracker");
    }

    void Update()
    {
        Vector3 trackerPos = tracker.GetComponent<Transform>().position;
        grassMaterial.SetVector("_tracker", trackerPos);
    }
}
