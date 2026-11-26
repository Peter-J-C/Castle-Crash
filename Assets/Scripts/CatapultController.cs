using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class CatapultController : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private XRBaseInteractable armInteractable;

    [Header("Catapult References")]
    [SerializeField] private Transform catapultArm;
    [SerializeField] private XRSocketInteractor projectileSocket;
    [SerializeField] private Transform launchDirection;

    [Header("Arm Rotation")]
    [SerializeField] private float maximumPullAngle = 70f;
    [SerializeField] private float pullMultiplier = 1f;
    [SerializeField] private float returnSpeed = 180f;

    [Header("Firing")]
    [SerializeField] private float launchSpeed = 12f;
    [SerializeField] private float firingThreshold = 15f;

    private Transform grabbingHand;
    private Quaternion grabStartRotation;
    private Quaternion restRotation;

    private float currentPullAngle;

    private bool isGrabbed;
    private bool firedThisPull;
    private bool shouldFire;

    private Vector3 previousHandVector;
    private float rotationDirection = 1f;

    private void Awake()
    {
        if (catapultArm != null)
            restRotation = catapultArm.localRotation;
    }

    private void OnEnable()
    {
        if (armInteractable != null)
        {
            armInteractable.selectEntered.AddListener(OnGrab);
            armInteractable.selectExited.AddListener(OnRelease);
        }
    }

    private void OnDisable()
    {
        if (armInteractable != null)
        {
            armInteractable.selectEntered.RemoveListener(OnGrab);
            armInteractable.selectExited.RemoveListener(OnRelease);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        grabbingHand = args.interactorObject.transform;

        if (grabbingHand == null || catapultArm == null)
            return;

        Vector3 handPosition =
            transform.InverseTransformPoint(grabbingHand.position);

        Vector3 handVector = handPosition - catapultArm.localPosition;
        handVector.z = 0f;

        if (handVector.sqrMagnitude < 0.0001f)
            return;

        previousHandVector = handVector.normalized;

        grabStartRotation = catapultArm.localRotation;
        currentPullAngle = 0f;

        isGrabbed = true;
        firedThisPull = false;
        shouldFire = false;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (!isGrabbed)
            return;

        isGrabbed = false;
        grabbingHand = null;

        shouldFire = currentPullAngle >= firingThreshold;
    }

    private void Update()
    {
        if (isGrabbed)
        {
            if (grabbingHand != null)
                UpdateArm();

            return;
        }

        ReturnArm();
    }

    private void UpdateArm()
    {
        if (grabbingHand == null)
            return;

        Vector3 handPosition =
            transform.InverseTransformPoint(grabbingHand.position);

        Vector3 currentHandVector =
            handPosition - catapultArm.localPosition;

        currentHandVector.z = 0f;

        if (currentHandVector.sqrMagnitude < 0.0001f)
            return;

        currentHandVector.Normalize();

        float angleChange = Vector3.SignedAngle(
            previousHandVector,
            currentHandVector,
            Vector3.forward
        );

        previousHandVector = currentHandVector;

        currentPullAngle = Mathf.Clamp(
            currentPullAngle + angleChange * rotationDirection * pullMultiplier,
            0f,
            maximumPullAngle
        );

        catapultArm.localRotation =
            grabStartRotation *
            Quaternion.AngleAxis(currentPullAngle, Vector3.forward);
    }

    private void ReturnArm()
    {
        if (catapultArm == null || currentPullAngle <= 0f)
            return;

        float previousAngle = currentPullAngle;

        currentPullAngle = Mathf.MoveTowards(
            currentPullAngle,
            0f,
            returnSpeed * Time.deltaTime
        );

        catapultArm.localRotation =
            restRotation *
            Quaternion.AngleAxis(currentPullAngle, Vector3.forward);

        // Fire when the returning arm crosses the firing threshold.
        if (shouldFire &&
            previousAngle >= firingThreshold &&
            currentPullAngle < firingThreshold)
        {
            Fire();
            shouldFire = false;
        }

        if (currentPullAngle <= 0.01f)
        {
            currentPullAngle = 0f;
            catapultArm.localRotation = restRotation;
            shouldFire = false;
        }
    }

    private System.Collections.IEnumerator ReenableSocket()
    {
        yield return new WaitForSeconds(0.5f);

        if (projectileSocket != null)
            projectileSocket.enabled = true;
    }

    private void Fire()
    {
        if (firedThisPull)
            return;

        firedThisPull = true;

        if (projectileSocket == null || !projectileSocket.hasSelection)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.SetMessage("Load a cannonball first!");

            return;
        }

        XRGrabInteractable selected =
            projectileSocket.firstInteractableSelected as XRGrabInteractable;

        if (selected == null)
            return;

        Projectile projectile = selected.GetComponent<Projectile>();

        if (projectile == null)
            return;

        XRInteractionManager manager =
            projectileSocket.interactionManager;

        if (manager == null)
            return;

        // Release the projectile BEFORE disabling the socket.
        manager.SelectExit(
            (IXRSelectInteractor)projectileSocket,
            (IXRSelectInteractable)selected
        );

        // Prevent the socket from grabbing the projectile again.
        projectileSocket.enabled = false;

        // Ensure the projectile is no longer parented to the socket.
        projectile.transform.SetParent(null, true);

        Vector3 direction = launchDirection != null
            ? launchDirection.forward
            : catapultArm.forward;

        // Launch the projectile using its own physics script.
        projectile.Launch(direction.normalized * launchSpeed);

        // Allow the projectile time to leave the socket area.
        StartCoroutine(ReenableSocket());

        if (GameManager.Instance != null)
            GameManager.Instance.SetMessage("Nice shot!");
    }

    public void ResetCatapult()
    {
        isGrabbed = false;
        grabbingHand = null;
        currentPullAngle = 0f;
        firedThisPull = false;
        shouldFire = false;

        if (catapultArm != null)
            catapultArm.localRotation = restRotation;

        if (projectileSocket != null)
            projectileSocket.enabled = true;
    }
}


