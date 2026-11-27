using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class GenericPool<T> where T : Component
{
    private ObjectPool<T> _pool;
    private T _prefab;
    private List<T> _activeObject = new();

    public GenericPool(T prefab, int capacity, int maxSize)
    {
        _prefab = prefab;

        _pool = new ObjectPool<T>(
            createFunc: () => Object.Instantiate(_prefab),
            actionOnGet: (obj) => ActionOnGet(obj),
            actionOnRelease: (obj) => ActionOnRelase(obj),
            actionOnDestroy: (obj) => Object.Destroy(obj.gameObject),
            collectionCheck: true,
            defaultCapacity: capacity,
            maxSize: maxSize);
    }

    public T Get()
    {
        return _pool.Get();
    }

    public void Release(T obj)
    {
        _pool.Release(obj);
    }

    public List<T> GetActiveObjectsCopy()
    {
        List<T> tempObjects = new List<T>();

        foreach (T obj in _activeObject)
            tempObjects.Add(obj);

        return tempObjects;
    }

    private void ActionOnGet(T obj)
    {
        obj.gameObject.SetActive(true);
        
        _activeObject.Add(obj);
    }

    private void ActionOnRelase(T obj)
    {
        obj.gameObject.SetActive(false);
        
        _activeObject.Remove(obj);
    }
}