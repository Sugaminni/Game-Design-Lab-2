using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float movex, movey;
    public float speed = 0;

    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    private int count;

    public TextMeshProUGUI moveCount;
    private int moveCounter;

    private AudioSource audioSource;
    public AudioClip clip;

    bool isGameOver;
    public GameObject gameOverTextObject;

    Vector3 startPoint;

    public float timeDelay = 1; // to slow down the increase speed of move count to 1 unit per second, by default move count increases 1 unity per frame, which is very fast.
    float timer;

    void Start()
    {
        rb= GetComponent<Rigidbody>();
        count = 0;
        moveCounter = 0;
        
        SetCountText();
        SetMoveCountText();
        winTextObject.SetActive(false);

        audioSource = GetComponent<AudioSource>();

        isGameOver = false;
        gameOverTextObject.SetActive(false);

        startPoint = transform.position;
    }

    private void SetMoveCountText()
    {
        moveCount.text = "Moves: " + moveCounter.ToString();
    }

    private void Update()
    {
        
    }


    void FixedUpdate()
    {
        Vector3 move = new Vector3(movex, 0, movey);
        rb.AddForce(move*speed);
        //trial 2 this counts frames when a key is down, whether move or not
        //if (move.magnitude > 0.05f)
        //    moveCounter++;

        if (rb.velocity.magnitude>.05f)   //counts the frames when the ball moves
            if (timer < timeDelay)
            {
                timer += Time.deltaTime;
            }
            else
            {
                moveCounter++;
                timer = 0;
            }
    

        SetMoveCountText();
    }

    private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();

        movex = movementVector.x;
        movey = movementVector.y;
      // trial 1   this counts the key presses not movements
        //if (movex != 0 || movey != 0)
        //    moveCounter++;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "cube")
        {

            audioSource.PlayOneShot(clip);

            other.gameObject.SetActive(false);
            count = count + 1;


            SetCountText();
        }

        if (other.gameObject.tag == "enemy") 
        {

            isGameOver = true;

            SetCountText();
        }

        if (other.gameObject.tag == "back to start")
        {
            transform.position = startPoint;
        }

    }
        void SetCountText()
        {
            countText.text = "Count: " + count.ToString();

            if (count >= 12)
            {
               
                winTextObject.SetActive(true);
            }

            if (isGameOver)
            {

                gameOverTextObject.SetActive(true);
                GetComponent<PlayerController>().enabled = false;

            }

        }
    
}
