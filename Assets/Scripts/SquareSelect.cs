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
        bool gameOver = board.GetComponent<GameManager>().isGameFinished;
        if (gameOver)
        {
            return;
        }
        if (isAvailableMove)
        {
            board.GetComponent<GameManager>().PlayMove(nameOfObject);
            return;
        }

        if (isSelected)
        {
            board.GetComponent<GameManager>().UndoPieceSelect();
            isSelected = false;
            return;
        }

        if (!board.GetComponent<GameManager>().moveInProgress)
        {
            blueSprite.color = Color.blue;
            isSelected = true;
            board.GetComponent<GameManager>().GetPieceToBeMoved(nameOfObject);

        }
        else
        {
            isSelected = false;
        }
    }
}
