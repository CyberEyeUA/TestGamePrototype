using UnityEngine;

public class ScaleController : MonoBehaviour
{
    [SerializeField] private Entity[] resizableObjects;
    private BulletController bulletController;
    private float changeScaleSpeed;
    public void Init(BulletController bulletController, float changeScaleSpeed, float startSize, float minSize, float maxSize)
    {
        this.bulletController = bulletController;
        this.changeScaleSpeed = changeScaleSpeed;

        for (int i = 0; i < resizableObjects.Length; i++)
        {
            resizableObjects[i].Init(startSize, minSize, maxSize);
            resizableObjects[i].ResetScale();
        }
    }

    public void DecreaseEntityScales()
    {
        if (GameManager.Instance.GameStateMachine.CurrentState != GameStateMachine.GameState.Wait) return;
        if (!bulletController.HasBullet()) return;

        for (int i = 0; i < resizableObjects.Length; i++)
            resizableObjects[i].DecreaseScale(changeScaleSpeed * Time.deltaTime);
    }

    public void IncreaseEntityScale(Entity entity)
    {
        entity.IncreaseScale(changeScaleSpeed * Time.deltaTime);
    }

    public void ResetScale()
    {
        for (int i = 0; i < resizableObjects.Length; i++) 
            resizableObjects[i].ResetScale();
    }
}
