using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Transactions;

public class PoolManager : MonoBehaviour
{
    [Header("Prfabs Data")]
    public Dictionary<GameObject, List<GameObject>> pools = new Dictionary<GameObject, List<GameObject>>();

    [HideInInspector] public static PoolManager instance;

    public void Awake()
    {
        InitInstance();
    }


    private void InitInstance()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneUnloaded += ClearPools;
    }



    public GameObject Get(GameObject prefab)
    {
        if(!pools.TryGetValue(prefab,out List<GameObject> pool))
        {
            pool = new List<GameObject>();
            pools.Add(prefab, pool);
        }

        foreach(GameObject item in pool)
        {
            if(item!=null && item.activeSelf!=true && item.transform.parent==transform)
            {
                item.SetActive(true);
                return item;
            }
        }

        GameObject newItem=Instantiate(prefab);
        pool.Add(newItem);
        return newItem;
    }

    public void Recycle(GameObject item)
    {
        item.SetActive(false);
        item.transform.SetParent(transform);
    }

    private void ClearPools(Scene scene)
    {
        foreach (List<GameObject> pool in pools.Values)
        {
            foreach (GameObject item in pool)
            {
                if (item != null) Destroy(item);
            }
        }

        pools.Clear();
    }

    private void OnDestroy()
    {
        SceneManager.sceneUnloaded -= ClearPools;
    }

}
