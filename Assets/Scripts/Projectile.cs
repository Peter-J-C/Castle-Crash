using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    private Rigidbody body;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool launched;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public void Launch(Vector3 velocity)
    {
        if (launched) return;
        if (GameManager.Instance != null && !GameManager.Instance.TryUseAmmo()) return;
        launched = true;
        body.isKinematic = false;
        body.linearVelocity = velocity;
        body.angularVelocity = Random.insideUnitSphere * 4f;
        if (GameManager.Instance != null) GameManager.Instance.SetMessage("Nice shot!");
        StartCoroutine(CheckLaunch());
    }
    
    private System.Collections.IEnumerator CheckLaunch()
    {
        yield return new WaitForSeconds(0.2f);

        Debug.Log("Position after 0.2s: " + transform.position);
        Debug.Log("Velocity after 0.2s: " + body.linearVelocity);
        Debug.Log("Is Kinematic: " + body.isKinematic);
    }
    
    public void ResetProjectile()
    {
        body.isKinematic = true;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(startPosition, startRotation);
        launched = false;
    }

    public bool IsLaunched => launched;
}
