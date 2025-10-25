using UnityEngine;
using UniRx;
using UnityEngine.UI;

public class TextBestFitness : MonoBehaviour
{
    private Text textMesh; 
    void Start()
    {
        textMesh = GetComponent<Text>();
        GeneticManager.instance.BestFitness
            .Subscribe(gen => textMesh.text = $"{gen}")
            .AddTo(this);

    }
}
