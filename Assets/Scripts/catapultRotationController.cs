using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CatapultRotationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRBaseInteractable rotationHandle;
    [SerializeField] private Transform rotationRoot;

    [Header("Settings")]
    [SerializeField] private float rotationMultiplier = 1f;

    private Transform rotatingHand;
    private Vector3 startingHandDirection;
    private Quaternion startingRotation;
    private bool isRotating;

    private void OnEnable()
    {
        if (rotationHandle != null)
        {
            rotationHandle.selectEntered.AddListener(OnGrab);
            rotationHandle.selectExited.AddListener(OnRelease);
        }
    }

    private void OnDisable()
    {
        if (rotationHandle != null)
        {
            rotationHandle.selectEntered.RemoveListener(OnGrab);
            rotationHandle.selectExited.RemoveListener(OnRelease);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        rotatingHand = args.interactorObject.transform;

        if (rotatingHand == null || rotationRoot == null)
            return;

        startingHandDirection = GetHandDirection();

        if (startingHandDirection.sqrMagnitude < 0.001f)
            return;

        startingRotation = rotationRoot.rotation;
        isRotating = true;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isRotating = false;
        rotatingHand = null;
    }

    private Vector3 GetHandDirection()
    {
        Vector3 direction = rotatingHand.position - rotationRoot.position;
        direction.y = 0f;
        return direction.normalized;
    }

    private void Update()
    {
        if (!isRotating || rotatingHand == null || rotationRoot == null)
            return;

        Vector3 currentDirection = GetHandDirection();

        if (currentDirection.sqrMagnitude < 0.001f)
            return;

        float angle = Vector3.SignedAngle(
            startingHandDirection,
            currentDirection,
            Vector3.up
        );

        rotationRoot.rotation =
            Quaternion.AngleAxis(
                angle * rotationMultiplier,
                Vector3.up
            ) * startingRotation;
    }
}

