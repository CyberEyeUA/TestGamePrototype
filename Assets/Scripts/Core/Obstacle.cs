using UnityEngine;
using System.Collections;
using System;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private float hideDelay;
    [Space(10)]
    [SerializeField] private Collider obstacleCollider;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material infectedMaterial;

    private Coroutine activeCoroutine;
    public Action hideCallback;

    private void OnEnable()
    {
        if (obstacleCollider == null) obstacleCollider = GetComponent<Collider>();
        if (meshRenderer == null) meshRenderer = GetComponent<MeshRenderer>();
    }

    public void Infect()
    {
        obstacleCollider.enabled = false;
        if (infectedMaterial != null) meshRenderer.material = infectedMaterial;
        if (activeCoroutine != null)
        {
            StopCoroutine(activeCoroutine);
            activeCoroutine = null;
        }
        activeCoroutine = StartCoroutine(DelayToHide());
    }

    private IEnumerator DelayToHide()
    {
        yield return new WaitForSeconds(hideDelay);
        //hideCallback?.Invoke();
        gameObject.SetActive(false);
    }

    public void ResetObstacle()
    {
        obstacleCollider.enabled = true;
        if (defaultMaterial != null) meshRenderer.material = defaultMaterial;
    }
}
