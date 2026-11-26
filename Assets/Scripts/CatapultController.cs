using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class CatapultController : MonoBehaviour
{
    [Header("Arm Interaction")]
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
    [SerializeField] private float minimumLaunchForce = 1f;
    [SerializeField] private float launchSpeed = 4f;
    [SerializeField] private float firingThreshold = 2f;

    private Transform grabbingHand;

    private Quaternion grabStartRotation;
    private Quaternion restRotation;

    private Vector3 previousHandVector;

    private float currentPullAngle;
    private float shotPullAngle;

    private float rotationDirection = 1f;

    private bool isGrabbed;
    private bool firedThisPull;
    private bool shouldFire;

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

    // ARM GRABBING

    private void OnGrab(SelectEnterEventArgs args)
    {
        grabbingHand = args.interactorObject.transform;

        if (grabbingHand == null || catapultArm == null)
            return;

        Vector3 handPosition =
            transform.InverseTransformPoint(grabbingHand.position);

        Vector3 handVector =
            handPosition - catapultArm.localPosition;

        handVector.z = 0f;

        if (handVector.sqrMagnitude < 0.0001f)
            return;

        previousHandVector = handVector.normalized;

        grabStartRotation = catapultArm.localRotation;

        currentPullAngle = 0f;
        shotPullAngle = 0f;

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

        // Remember how far the player pulled the arm.
        shotPullAngle = currentPullAngle;

        shouldFire = currentPullAngle >= firingThreshold;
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
            currentPullAngle +
            angleChange * rotationDirection * pullMultiplier,
            0f,
            maximumPullAngle
        );

        catapultArm.localRotation =
            grabStartRotation *
            Quaternion.AngleAxis(
                currentPullAngle,
                Vector3.forward
            );
    }

    // ARM RETURN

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
            Quaternion.AngleAxis(
                currentPullAngle,
                Vector3.forward
            );

        // Fire when the returning arm crosses the threshold.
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

    // MAIN UPDATE

    private void Update()
    {
        if (isGrabbed)
            UpdateArm();
        else
            ReturnArm();
    }

    // SOCKET RE-ENABLE

    private IEnumerator ReenableSocket()
    {
        yield return new WaitForSeconds(0.5f);

        if (projectileSocket != null)
            projectileSocket.enabled = true;
    }

    // PROJECTILE FIRING

    private void Fire()
    {
        if (firedThisPull)
            return;

        firedThisPull = true;

        if (projectileSocket == null ||
            !projectileSocket.hasSelection)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.SetMessage(
                    "Load a cannonball first!"
                );

            return;
        }

        XRGrabInteractable selected =
            projectileSocket.firstInteractableSelected
            as XRGrabInteractable;

        if (selected == null)
            return;

        Projectile projectile =
            selected.GetComponent<Projectile>();

        if (projectile == null)
            return;

        XRInteractionManager manager =
            projectileSocket.interactionManager;

        if (manager == null)
            return;

        // Release the cannonball from the socket first.
        manager.SelectExit(
            (IXRSelectInteractor)projectileSocket,
            (IXRSelectInteractable)selected
        );

        // Prevent the socket from immediately grabbing it again.
        projectileSocket.enabled = false;

        projectile.transform.SetParent(null, true);

        Vector3 direction = launchDirection != null
            ? launchDirection.forward
            : catapultArm.forward;

        // Calculate launch strength from pull distance.
        float pullStrength = Mathf.InverseLerp(
            firingThreshold,
            maximumPullAngle,
            shotPullAngle
        );

        float shotForce = Mathf.Lerp(
            minimumLaunchForce,
            launchSpeed,
            pullStrength
        );

        projectile.Launch(
            direction.normalized,
            shotForce
        );

        StartCoroutine(ReenableSocket());

        if (GameManager.Instance != null)
            GameManager.Instance.SetMessage("Nice shot!");
    }

    // RESET

    public void ResetCatapult()
    {
        isGrabbed = false;

        grabbingHand = null;

        currentPullAngle = 0f;
        shotPullAngle = 0f;

        firedThisPull = false;
        shouldFire = false;

        if (catapultArm != null)
            catapultArm.localRotation = restRotation;

        if (projectileSocket != null)
            projectileSocket.enabled = true;
    }
}




