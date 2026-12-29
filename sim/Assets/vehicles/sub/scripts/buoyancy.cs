using UnityEngine;

public class Buoyancy : MonoBehaviour
{
    public Transform robot;            
    public float waterY = 0f;          // height of the water plane
    public float height = 0.3f;        // approx. sub height (m)
    public float buoyancyRatio = 1.0f; // 1 = neutral, >1 floats up
    public float cobAboveCom = 0.05f;  // keeps it upright

    ArticulationBody body;
    Vector3 localCob;
    float totalMass;

    void Start()
    {
        body = GetComponent<ArticulationBody>();
        Vector3 sum = Vector3.zero;
        foreach (var b in robot.GetComponentsInChildren<ArticulationBody>())
        {
            sum += b.worldCenterOfMass * b.mass;
            totalMass += b.mass;
        }
        Vector3 com = sum / totalMass;
        // assumes the sub starts upright
        localCob = transform.InverseTransformPoint(com + Vector3.up * cobAboveCom);

        // stepping shared physics clock. 
        Shared_SimClock.Instance.PreStep += Step;
    }

    void Step(float dt) 
    {
        Vector3 point = transform.TransformPoint(localCob);
        float submerged = Mathf.Clamp01((waterY - point.y) / height + 0.5f);
        float force = totalMass * Physics.gravity.magnitude * buoyancyRatio * submerged;
        body.AddForceAtPosition(Vector3.up * force, point);
        if (Time.frameCount % 60 == 0)
            Debug.Log($"mass={totalMass} force={force} submerged={submerged} y={point.y} waterY={waterY}");
    }
    void OnDestroy()
    {
        if (Shared_SimClock.Instance != null)
            Shared_SimClock.Instance.PreStep -= Step;
    }
}