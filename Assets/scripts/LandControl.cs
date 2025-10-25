using UnityEngine;
using System.Collections;
using DG.Tweening;
using System.Linq;

public class LandControl : MonoBehaviour
{
    public GameObject Gameover;
    public static LandControl instance;

    private Sequence landSequence;

    private Vector3 originalPosition; // ✅ Remember initial position

    private void Awake()
    {
        Gameover.SetActive(false);
        if (instance == null) instance = this; else Destroy(instance);
    }

    void Start()
    {
        originalPosition = transform.position; // ✅ Capture starting position
        StartLandSequence();
    }

    void Update()
    {
        if (BirdSpawner.instance.SpawnedBirds.All(obj => !obj.activeSelf) && BirdSpawner.instance.SpawnedBirds != null)
        {
            Gameover.SetActive(true);
        }
        else Gameover.SetActive(false);
    }

    public void StartLandSequence()
    {
        // ✅ Reset position
        transform.position = originalPosition;

        // ✅ Kill previous sequence if it's running
        if (landSequence != null && landSequence.IsActive())
            landSequence.Kill();

        landSequence = DOTween.Sequence();

        landSequence.Append(transform.DOMoveX(originalPosition.x - 0.48f, 0.5f).SetEase(Ease.Linear))
                    .Append(transform.DOMoveX(originalPosition.x, 0f).SetEase(Ease.Linear))
                    .SetLoops(-1);
    }

    public void GameOver()
    {
        landSequence.Restart();
    }
}
