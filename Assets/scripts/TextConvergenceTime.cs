using UnityEngine;
using UniRx;
using UnityEngine.UI;

public class TextConvergenceTime : MonoBehaviour
{
    private Text textMesh; 
    void Start()
    {
        textMesh = GetComponent<Text>();
        GeneticManager.instance.Convergence
            .Subscribe(gen => textMesh.text = $"{gen}")
            .AddTo(this);

    }
}
