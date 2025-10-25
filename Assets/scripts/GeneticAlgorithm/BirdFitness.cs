using GeneticSharp.Domain.Fitnesses;
using GeneticSharp.Domain.Chromosomes;
using System.Linq;
using UnityEngine;

public class BirdFitness : IFitness
{
     public static BirdFitness Instance = new BirdFitness();
    public double Evaluate(IChromosome chromosome)
    {
        Debug.Log("Fitness function called");
        if (BirdSpawner.instance == null || BirdSpawner.instance.SpawnedBirds == null)
        {
            Debug.LogWarning("BirdSpawner or SpawnedBirds not initialized.");
            return 0;
        }
        foreach (var bird in BirdSpawner.instance.SpawnedBirds)
        {
            var birdCtrl = bird.GetComponent<BirdControl>();
            if (birdCtrl != null )
            {
                 Debug.LogWarning("FitnessReturned");
                return birdCtrl.FitnessScore;
            }
        }

        Debug.LogWarning("Chromosome not found in spawned birds.");
        return 0;
    }
}

