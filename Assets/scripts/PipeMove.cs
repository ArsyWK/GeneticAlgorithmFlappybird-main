using UnityEngine;
using System.Collections;

public class PipeMove : MonoBehaviour {

	public float moveSpeed;
	public static PipeMove instance;
	
	void Start ()
	{
		Rigidbody2D body = transform.GetComponent<Rigidbody2D>();
		body.linearVelocity = new Vector2(moveSpeed, 0);
	}
    void Awake()
    {
          if (instance == null) instance = this; else Destroy(instance);
    }

    void Update () {
		if (transform.position.x <= -0.4) 
		{
			Destroy(gameObject);
		}
	}

	public void GameOver()
	{
		Rigidbody2D body = transform.GetComponent<Rigidbody2D>();
		body.linearVelocity = new Vector2(0, 0);
		
	}
}
