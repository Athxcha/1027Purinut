using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TouchInputReader : MonoBehaviour
{
    private MyGameActions inputActions;

    private Vector2 startTouchPosition;
    private Vector2 endTouchPosition;

    [SerializeField] private float minSwipeDistance = 50f;

    private PlayerController player;

    private void Awake()
    {
        inputActions = new MyGameActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();

        inputActions.Touch.PrimaryContact.started += OnTouchStarted;
        inputActions.Touch.PrimaryContact.canceled += OnTouchEnded;
    }

    private void OnDisable()
    {
        inputActions.Touch.PrimaryContact.started -= OnTouchStarted;
        inputActions.Touch.PrimaryContact.canceled -= OnTouchEnded;

        inputActions.Disable();
    }

    private void OnTouchStarted(InputAction.CallbackContext context)
    {
        startTouchPosition = inputActions.Touch.PrimaryPosition.ReadValue<Vector2>();
    }

    private void OnTouchEnded(InputAction.CallbackContext context)
    {
        endTouchPosition = inputActions.Touch.PrimaryPosition.ReadValue<Vector2>();

        DetectSwipe();
    }

    private void DetectSwipe()
{
    if (player == null)
    {
        player = FindFirstObjectByType<PlayerController>();

        if (player == null)
            return;
    }

    Vector2 swipeDelta = endTouchPosition - startTouchPosition;

    // แตะสั้น = โจมตี
    if (swipeDelta.magnitude < minSwipeDistance)
    {
        player.DoubleTapAttack();
        return;
    }

    // เอาทิศนิ้วจริงๆ
    Vector2 direction = swipeDelta.normalized;

    player.SwipeMove(direction);
}
}