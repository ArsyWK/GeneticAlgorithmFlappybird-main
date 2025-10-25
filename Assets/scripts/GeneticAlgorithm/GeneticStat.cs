using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UniRx
{
    public class GeneticStat : MonoBehaviour
    {
        public ReactiveProperty<float> BestFitness = new ReactiveProperty<float>(0f);

    }
}


