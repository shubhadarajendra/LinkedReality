using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Templates.MR;

public class GiftsOnFloor : MonoBehaviour
{
    public GameObject[] gifts;             // red, yellow, green
    public GameObject coachingUI;          // the template's Coaching UI
    public ARFeatureController features;
    public ARPlaneManager planeManager;
    public float distance = 1.2f;          // metres in front of the player
    public float spacing = 0.5f;           // metres between boxes

    bool placed;

    void Awake()
    {
        foreach (var g in gifts) g.SetActive(false);
    }

    // Connect the Continue button to this
    public void ShowGifts()
    {
        if (placed) return;
        placed = true;
        StartCoroutine(Place());
    }

    IEnumerator Place()
    {
        coachingUI.transform.localScale = Vector3.zero;
        features.TogglePassthrough(true);
        features.TogglePlanes(true);
        features.TogglePlaneVisualization(false);

        // Wait up to 3 seconds for the floor. Otherwise use height 0.
        float floorY = 0f;
        for (float t = 0; t < 3f; t += 0.25f)
        {
            if (TryFindFloor(out floorY)) break;
            yield return new WaitForSeconds(0.25f);
        }

        var head = Camera.main.transform;
        var forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        var right = Vector3.Cross(Vector3.up, forward);

        for (int i = 0; i < gifts.Length; i++)
        {
            var target = head.position + forward * distance
                         + right * (i - (gifts.Length - 1) / 2f) * spacing;
            var gift = gifts[i];
            gift.SetActive(true);

            var anim = gift.GetComponentInChildren<Animator>();
            if (anim) anim.enabled = false;   // stays still until touched

            var renderers = gift.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) continue;
            var bounds = renderers[0].bounds;
            foreach (var r in renderers) bounds.Encapsulate(r.bounds);

            gift.transform.position += new Vector3(
                target.x - bounds.center.x,
                floorY - bounds.min.y,
                target.z - bounds.center.z);
        }
    }

    bool TryFindFloor(out float y)
    {
        y = 0f;
        foreach (var plane in planeManager.trackables)
        {
            if ((plane.classifications & PlaneClassifications.Floor) == 0) continue;
            y = plane.transform.position.y;
            return true;
        }
        return false;
    }
}