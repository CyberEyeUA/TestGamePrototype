using UnityEngine;
using System;

public class Bullet : Entity
{
    private const string OBSTACLES_TAG = "Obstacle";

    [SerializeField] private Rigidbody rBody;
    [SerializeField] private float bulletLifeTime;
    [SerializeField] private float speed;

    private bool isLaunched;
    private Transform destination;
    private Action<Bullet> lifeTimeEndCallback;


    public void Launch(Transform destination, Action<Bullet> lifeTimeEndCallback)
    {
        this.destination = destination;
        this.lifeTimeEndCallback = lifeTimeEndCallback;
        isLaunched = true;

        if (rBody == null) rBody = GetComponent<Rigidbody>();
        rBody.isKinematic = false;
    }


    private void Update()
    {
        if (isLaunched)
        {
            transform.position = Vector3.MoveTowards(transform.position, destination.position, speed * Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(OBSTACLES_TAG))
        {
            isLaunched = false;
            Blow(collision.contacts[0].point);
            return;
        }

        Debug.Log("Other collision" + collision.gameObject.name);
        BulletLifeTimeEnd();
    }

    private void Blow(Vector3 blowCenterPosition)
    {
        float blowRadius = transform.lossyScale.x * 0.5f;
        Collider[] obstaclesAround = Physics.OverlapSphere(blowCenterPosition, blowRadius);

        for (int i = 0; i < obstaclesAround.Length; i++)
        {
            if (obstaclesAround[i].CompareTag(OBSTACLES_TAG))
            {
                obstaclesAround[i].GetComponent<Obstacle>()?.Infect();
            }
        }

        BulletLifeTimeEnd();
    }

    private void BulletLifeTimeEnd()
    {
        isLaunched = false;
        lifeTimeEndCallback?.Invoke(this);
        lifeTimeEndCallback = null;
        if (rBody == null) rBody = GetComponent<Rigidbody>();
        rBody.isKinematic = true;
    }
}
