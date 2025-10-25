using UnityEngine;
using UniRx;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class Gagraph : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public float XGraph;
    public float YGraph;

    public int maxPoints = 50;  

    private ReactiveCollection<float> fitnessValues = new ReactiveCollection<float>();

    private void Start()
    {
        
        fitnessValues.ObserveAdd().Subscribe(_ => UpdateGraph()).AddTo(this);
    }

    
    public void AddFitness(float fitness)
    {
        fitnessValues.Add(fitness);

        
        if (fitnessValues.Count > maxPoints)
            fitnessValues.RemoveAt(0);
    }

    private void UpdateGraph()
        {
            if (lineRenderer == null) return;
            int count = fitnessValues.Count;
            lineRenderer.positionCount = count;

            float graphWidth = 10f; // Width of the graph in world units
            float graphHeight = 5f; // Height of the graph in world units

            float maxFitness = Mathf.Max(fitnessValues.ToArray());

            for (int i = 0; i < count; i++)
            {
                float x = (i / (float)(maxPoints - 1)) * -2.82f;
                float y = (fitnessValues[i] / maxFitness) * 3.15f;
                lineRenderer.SetPosition(i, new Vector3(x, y, 0));
            }
        }
}
