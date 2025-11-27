using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = System.Random;

public class Chicken : MonoBehaviour
{
    [SerializeField]
    private int
        minx, miny, maxy, maxx;


    
    void Start()
    {
        RamdomChickenPosition();
    }

    private void RamdomChickenPosition()
    {
        Vector2 newPos;

        do
        {
            newPos = new Vector2(
                MathF.Round(UnityEngine.Random.Range(minx, maxx)) + 0.5f,
                MathF.Round(UnityEngine.Random.Range(miny, maxy)) + 0.5f
            );
        }
        while (newPos == (Vector2)GameObject.FindWithTag("Snake").transform.position);

        transform.position = newPos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Snake"))
        {
            RamdomChickenPosition();
        }
    }



}
