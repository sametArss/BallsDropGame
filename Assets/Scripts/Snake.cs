using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Snake : MonoBehaviour
{
   
    private Vector2 _direction;

    void Start()
    {
        Reset();
    }

    
    void Update()
    {
        GetUserInput();   // tuþ kontrolü
    }

    private void FixedUpdate()  
    {
        SnakeMove();
    }

    private void Reset()
    {
        _direction = Vector2.right;
        Time.timeScale = 0.1f;
    }

    private void GetUserInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            _direction = Vector2.up;
        }

        else if (Input.GetKeyDown(KeyCode.S))
        {
            _direction = Vector2.down;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            _direction = Vector2.left;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            _direction = Vector2.right;
        }
    }


    private void SnakeMove()
    {
        float x, y;
        x=transform.position.x + _direction.x;
        y = transform.position.y + _direction.y;

        transform.position = new Vector2(x, y);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Wall"))
        {
            RestartGame();
        }
    }
}
