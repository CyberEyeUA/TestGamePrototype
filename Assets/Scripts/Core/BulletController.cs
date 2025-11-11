using UnityEngine;
using System;

public class BulletController : MonoBehaviour
{
    public event Action OnBulletHit;

    private PoolManager poolManager;
    private ScaleController scaleContoller;

    private Transform spawnPos;
    private Transform destinationPos;

    private Bullet bullet;
    private float startBulletSize;
    private float maxBulletSize;

    public void Init(PoolManager poolManager, ScaleController scaleContoller, Transform spawnPos, Transform destinationPos, float startBulletSize, float maxBulletSize)
    {
        this.poolManager = poolManager;
        this.scaleContoller = scaleContoller;

        this.spawnPos = spawnPos;
        this.destinationPos = destinationPos;

        this.startBulletSize = startBulletSize;
        this.maxBulletSize = maxBulletSize;

        poolManager.CreateBulletPool(5);
    }

    public bool HasBullet() => bullet != null;

    public void CreateBullet()
    {
        if (GameManager.Instance.GameStateMachine.CurrentState != GameStateMachine.GameState.Wait) return;
        if (bullet != null) DestroyBullet(bullet);
        bullet = poolManager.GetObject<Bullet>();

        bullet.Init(startBulletSize, startBulletSize, maxBulletSize);
        bullet.transform.position = spawnPos.position;
        bullet.ResetScale();
    }

    public void GrowBullet()
    {
        if (bullet == null) return;
        scaleContoller.IncreaseEntityScale(bullet);
    }

    public void LaunchBullet()
    {
        if (bullet == null) return;
        bullet.Launch(destinationPos, BulletLifeTimeEnd);
        bullet = null;
        GameManager.Instance.GameStateMachine.SetState(GameStateMachine.GameState.Shoot);
    }

    public void BulletLifeTimeEnd(Bullet bullet)
    {
        OnBulletHit?.Invoke();
        DestroyBullet(bullet);
    }

    private void DestroyBullet(Bullet bullet)
    {
        poolManager.ReturnToPool(bullet);
    }
}
