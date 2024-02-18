using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquareSelect : MonoBehaviour
{
    private string nameOfObject;

    private SpriteRenderer blueSprite;
    private SpriteRenderer original;

    public bool isSelected;
    public bool isAvailableMove;

    void Start()
    {
        blueSprite = GetComponent<SpriteRenderer>();
        original = GetComponent<SpriteRenderer>();
        nameOfObject = transform.name;
        isSelected = false;
    }

    private void OnMouseDown()
    {

        GameObject board = GameObject.Find("Board");
        bool gameOver = board.GetComponent<AIGameManager>().isGameFinished;
        if (gameOver)
        {
            return;
        }
        if (isAvailableMove)
        {
            board.GetComponent<AIGameManager>().PlayMove(nameOfObject);
            return;
        }

        if (isSelected)
        {
            board.GetComponent<AIGameManager>().UndoPieceSelect();
            isSelected = false;
            return;
        }

        if (!board.GetComponent<AIGameManager>().moveInProgress)
        {
            blueSprite.color = Color.blue;
            isSelected = true;
            board.GetComponent<AIGameManager>().GetPieceToBeMoved(nameOfObject);

        }
        else
        {
            isSelected = false;
        }
    }
}
