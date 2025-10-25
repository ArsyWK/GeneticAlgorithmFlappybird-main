using UnityEngine;
using System.Collections;
using DG.Tweening;
using System.Linq;
using System.Collections.Generic;

public class BirdStateManager : MonoBehaviour
{
    public static BirdStateManager instance;
    public GameState gameState;
    void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        gameState = GameState.None;

    }
}