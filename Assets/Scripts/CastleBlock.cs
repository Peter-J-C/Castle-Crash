using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CastleBlock : MonoBehaviour
{
    [SerializeField] private int points = 10;
    [SerializeField] private float fallenAngle = 35f;
    [SerializeField] private float fallenHeight = 0.12f;

    private Rigidbody body;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool scored;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void FixedUpdate()
    {
        if (scored) return;
        float angle = Quaternion.Angle(startRotation, transform.rotation);
        if (angle >= fallenAngle || transform.position.y < startPosition.y - fallenHeight)
        {
            scored = true;
            if (GameManager.Instance != null) GameManager.Instance.AddScore(points);
        }
    }

    public void ResetBlock()
    {
        if (body == null) body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(startPosition, startRotation);
        scored = false;
        body.isKinematic = false;
    }
}
