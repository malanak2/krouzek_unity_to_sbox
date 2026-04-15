using Sandbox;
using System;
using System.Collections.Generic;

public class ObjectPool
{
	// In S&box, inspector fields must be properties with { get; set; }
	[Property] public GameObject Prefab { get; set; }
    
	private List<GameObject> active = new List<GameObject>();
	private List<GameObject> free = new List<GameObject>();

	public ObjectPool(GameObject prefab, int initSize)
	{
		Prefab = prefab;
		for (int i = 0; i < initSize; i++)
		{
			CreatePrefab();
		}
	}

	void CreatePrefab()
	{
		GameObject pref = Prefab.Clone();
		free.Add(pref);
        
		pref.Enabled = false; 
        
		Projectile proj = pref.Components.Get<Projectile>();
		if (proj != null)
		{
			proj.returnToPool = ReturnObject;
		}
	}

	public GameObject GetObject(Vector3 pos)
	{
		if (free.Count == 0)
		{
			CreatePrefab();
		}

		int i = free.Count - 1;
		GameObject pref = free[i];
        
		pref.WorldPosition = pos; 
        
		free.RemoveAt(i);
		active.Add(pref);
		pref.Enabled = true;
        
		return pref;
	}

	void ReturnObject(GameObject pref)
	{
		active.Remove(pref);
		free.Add(pref);
		pref.Enabled = false;
	}
}
