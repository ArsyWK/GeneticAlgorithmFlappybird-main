using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using GeneticSharp.Domain.Chromosomes;
using DG.Tweening;

public class BirdSpawner : MonoBehaviour
{
    public GameObject birdPrefab;
    public GameObject birdSpawn;
    public static BirdSpawner instance;
    public Transform spawnPoint;
    public List<GameObject> SpawnedBirds;
    public bool GameOverstate = false;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }
    void Update()
    {
        // SpawnedBirds.ForEach(obj =>
        // {
        //     var control = obj.GetComponent<BirdControl>();
        //     if (control.dead || control.landed)
        //     {
        //         obj.SetActive(false);

        //     }

        // });
            
        if (SpawnedBirds.All(obj => obj.GetComponent<BirdControl>().state == BirdControl.BirdState.Die) ||
        SpawnedBirds.All(obj => obj.gameObject.transform.position.y >= 5f))
        {
             GameOverstate = true;
             CallAllGameover();
  
        }
    }

        public void CallAllGameover()
    {

        if (GameOverstate == true)
        {
            LandControl.instance.GameOver();
            PipeMove.instance.GameOver();
            PipeSpawner.instance.GameOver(); 
            GameOverstate = false;
        }

    }


    public void SpawnBirds(List<IChromosome> chromosomes)
    {

        SpawnedBirds.ForEach(Destroy);
        SpawnedBirds = chromosomes.Select(ch =>
        {
            GameObject bird = Instantiate(birdPrefab, spawnPoint.position, Quaternion.identity);
            bird.GetComponent<BirdControl>().Initialize((BirdChromosome)ch);
            return bird;
        }).ToList();




    }
}
