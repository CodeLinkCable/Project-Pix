using UnityEngine;
using UnityEngine.Splines;

public class EnemyMove : MonoBehaviour
{
    public SplineContainer path;
    public float speed = 2f;

    private float distance = 0f;

    void Update()
    {
        distance += speed * Time.deltaTime;

        float t = distance / path.CalculateLength();

        if (t > 1f)
            return;

        transform.position = path.EvaluatePosition(t);

        Vector3 forward = path.EvaluateTangent(t);
        float angle = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg;
        //transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}