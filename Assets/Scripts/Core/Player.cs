using UnityEngine;

public class Player : Entity
{
    private const string END_POINT_TAG = "EndPoint";
    private const float SAFE_OFFSET = 1.1f;

    private IMovable moveController;
    private Transform destinationTarget;

    public void Init(Transform destinationTarget) => this.destinationTarget = destinationTarget;

    public void Inject(IMovable moveController) => this.moveController = moveController;

    public override void DecreaseScale(float value)
    {
        float setSize = transform.localScale.x - value;
        setSize = Mathf.Clamp(setSize, MinSize, StartSize);

        transform.localScale = new Vector3(setSize, setSize, setSize);
        if (setSize <= MinSize)
        {
            GameManager.Instance.GameStateMachine.SetState(GameStateMachine.GameState.GameLoose);
        }
    }

    public void CalculateSafeDistance()
    {
        float distanceToEnd = Vector3.Distance(transform.position, destinationTarget.position);

        if (Physics.SphereCast(transform.position, transform.lossyScale.x * 0.5f, transform.forward, out RaycastHit hit, distanceToEnd))
        {
            if (hit.collider.CompareTag(END_POINT_TAG))
            {
                Debug.Log("Move player to Comlete");
                moveController.MoveToPoint(destinationTarget.position, true);
            }
            else
            {
                float safeDistance = hit.distance - SAFE_OFFSET;
                safeDistance = Mathf.Max(safeDistance, 0f);
                Debug.Log($"Hit [{hit.transform.name}] at {hit.distance:F2}. Safe move: {safeDistance:F2}");

                Vector3 targetPoint = transform.position + (transform.forward * safeDistance);
                moveController.MoveToPoint(targetPoint, false);
            }
        }
    }
}
