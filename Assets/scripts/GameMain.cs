using UnityEngine;
using System.Collections;
using DG.Tweening;
using System.Linq;
using Unity.VisualScripting;

public class GameMain : MonoBehaviour {

    public GameObject bird;
    public GameObject readyPic;
    public GameObject tipPic;
    public GameObject scoreMgr;
    public GameObject pipeSpawner;

    [SerializeField]private bool gameStarted = false;


    void Update()
    {
        if (gameStarted == false && Input.GetButtonDown("Fire1"))
        {
            gameStarted = true;

            StartGame();
        }
        else if ( GeneticManager.instance.isRunning && gameStarted == true)
            {
                GeneticManager.instance.totalGATime += Time.deltaTime;
            }
        
    }
   

    private void StartGame()
    {
        
       
            BirdControl control = bird.GetComponent<BirdControl>();
            control.state = BirdControl.BirdState.Playing;
            control.inGame = true;
            control.JumpUp();
        for (int i = 0; i < BirdSpawner.instance.SpawnedBirds.Count; i++)
        {
            var bird = BirdSpawner.instance.SpawnedBirds[i].GetComponent<BirdControl>();
            bird.state = BirdControl.BirdState.Playing;
            bird.inGame = true;

            
            }
     
        

        readyPic.GetComponent<SpriteRenderer>().material.DOFade(0f, 0.2f);
        tipPic.GetComponent<SpriteRenderer>().material.DOFade(0f, 0.2f);

        scoreMgr.GetComponent<ScoreMgr>().SetScore(0);
        pipeSpawner.GetComponent<PipeSpawner>().StartSpawning();
    }
}
