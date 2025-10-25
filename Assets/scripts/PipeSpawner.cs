using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using System;

public class PipeSpawner : MonoBehaviour {

	public enum level{level1,level2,level3}
	public level currentlevel;
	public ReactiveProperty<String> LevelUpdater = new ReactiveProperty<String>();
	public float spawnTime = 5f;		
	public float spawnDelay = 3f;		
	public GameObject pipe;
	public bool levelIscleared;
	public int index;
	private float[] level1Heights = new float[] { 2f };
	private float[] level2Heights = new float[] { 2f, 2.5f, 3f };
	private float[] level3Heights = new float[] { 1.8f,2.4f, 3.4f,3f,2f,1.5f};

	


	public float[] height2;
	

	[SerializeField]private List<GameObject> pipes = new List<GameObject>();
	public static PipeSpawner instance;

	void Start()
	{
		currentlevel = level.level1;
		index = 0;
	}
    void Awake()
    {
       if (instance == null) instance = this; else Destroy(instance); 
    }

    public void StartSpawning()
	{
		InvokeRepeating("Spawn", spawnDelay, spawnTime);
	}

	

public void Spawn()
{
    Debug.Log("level is " + currentlevel);
    
    switch (currentlevel)
    {
        case level.level1:
            height2 = level1Heights;
            SpawnPipeAtIndex(index);
            CancelInvoke("Spawn"); // Only one pipe in level 1
            break;

        case level.level2:
            height2 = level2Heights;
            SpawnPipeAtIndex(index);
            index++;
            if (index >= level2Heights.Length) index = 0;
            break;

        case level.level3:
            height2 = level3Heights;
            SpawnPipeAtIndex(index);
            index++;
            if (index >= level3Heights.Length) index = 0;
            break;
    }

    LevelUpdater.Value = currentlevel.ToString();
}

private void SpawnPipeAtIndex(int i)
{
    Vector2 pos = new Vector2(transform.position.x, height2[i]);
    GameObject newPipe = Instantiate(pipe, pos, transform.rotation);
    pipes.Add(newPipe);
}


	public void GameOver()
	{
		CancelInvoke("Spawn");
		foreach (var p in pipes)
		{
			Destroy(p);
		}
		pipes.Clear();
		
		 
	}
}
