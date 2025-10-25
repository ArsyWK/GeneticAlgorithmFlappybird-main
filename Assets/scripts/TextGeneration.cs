using UnityEngine;
using UniRx;
using UnityEngine.UI;

public class GenerationTextUpdater : MonoBehaviour
{
    private Text textMesh; 
    
    void Start()
    {
        textMesh = GetComponent<Text>();
        GeneticManager.instance.generation
            .Subscribe(gen => textMesh.text = $"{gen}")
            .AddTo(this);

    }
}
