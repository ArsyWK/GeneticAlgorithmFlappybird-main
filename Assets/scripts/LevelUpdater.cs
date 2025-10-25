using UnityEngine;
using UniRx;
using UnityEngine.UI;

public class LevelUpdater : MonoBehaviour
{
    private Text textMesh; 
    
    void Start()
    {
        textMesh = GetComponent<Text>();
        PipeSpawner.instance.LevelUpdater
            .Subscribe(gen => textMesh.text = $"Level:{gen}")
            .AddTo(this);

    }
}
