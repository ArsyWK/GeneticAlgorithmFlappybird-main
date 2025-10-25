using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GeneticSharp.Domain.Selections;
using GeneticSharp.Domain.Crossovers;
using GeneticSharp.Domain.Mutations;

public class DataHolder : MonoBehaviour
{
    public static DataHolder instance;
    public enum SelectionType { Tournament, Elite, Roulette }
    public enum CrossoverType { Uniform, OnePoint, TwoPoint }
    public enum MutationType { FlipBit, Twors, Uniform }
    public SelectionType selectionType;
    public CrossoverType crossoverType;
    public MutationType mutationType;
        private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(instance);

    }
    
}
