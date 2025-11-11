using UnityEngine;

public class MoveController : MonoBehaviour, IMovable
{
    private bool isMoving = false;
    private Vector3 point;

    [SerializeField] private float moveTime = 2f;
    [SerializeField] private float moveSpeed = 5;
    [SerializeField] private float stopDistance = 0.1f;
    [SerializeField] private float minimalMoveDistance = 0.1f;

    private bool isDestinationFinish;
    public void MoveToPoint(Vector3 point, bool isDestinationFinish)
    {
        this.point = point;
        this.isDestinationFinish = isDestinationFinish;

        if (Vector3.Distance(transform.position, point) >= minimalMoveDistance)
        {
            isMoving = true;
            GameManager.Instance.GameStateMachine.SetState(GameStateMachine.GameState.PlayerMove);
        }
        else
        {
            GameManager.Instance.GameStateMachine.SetState(GameStateMachine.GameState.Wait);
        }
    }

    private void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, point, (moveSpeed / moveTime) * Time.deltaTime);
            if (Vector3.Distance(transform.position, point) <= stopDistance)
            {
                isMoving = false;

                if (isDestinationFinish)
                    GameManager.Instance.GameStateMachine.SetState(GameStateMachine.GameState.GameWin);
                else
                    GameManager.Instance.GameStateMachine.SetState(GameStateMachine.GameState.Wait);
            }
        }
    }
}
