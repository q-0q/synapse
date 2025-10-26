using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PulseSignal : MonoBehaviour
{
    public Vector2 dest;
    public Vector2 start;
    public float elapsed = 0f;
    public GameObject board;

    private void Start()
    {
        board = GameObject.FindGameObjectWithTag("HoveredNodeHelper");
    }

    // Update is called once per frame
    void Update()
    {
        if (start != null && dest != null)
        {
            transform.position = Vector2.Lerp(start, dest, elapsed / board.GetComponent<BoardState>().tick);
        }
        elapsed += Time.deltaTime;
        if (elapsed >= board.GetComponent<BoardState>().tick)
        {
            Destroy(gameObject);
        }
           
    }
}
