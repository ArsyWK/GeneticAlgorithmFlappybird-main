using UnityEngine;
using GeneticSharp.Domain;
using GeneticSharp.Domain.Populations;
using GeneticSharp.Domain.Selections;
using GeneticSharp.Domain.Crossovers;
using GeneticSharp.Domain.Mutations;
using GeneticSharp.Domain.Terminations;
using DG.Tweening;
using System.Linq;
using System.Collections.Generic;
using GeneticSharp.Domain.Chromosomes;
using UniRx;
using JetBrains.Annotations;

public class GeneticManager : MonoBehaviour
{
 
    public float totalGATime = 0f;
    public GeneticStat Gastat;
    public bool isRunning = false;
    public float maxFitness = float.MinValue;
 
    private ISelection selection;
    private ICrossover crossover;
    private IMutation mutation;
    private GeneticAlgorithm ga;
    public float MutationRate = 0.5f;

    public static GeneticManager instance;

    private bool isWaitingForNextGen = false;
    public ReactiveProperty<int> generation = new ReactiveProperty<int>(0);
    public ReactiveProperty<float> BestFitness = new ReactiveProperty<float>(0);
    public ReactiveProperty<float> Convergence = new ReactiveProperty<float>(0);



    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

        }
        else Destroy(instance);

    }

    void Start()
    {   
        Debug.Log("Scene B Start(), DataHolder.instance = " + DataHolder.instance);

    if (DataHolder.instance != null)
    {
        Debug.Log("selectionType: " + DataHolder.instance.selectionType);
        Debug.Log("CrossoverType: " + DataHolder.instance.crossoverType);
        Debug.Log("MutationType: " + DataHolder.instance.mutationType);
        
        
    }
        
        selection = GetSelection(DataHolder.instance.selectionType);
        crossover = GetCrossover( DataHolder.instance.crossoverType);
        mutation = GetMutation(DataHolder.instance.mutationType);

        var fitness = BirdFitness.Instance;
        var chromosome = new BirdChromosome();
        var population = new Population(90, 90, chromosome);

        ga = new GeneticAlgorithm(population, fitness, selection, crossover, mutation);
        ga.Termination = new GenerationNumberTermination(50);
        ga.Start();
        isRunning = true;
        totalGATime = 0f;


        var chromosomes = ga.Population.CurrentGeneration.Chromosomes.ToList();
        BirdSpawner.instance.SpawnBirds(chromosomes);
    }

    void Update()
    {
        if ((int)PipeSpawner.instance.currentlevel >= System.Enum.GetValues(typeof(PipeSpawner.level)).Length - 1)
        {
            PipeSpawner.instance.LevelUpdater.Value = "all Level Complete";
            PipeSpawner.instance.levelIscleared = true;
            isRunning = false;
        }
        generation.Value = ga.GenerationsNumber -50;
        BestFitness.Value = maxFitness;
        

        if (IsLevelCleared())
        {
            isRunning = false; 
            Convergence.Value = totalGATime;
            PipeSpawner.instance.levelIscleared = true; // Mark the level as completed

            // Move to the next level if there's another level left
            if ((int)PipeSpawner.instance.currentlevel < System.Enum.GetValues(typeof(PipeSpawner.level)).Length - 1)
            {
                PipeSpawner.instance.currentlevel = (PipeSpawner.level)((int)PipeSpawner.instance.currentlevel + 1);
            }

            PipeSpawner.instance.index = 0; 
            return; 
        }


        

        if (!isWaitingForNextGen &&
            BirdSpawner.instance.SpawnedBirds != null &&
            BirdSpawner.instance.SpawnedBirds.All(obj => !obj.activeSelf))
        {
            isWaitingForNextGen = true;

            DOVirtual.DelayedCall(2f, () =>
            {
                OnAllBirdsDied();
                isWaitingForNextGen = false;
            });
        }
    }
        private bool IsLevelCleared()
        {
            float threshold = PipeSpawner.instance.currentlevel switch
            {
                PipeSpawner.level.level1 => 15,
                PipeSpawner.level.level2 => 30,
                PipeSpawner.level.level3 => 45,
                _ => float.MaxValue
            };
            
            return BirdSpawner.instance.SpawnedBirds
                .Any(obj => obj.GetComponent<BirdControl>().FitnessScore >= threshold);
        }


    public void OnAllBirdsDied()
    {
        var spawnedBirds = BirdSpawner.instance.SpawnedBirds;
        int generation = ga.GenerationsNumber;


        for (int i = 0; i < spawnedBirds.Count; i++)
        {
            var bird = spawnedBirds[i];

            var birdCtrl = bird.GetComponent<BirdControl>();
            float fitness = (float)birdCtrl.FitnessScore;
            birdCtrl.Chromosome.Fitness = fitness;
            if (fitness > maxFitness)
                maxFitness = fitness;
            Gastat.BestFitness.Value = (float)maxFitness;



        }
        Debug.LogError($"Max Fitness: {maxFitness:F2}");



        EvolveOneGeneration();

        var nextGen = ga.Population.CurrentGeneration.Chromosomes.ToList();
        BirdSpawner.instance.SpawnBirds(nextGen);
        LandControl.instance.StartLandSequence();
        PipeSpawner.instance.StartSpawning();
        
    }

    public void EvolveOneGeneration()
    {
        var parents = selection.SelectChromosomes(ga.Population.MinSize, ga.Population.CurrentGeneration);
        var offspring = new List<IChromosome>();

        for (int i = 0; i < parents.Count; i += 2)
        {
            var p1 = parents[i];
            var p2 = parents[(i + 1) % parents.Count];

            var children = crossover.Cross(new List<IChromosome> { p1, p2 });

            foreach (var child in children)
            {
                mutation.Mutate(child, MutationRate);
                offspring.Add(child);
                if (offspring.Count >= ga.Population.MinSize)
                    break;
            }
        }
        
        // if (fitnessGraph != null)
        // {
        //     fitnessGraph.AddFitness(maxFitness);
        // }
        ga.Population.CreateNewGeneration(offspring);
        
    }


    public ISelection GetSelection(DataHolder.SelectionType type)
    {
        return type switch
        {
            DataHolder.SelectionType.Tournament => new TournamentSelection(),
             DataHolder.SelectionType.Elite => new EliteSelection(),
             DataHolder.SelectionType.Roulette => new RouletteWheelSelection(),
            _ => new TournamentSelection()
        };
    }

    public ICrossover GetCrossover( DataHolder.CrossoverType type)
    {
        return type switch
        {
             DataHolder.CrossoverType.Uniform => new UniformCrossover(),
             DataHolder.CrossoverType.OnePoint => new OnePointCrossover(),
             DataHolder.CrossoverType.TwoPoint => new TwoPointCrossover(),
            _ => new UniformCrossover()
        };
    }

    public IMutation GetMutation( DataHolder.MutationType type)
    {
        return type switch
        {
             DataHolder.MutationType.FlipBit => new FlipBitMutation(),
             DataHolder.MutationType.Twors => new TworsMutation(),
             DataHolder.MutationType.Uniform => new UniformMutation(),
            _ => new FlipBitMutation()
        };
    }
}
