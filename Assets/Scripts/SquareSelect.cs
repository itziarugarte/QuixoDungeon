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

    public GameObject animationPrefab;

    void Start()
    {
        blueSprite = GetComponent<SpriteRenderer>();
        original = GetComponent<SpriteRenderer>();
        nameOfObject = transform.name;
        isSelected = false;
    }

    void AIScript()
    {
        GameObject board = GameObject.Find("Board");
        if (board.GetComponent<AIGameManager>() == null)
        {
            Debug.Log("NON-AI");
        }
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

    void OfflineScript()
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

    private void OnMouseDown()
    {
        GameObject board = GameObject.Find("Board");

        if (board.GetComponent<AIGameManager>() != null)
        {
            // If this tile is an available move, play the animation
            if (isAvailableMove)
            {
                // Instantiate the animation at this tile's position
                if (animationPrefab != null)
                {
                    Instantiate(animationPrefab, transform.position, Quaternion.identity);
                }
            }
            AIScript();
        }
        else
        {
            // If this tile is an available move, play the animation
            if (isAvailableMove)
            {
                // Instantiate the animation at this tile's position
                if (animationPrefab != null)
                {
                    Instantiate(animationPrefab, transform.position, Quaternion.identity);
                }
            }
            OfflineScript();
            Debug.Log("NON-AI");
        }



        //GameObject board = GameObject.Find("Board");
        //if (board.GetComponent<AIGameManager>() == null )
        //{
        //    Debug.Log("NON-AI");
        //}
        //bool gameOver = board.GetComponent<AIGameManager>().isGameFinished;
        //if (gameOver)
        //{
        //    return;
        //}
        //if (isAvailableMove)
        //{
        //    board.GetComponent<AIGameManager>().PlayMove(nameOfObject);
        //    return;
        //}

        //if (isSelected)
        //{
        //    board.GetComponent<AIGameManager>().UndoPieceSelect();
        //    isSelected = false;
        //    return;
        //}

        //if (!board.GetComponent<AIGameManager>().moveInProgress)
        //{
        //    blueSprite.color = Color.blue;
        //    isSelected = true;
        //    board.GetComponent<AIGameManager>().GetPieceToBeMoved(nameOfObject);

        //}
        //else
        //{
        //    isSelected = false;
        //}
    }
}
