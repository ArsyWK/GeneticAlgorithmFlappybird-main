using UnityEngine;
using System.Collections;
using DG.Tweening;
using System.Linq;
using System.Collections.Generic;
using GeneticSharp.Domain.Chromosomes;
using UniRx;

public class BirdControl : MonoBehaviour
{
    #region statemachine
    public enum BirdState
    { jump, None, Die, Playing, Menu,landed }
    [SerializeField] public BirdState state;
    [SerializeField]public bool inGame = false;
    public bool dead = false;
    public bool landed = false;
    public int rotateRate = 10;
    public float upSpeed = 10;
    #endregion

    #region Ui&Sound
    [Header("Ui&Sound")]
    public GameObject scoreMgr;
    public AudioClip jumpUp;
    public AudioClip hit;
    public AudioClip score;
    private Sequence birdSequence;
    #endregion
    public IChromosome Chromosome { get; set; }
    
    #region GA
    [Header("Genetic Algorithm")]
    public float geneInterval = 0.5f; 
    [SerializeField]private List<bool> decisions;
    private int currentGeneIndex = 0;
    [SerializeField]private float geneTimer = 0f;
    [SerializeField] private int pipesPassed = 0;
    [SerializeField] public float FitnessScore { get; private set; }
    public float Fitness => FitnessScore;
    private bool hasStartedPlayingChromosome = false;
    [SerializeField]private float elapsedTime = 0f;
    #endregion
   
    void Start()
    {
        initializeBird();  
        StartCoroutine(PlayChromosome(decisions)); 
    }
    private void Awake()
    {
        dead = false; landed = false;
    

    }

    void Update()
    {
        
        // LoadChromosomeData(decisions); 
        if (dead == true || landed == true)
        {
            state = BirdState.Die;
            gameObject.SetActive(false);
        }
        if (!inGame)
        {
            return;
        }
        birdSequence.Kill();

		if (!landed) 
		{
			float v = transform.GetComponent<Rigidbody2D>().linearVelocity.y; 
			
			float rotate = Mathf.Min(Mathf.Max(-90, v * rotateRate + 60), 30); 
			
			transform.rotation = Quaternion.Euler(0f, 0f, rotate);
		}
		else
		{
			transform.GetComponent<Rigidbody2D>().rotation = -90;
		}
            
        



       
        

    }

    public List<bool> ChromosomeToBoolList(IChromosome chromosome)
    {
        return chromosome.GetGenes()
                        .Select(gene => (bool)gene.Value)
                        .ToList();
    }
    public void Initialize(BirdChromosome chromosome)
    {
        if (chromosome == null)
            Debug.LogError("Incoming chromosome is NULL");

        this.Chromosome = chromosome;

        if (this.Chromosome == null)
            Debug.LogError("Assignment FAILED: this.Chromosome is NULL");

        decisions = chromosome.GetDecisions();
    }


    void initializeBird()
    {
        float birdOffset = 0.05f;
        float birdTime = 0.3f;
        float birdStartY = transform.position.y;

        birdSequence = DOTween.Sequence();

        birdSequence.Append(transform.DOMoveY(birdStartY + birdOffset, birdTime).SetEase(Ease.Linear))  
            .Append(transform.DOMoveY(birdStartY - 2 * birdOffset, 2 * birdTime).SetEase(Ease.Linear))
            .Append(transform.DOMoveY(birdStartY, birdTime).SetEase(Ease.Linear))
            .SetLoops(-1);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name == "land" || other.name == "pipe_up" || other.name == "pipe_down")
        {
            CalculateFitness();
            if (!dead)
            {
                this.BroadcastMessage("GameOver");
                state = BirdState.Die;
                GetComponent<Animator>().SetTrigger("die");

                //AudioSource.PlayClipAtPoint(hit, Vector3.zero);

            }

            if (other.name == "land")
            {
                GetComponent<Rigidbody2D>().gravityScale = 0;
                GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                landed = true;
                state = BirdState.Die;
                
                
            }
        }

        if (other.name == "pass_trigger")
        {
            scoreMgr.GetComponent<ScoreMgr>().AddScore();
            //AudioSource.PlayClipAtPoint(score, Vector3.zero);
            pipesPassed++;
            CalculateFitness();

        }
    }

    public void JumpUp()
    {
        if (state == BirdState.Playing)
        {
            this.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, upSpeed);
            //AudioSource.PlayClipAtPoint(jumpUp, Vector3.zero);
            state = BirdState.jump;      
        }

        
        
    }

    public void GameOver()
    {
        dead = true;
        landed =true;
    }

    public void LoadChromosomeData(List<bool> decisions)
    {
        

        string debugOutput = "[";
        for (int i = 0; i < decisions.Count; i++)
        {
            debugOutput += decisions[i] ? "jump" : "wait";
            if (i < decisions.Count - 1) debugOutput += ", ";
        }
        debugOutput += "]";

        Debug.Log("Chromosome Decision Pattern: " + debugOutput);
    }

    private IEnumerator PlayChromosome(List<bool> decisions)
    {
        for (int i = 0; i < decisions.Count; i++)
        {
            if (decisions[i])
            {
                JumpUp();
                yield return new WaitForSeconds(0.1f);
            }
            else
            { 
                state = BirdState.Playing;
                yield return new WaitForSeconds(0.2f);
            }
        }
    }
     private void CalculateFitness()
    {
        if (state == BirdState.Die && pipesPassed ==0)
        {
            FitnessScore = pipesPassed * 10; 
        }
        else if (pipesPassed >= 10)
        {
            FitnessScore = 1000 + pipesPassed * 20; 
        }
        else if(pipesPassed>=1)
        {
            FitnessScore = pipesPassed * 15; 
        }
    }

}
