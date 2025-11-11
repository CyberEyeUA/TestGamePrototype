using UnityEngine;

public class EndPoint : MonoBehaviour
{
    private const float GATE_OPEN_DISTANCE = 5f;
    [SerializeField] private Animator gateAnimator;
    [SerializeField] private Transform target;

    private bool isTracking;
    private bool isGateOpen;

    private void Start()
    {
        GameManager.Instance.GameStateMachine.OnStateChanged += ChangeStage;
    }

    private void OnDisable()
    {
        GameManager.Instance.GameStateMachine.OnStateChanged -= ChangeStage;
    }

    private void ChangeStage(GameStateMachine.GameState newState)
    {
        switch (newState)
        {
            default:
                isTracking = false;
                break;
            case GameStateMachine.GameState.PlayerMove:
                isTracking = true;
                break;
        }
    }

    private void FixedUpdate()
    {
        if (isTracking && !isGateOpen)
        {
            if (Vector3.Distance(transform.position, target.position) <= GATE_OPEN_DISTANCE) 
            {
                isGateOpen = true;
                gateAnimator.Play("GateOpen");
            }
        }
    }
}
