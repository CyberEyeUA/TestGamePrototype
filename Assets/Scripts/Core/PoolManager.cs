using UnityEngine;
using System.Collections.Generic;
using System;

public class PoolManager : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Obstacle obstaclePrefab;
    [SerializeField] private Transform atPoolPosition;

    private readonly Dictionary<Type, IList<Component>> objectsPool = new();

    public void CreateBulletPool(int count) => CreateObjectPool(bulletPrefab, count); 
    public void CreateObstaclePool(int count) => CreateObjectPool(obstaclePrefab, count);

    private void CreateObjectPool<T>(T prefab, int count) where T : Component
    {
        if (prefab == null) return;

        var poolList = new List<Component>();

        for (int i = 0; i < count; i++)
        {
            T obj = Instantiate(prefab, atPoolPosition.position, Quaternion.identity, transform);
            obj.gameObject.SetActive(false);
            poolList.Add(obj);
        }

        objectsPool[typeof(T)] = poolList;
    }

    public T GetObject<T>() where T : Component
    {
        if (!objectsPool.TryGetValue(typeof(T), out var list)) return null;

        for (int i = 0; i < list.Count; i++)
        {
            if (!list[i].gameObject.activeSelf)
            {
                list[i].gameObject.SetActive(true);
                return list[i] as T;
            }
        }

        T prefab = GetPrefabForType<T>();
        T newObj = Instantiate(prefab, atPoolPosition.position, Quaternion.identity, transform);
        newObj.gameObject.SetActive(true);
        list.Add(newObj);
        return newObj;
    }

    public void ReturnToPool<T>(T obj) where T : Component
    {
        if (obj == null) return;

        obj.gameObject.SetActive(false);
        obj.transform.position = atPoolPosition.position;
    }

    private T GetPrefabForType<T>() where T : Component
    {
        if (typeof(T) == typeof(Bullet)) return bulletPrefab as T;
        if (typeof(T) == typeof(Obstacle)) return obstaclePrefab as T;

        Debug.LogError($"Unknown type {typeof(T)}!");
        return null;
    }
}
