using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
//using Unity.VisualScripting.Dependencies.Sqlite;

public class SquareSelect : MonoBehaviour
{
    private string nameOfObject;

    private SpriteRenderer blueSprite;
    private SpriteRenderer original;

    public bool isSelected;
    public bool isAvailableMove;

    public GameObject animationPrefab;
    public GameObject selectAnimation;
    private GameObject selectAnimationInstance;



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
        bool gameOver = true;

        if (board.GetComponent<AIGameManager>() == null && board.GetComponent<AIStoryModeGameManager>() == null)
        {
            Debug.Log("NON-AI");
        }
        else
        {
            if (board.GetComponent<AIStoryModeGameManager>() != null)
                gameOver = board.GetComponent<AIStoryModeGameManager>().isGameFinished;
            else
                gameOver = board.GetComponent<AIGameManager>().isGameFinished;
        }

        if (board.GetComponent<AIStoryModeGameManager>() != null)
        {
            if (gameOver)
            {
                return;
            }
            if (isAvailableMove)
            {
                board.GetComponent<AIStoryModeGameManager>().PlayMove(nameOfObject);
                CleanupSelectionAnimation();
                return;
            }

            if (isSelected)
            {
                board.GetComponent<AIStoryModeGameManager>().UndoPieceSelect();
                isSelected = false;

                // Destroy the selection animation when the tile is deselected
                CleanupSelectionAnimation();
                return;
            }

            if (!board.GetComponent<AIStoryModeGameManager>().moveInProgress)
            {
                char tileState = board.GetComponent<AIStoryModeGameManager>().GetTileState(nameOfObject);

                // Check if the tile is occupied by the current player or is empty
                if ((board.GetComponent<AIStoryModeGameManager>().playerTurn == 'X' && (tileState == 'X' || tileState == '-')) ||
                    (board.GetComponent<AIStoryModeGameManager>().playerTurn == 'O' && (tileState == 'O' || tileState == '-')))
                {
                    // Instantiate the selection animation here
                    if (selectAnimation != null && selectAnimationInstance == null)
                    {
                        selectAnimationInstance = Instantiate(selectAnimation, transform.position, Quaternion.identity);
                    }
                    blueSprite.color = Color.red;
                    isSelected = true;
                    board.GetComponent<AIStoryModeGameManager>().GetPieceToBeMoved(nameOfObject);
                }
                else
                {
                    isSelected = false;
                    CleanupSelectionAnimation();
                }

            }
            else
            {

                isSelected = false;
                CleanupSelectionAnimation();

            }
        }
        else
        {
            if (gameOver)
            {
                return;
            }
            if (isAvailableMove)
            {
                board.GetComponent<AIGameManager>().PlayMove(nameOfObject);
                CleanupSelectionAnimation();
                return;
            }

            if (isSelected)
            {
                board.GetComponent<AIGameManager>().UndoPieceSelect();
                isSelected = false;

                // Destroy the selection animation when the tile is deselected
                CleanupSelectionAnimation();
                return;
            }

            if (!board.GetComponent<AIGameManager>().moveInProgress)
            {
                char tileState = board.GetComponent<AIGameManager>().GetTileState(nameOfObject);

                // Check if the tile is occupied by the current player or is empty
                if ((board.GetComponent<AIGameManager>().playerTurn == 'X' && (tileState == 'X' || tileState == '-')) ||
                    (board.GetComponent<AIGameManager>().playerTurn == 'O' && (tileState == 'O' || tileState == '-')))
                {
                    // Instantiate the selection animation here
                    if (selectAnimation != null && selectAnimationInstance == null)
                    {
                        selectAnimationInstance = Instantiate(selectAnimation, transform.position, Quaternion.identity);
                    }
                    blueSprite.color = Color.red;
                    isSelected = true;
                    board.GetComponent<AIGameManager>().GetPieceToBeMoved(nameOfObject);
                }
                else
                {
                    isSelected = false;
                    CleanupSelectionAnimation();
                }

            }
            else
            {

                isSelected = false;
                CleanupSelectionAnimation();

            }
        }
    }

    void OfflineScript()
    {
        GameObject board = GameObject.Find("Board");
        if (board == null)
        {
            Debug.LogError("Board object not found in scene."); // Add this for debugging
            return;
        }
        GameManager gameManager = board.GetComponent<GameManager>();
    
        if (gameManager == null)
        {
            Debug.LogError("GameManager component not found on Board object.");
            return; // Exit if the GameManager component is not attached.
        }
        bool gameOver = board.GetComponent<GameManager>().isGameFinished;
        
        if (gameOver)
        {
            return;
        }
        if (isAvailableMove)
        {
            board.GetComponent<GameManager>().PlayMove(nameOfObject);
            CleanupSelectionAnimation();
            return;
        }

        if (isSelected)
        {
            
            board.GetComponent<GameManager>().UndoPieceSelect();
            isSelected = false;

            // Destroy the selection animation when the tile is deselected
            CleanupSelectionAnimation();
            return;
        }

        if (!board.GetComponent<GameManager>().moveInProgress)
        {
            char tileState = board.GetComponent<GameManager>().GetTileState(nameOfObject);

            // Check if the tile is occupied by the current player or is empty
            if ((board.GetComponent<GameManager>().playerTurn == 'X' && (tileState == 'X' || tileState == '-')) ||
                (board.GetComponent<GameManager>().playerTurn == 'O' && (tileState == 'O' || tileState == '-')))
            {
                // Instantiate the selection animation here
                if (selectAnimation != null && selectAnimationInstance == null)
                {
                    selectAnimationInstance = Instantiate(selectAnimation, transform.position, Quaternion.identity);
                }   
                blueSprite.color = Color.red;
                isSelected = true;
                board.GetComponent<GameManager>().GetPieceToBeMoved(nameOfObject);
            }
            else
            {
                isSelected = false;
                CleanupSelectionAnimation();
            }

        }
        else
        {
            isSelected = false;
            CleanupSelectionAnimation();
        }
    }

    void MultiplayerScript() {
        GameObject board = GameObject.Find("Board");
        if (board == null)
        {
            Debug.LogError("Board object not found in scene."); // Add this for debugging
            return;
        }
        MultiplayerGameManager multiplayerGameManager = board.GetComponent<MultiplayerGameManager>();
    
        if (multiplayerGameManager == null)
        {
            Debug.LogError("multiplayerGameManager component not found on Board object.");
            return; // Exit if the multiplayerGameManager component is not attached.
        }
        bool gameOver = board.GetComponent<MultiplayerGameManager>().isGameFinished;
        
        if (gameOver)
        {
            return;
        }
        if (isAvailableMove)
        {
            board.GetComponent<MultiplayerGameManager>().PlayMove(nameOfObject);
            CleanupSelectionAnimation();
            return;
        }

        if (isSelected)
        {
            
            board.GetComponent<MultiplayerGameManager>().UndoPieceSelect();
            isSelected = false;

            // Destroy the selection animation when the tile is deselected
            CleanupSelectionAnimation();
            return;
        }

        if (!board.GetComponent<MultiplayerGameManager>().moveInProgress)
        {
            char tileState = board.GetComponent<MultiplayerGameManager>().GetTileState(nameOfObject);

            // Check if the tile is occupied by the current player or is empty
            if ((board.GetComponent<MultiplayerGameManager>().playerTurn == 'X' && (tileState == 'X' || tileState == '-')) ||
                (board.GetComponent<MultiplayerGameManager>().playerTurn == 'O' && (tileState == 'O' || tileState == '-')))
            {
                // Instantiate the selection animation here
                if (selectAnimation != null && selectAnimationInstance == null)
                {
                    selectAnimationInstance = Instantiate(selectAnimation, transform.position, Quaternion.identity);
                }   
                blueSprite.color = Color.red;
                isSelected = true;
                board.GetComponent<MultiplayerGameManager>().GetPieceToBeMoved(nameOfObject);
            }
            else
            {
                isSelected = false;
                CleanupSelectionAnimation();
            }

        }
        else
        {
            isSelected = false;
            CleanupSelectionAnimation();
        }   
    }

    
    private void OnMouseDown()
    { 
        GameObject board = GameObject.Find("Board");
        if (board.GetComponent<AIGameManager>() != null || board.GetComponent<AIStoryModeGameManager>() != null)
        {
            // If this tile is an available move, play the animation
            if (isAvailableMove)
            {
                // Instantiate the animation at this tile's position
                if (animationPrefab != null)
                {
                    Instantiate(animationPrefab, transform.position, Quaternion.identity);
                }
                CleanupSelectionAnimation(); // Call cleanup here when moving
            }
            AIScript();
        }
        else if (board.GetComponent<MultiplayerGameManager>() != null) 
        {
            // If this tile is an available move, play the animation
            if (isAvailableMove)
            {
                // Instantiate the animation at this tile's position
                if (animationPrefab != null)
                {
                    Instantiate(animationPrefab, transform.position, Quaternion.identity);
                }
                CleanupSelectionAnimation(); // Call cleanup here when moving
            }
            MultiplayerScript();
            Debug.Log("Multiplayer");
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
                CleanupSelectionAnimation(); // Call cleanup here when moving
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

    public void CleanupSelectionAnimation()
    {
        if (selectAnimationInstance != null)
        {
            Destroy(selectAnimationInstance);
            selectAnimationInstance = null;
        }
    } 
}
