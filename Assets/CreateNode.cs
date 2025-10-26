using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateNode: MonoBehaviour
{
    private Vector2 mousePos;
    public GameObject nodePrefab;
    public GameObject board;

    public GameObject nodeParent;
    

    float doubleClickTime = .2f, lastClickTime;

    private void Start()
    {
        board = GameObject.FindGameObjectWithTag("HoveredNodeHelper");
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            

            float timeSinceLastClick = Time.time - lastClickTime;

            if (timeSinceLastClick <= doubleClickTime) {
                if (board.GetComponent<BoardState>().hoveredNode)
                    return;
                if (board.GetComponent<BoardState>().currentNodeCount == 15)
                    return;
                if (!(mousePos.x > -7.5f && mousePos.x < 4.3f))
                    return;
                GameObject new_node = Instantiate(nodePrefab, mousePos, Quaternion.identity);
                new_node.transform.SetParent(transform);
            }

            lastClickTime = Time.time;  
        }
    }
}
