using GeneticSharp.Domain.Chromosomes;
using GeneticSharp.Domain.Randomizations;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class BirdChromosome : BinaryChromosomeBase
{
    public const int Genelength = 600;

    public BirdChromosome() : base(Genelength)
    {
        CreateGenesUser();
    }


    public void CreateGenesUser()
    {
        for (int i = 0; i < Genelength; i++)
        {
            ReplaceGene(i, GenerateGene(i));
        }
    }


    public override Gene GenerateGene(int geneIndex)
    {

        var value = RandomizationProvider.Current.GetInt(0, 2);
        return new Gene(value);
    }

    public override IChromosome CreateNew()
    {
        var c = new BirdChromosome();
        return c;
    }


    // public List<bool> GetDecisions()
    // {
    //     return GetGenes().Select(g => (int)g.Value == 1).ToList();
    // }

    public List<bool> GetDecisions()
    {
        // Task.Run(() =>
        // {

        // });
        Gene[] genes = GetGenes();
        return GetGenes().Select(g => (int)g.Value == 1).ToList();
    }
    
}
