using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineContainer))]
public class SpawnHouseSpline : MonoBehaviour
{
    public GameObject housePrefab;
    public int numberOfHouses;
    [Tooltip("Additional rotation around the house's vertical axis, in degrees.")]
    public float rotationOffset;

    void Start()
    {
        var splineContainer = GetComponent<SplineContainer>();
        if (splineContainer == null || splineContainer.Spline == null || splineContainer.Spline.Count < 2)
        {
            Debug.LogError("A spline with at least two knots is required to spawn houses.", this);
            return;
        }

        if (housePrefab == null || numberOfHouses <= 0)
        {
            Debug.LogError("Assign a house prefab and set the number of houses to at least one.", this);
            return;
        }

        for (int i = 0; i < numberOfHouses; i++)
        {
            float t = numberOfHouses == 1
                ? 0f
                : (float)i / (splineContainer.Spline.Closed ? numberOfHouses : numberOfHouses - 1);
            Vector3 position = splineContainer.EvaluatePosition(t);
            Vector3 direction = splineContainer.EvaluateTangent(t);
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.000000000001f)
            {
                float nearbyT = t <= 0.5f ? t + 0.001f : t - 0.001f;
                Vector3 nearbyPosition = splineContainer.EvaluatePosition(nearbyT);
                direction = nearbyT > t ? nearbyPosition - position : position - nearbyPosition;
                direction.y = 0f;
            }

            if (direction.sqrMagnitude < 0.000000000001f)
            {
                Debug.LogWarning($"Cannot determine a horizontal spline direction for house {i + 1}; skipping it.", this);
                continue;
            }

            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up)
                * Quaternion.Euler(0f, 90f + rotationOffset, 0f)
                * housePrefab.transform.rotation;
            Instantiate(housePrefab, position, rotation);
        }
    }
}
