using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AIGameManager : MonoBehaviour
{
    GameObject playAgainButton;
    GameObject drawButton;
    GameObject AIFirstButton;
    GameObject currentActivePanel;
    private char[,] board;
    private bool aiMovedFirst = false;
    public string pieceSelected;
    public bool moveInProgress;
    public bool isGameFinished;

    public Sprite nullSprite;
    public Sprite OSprite;
    public Sprite XSprite;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject drawPanel;
    public GameObject seeBoardButton;
    public TMP_Text seeBoardButtonText;

    int moveCounter;

    // PlayerTurn contains whos move X-Player = 'X' and O-Player = 'O'
    public char playerTurn;

    public void OnClick()
    {
        if (currentActivePanel == winPanel)
        {
            if (winPanel.activeInHierarchy)
            {
                winPanel.SetActive(false);
                seeBoardButton.SetActive(true);
                seeBoardButtonText.text = "Back";
            }
            else
            {
                winPanel.SetActive(true);
                seeBoardButtonText.text = "View Board";
            }
        }
        else if (currentActivePanel == losePanel)
        {
            if (losePanel.activeInHierarchy)
            {
                losePanel.SetActive(false);
                seeBoardButton.SetActive(true);
                seeBoardButtonText.text = "Back";
            }
            else
            {
                losePanel.SetActive(true);
                seeBoardButtonText.text = "View Board";
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        board = new char[,]
        {
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' }
        };
        playerTurn = 'X';
        isGameFinished = false;
        moveInProgress = false;
        aiMovedFirst = false;
        playAgainButton.gameObject.SetActive(false);
        drawButton.gameObject.SetActive(false);
        moveCounter = 0;
        PrintBoardNoDelay();
    }

    private void Awake()
    {
        playAgainButton = GameObject.Find("PlayAgainBtn");
        drawButton = GameObject.Find("DrawBtn");
        AIFirstButton = GameObject.Find("AIMoveFirst");
    }

    public void AIMoveFirst()
    {
        if (AIFirstButton != null)
        {
            AIFirstButton.SetActive(false);
        }
        aiMovedFirst = true;
        gameObject.GetComponent<AIValueIteration>().StartAIMove(board);
    }

    public bool PlayAIMove(string firstSelectedPiece, string secondSelectedPiece)
    {
        if (AIFirstButton != null)
        {
            AIFirstButton.SetActive(false);
        }
        GameObject piece = GameObject.Find(firstSelectedPiece);
        char pieceState = board[firstSelectedPiece[1] - '1', firstSelectedPiece[0] - 'A'];
        
        char lettercolumn = firstSelectedPiece[0];
        char letterrow = firstSelectedPiece[1];

        int column = firstSelectedPiece[0] - 'A';
        int row = firstSelectedPiece[1] - '1';
        // Move Validation
        if (!CheckPieceOnEdge(letterrow, lettercolumn, piece)) return false;
        if (!CheckPieceBlankorYours(pieceState, playerTurn, piece)) return false;


        if (playerTurn == 'O')
        {
            board[row, column] = 'O';
            playerTurn = 'X';
        }
        else
        {
            board[row, column] = 'X';
            playerTurn = 'O';
        }


        char temp = board[row, column];

        //Top Left
        if (firstSelectedPiece == "A1")
        {
            if (secondSelectedPiece != "A5" && secondSelectedPiece != "E1") return false;
            if (secondSelectedPiece == "A5") DownMove(row, column);
            if (secondSelectedPiece == "E1") RightMove(row, column);
        }
        // Bottom Left
        else if (firstSelectedPiece == "A5")
        {
            if (secondSelectedPiece != "A1" && secondSelectedPiece != "E5") return false;
            if (secondSelectedPiece == "A1") UpMove(row, column);
            if (secondSelectedPiece == "E5") RightMove(row, column);
        }
        // Top Right
        else if (firstSelectedPiece == "E1")
        {
            if (secondSelectedPiece != "A1" && secondSelectedPiece != "E5") return false;
            if (secondSelectedPiece == "A1") LeftMove(row, column);
            if (secondSelectedPiece == "E5") DownMove(row, column);
        }
        // Bottom Right
        else if (firstSelectedPiece == "E5")
        {
            if (secondSelectedPiece != "A5" && secondSelectedPiece != "E1") return false;
            if (secondSelectedPiece == "A5") LeftMove(row, column);
            if (secondSelectedPiece == "E1") UpMove(row, column);
        }

        else
        {
            // Top Row
            if (firstSelectedPiece[1] == '1')
            {
                string potentialPosition = firstSelectedPiece[0] + "5";
                if (secondSelectedPiece != "A1" && secondSelectedPiece != "E1" && secondSelectedPiece != potentialPosition) return false;
                if (secondSelectedPiece == "A1") LeftMove(row, column);
                else if (secondSelectedPiece == "E1") RightMove(row, column);
                else DownMove(row, column);
            }
            // Bottom Row
            else if (firstSelectedPiece[1] == '5')
            {
                string potentialPosition = firstSelectedPiece[0] + "1";
                if (secondSelectedPiece != "A5" && secondSelectedPiece != "E5" && secondSelectedPiece != potentialPosition) return false;
                if (secondSelectedPiece == "A5") LeftMove(row, column);
                else if (secondSelectedPiece == "E5") RightMove(row, column);
                else UpMove(row, column);
            }

            // Left column
            else if (firstSelectedPiece[0] == 'A')
            {
                string potentialPosition = "E" + firstSelectedPiece[1];
                if (secondSelectedPiece != "A1" && secondSelectedPiece != "A5" && secondSelectedPiece != potentialPosition) return false;
                if (secondSelectedPiece == "A1") UpMove(row, column);
                else if (secondSelectedPiece == "A5") DownMove(row, column);
                else RightMove(row, column);

            }
            // Right column
            else if ((firstSelectedPiece[0] == 'E'))
            {
                string potentialPosition = "A" + firstSelectedPiece[1];
                if (secondSelectedPiece != "E1" && secondSelectedPiece != "E5" && secondSelectedPiece != potentialPosition) return false;
                if (secondSelectedPiece == "E1") UpMove(row, column);
                else if (secondSelectedPiece == "E5") DownMove(row, column);
                else LeftMove(row, column);
            }
        }

        CleanupAllSelectionAnimations();

        char x = secondSelectedPiece[0];
        char y = secondSelectedPiece[1];

        string move = x.ToString() + y.ToString();

        board[(int)move[1] - '1', (int)move[0] - 'A'] = temp;

        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "AIGameSceneNovice" || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "AIGameSceneAdvanced" || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "AIGameSceneExpert")
            Invoke("PrintBoard", 1.5f);
        else
            PrintBoard();

        pieceSelected = null;
        moveInProgress = false;

        bool isxWinner = CheckWin('X');
        bool isoWinner = CheckWin('O');

        if (playerTurn == 'X')
        {
            if (isxWinner)
            {
                Debug.Log("X Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = losePanel;
                else
                    currentActivePanel = winPanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 2.9));
            }
            else if (isoWinner)
            {
                Debug.Log("O Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = winPanel;
                else
                    currentActivePanel = losePanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 4.5));
            }
        }
        else if (playerTurn == 'O')
        {
            if (isoWinner)
            {
                Debug.Log("O Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = winPanel;
                else
                    currentActivePanel = losePanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 4.5));
                playAgainButton.gameObject.SetActive(true);
                currentActivePanel.SetActive(true);
            }
            else if (isxWinner)
            {
                Debug.Log("X Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = losePanel;
                else
                    currentActivePanel = winPanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 2.9));
            }
        }

        GameObject.Find("Board").GetComponent<TrashTalkerScript>().TurnCounter();

        return true;
    }

    // Function that takes in potential piece to be moved and returns if move is valid
    // Sets pieceSelected if move is valid
    public bool GetPieceToBeMoved(string selectedPiece)
    {
        GameObject piece = GameObject.Find(selectedPiece);
        char pieceState = board[selectedPiece[1] - '1', selectedPiece[0] - 'A'];
        char column = selectedPiece[0];
        char row = selectedPiece[1];

        // Move Validation
        if (!CheckPieceOnEdge(row, column, piece)) return false;
        if (!CheckPieceBlankorYours(pieceState, playerTurn, piece)) return false;

        moveInProgress = true;
        pieceSelected = selectedPiece;
        string[] possibleMoves = GetMoves(pieceSelected);
        ActivatePossibleMoves(possibleMoves, true);
        return true;
    }

    public bool PlayMove(string positionToMove)
    {
        GameObject piece = GameObject.Find(pieceSelected);
        int column = (int)pieceSelected[0] - 'A';
        int row = (int)pieceSelected[1] - '1';

        if (playerTurn == 'O')
        {
            board[row, column] = 'O';
            playerTurn = 'X';
        }
        else
        {
            board[row, column] = 'X';
            playerTurn = 'O';
        }

        char temp = board[row, column];

        //Top Left
        if (pieceSelected == "A1")
        {
            if (positionToMove != "A5" && positionToMove != "E1") return false;
            if (positionToMove == "A5") DownMove(row, column);
            if (positionToMove == "E1") RightMove(row, column);
        }
        // Bottom Left
        else if (pieceSelected == "A5")
        {
            if (positionToMove != "A1" && positionToMove != "E5") return false;
            if (positionToMove == "A1") UpMove(row, column);
            if (positionToMove == "E5") RightMove(row, column);
        }
        // Top Right
        else if (pieceSelected == "E1")
        {
            if (positionToMove != "A1" && positionToMove != "E5") return false;
            if (positionToMove == "A1") LeftMove(row, column);
            if (positionToMove == "E5") DownMove(row, column);
        }
        // Bottom Right
        else if (pieceSelected == "E5")
        {
            if (positionToMove != "A5" && positionToMove != "E1") return false;
            if (positionToMove == "A5") LeftMove(row, column);
            if (positionToMove == "E1") UpMove(row, column);
        }

        else
        {
            // Top Row
            if (pieceSelected[1] == '1')
            {
                string potentialPosition = pieceSelected[0] + "5";
                if (positionToMove != "A1" && positionToMove != "E1" && positionToMove != potentialPosition) return false;
                if (positionToMove == "A1") LeftMove(row, column);
                else if (positionToMove == "E1") RightMove(row, column);
                else DownMove(row, column);
            }
            // Bottom Row
            else if (pieceSelected[1] == '5')
            {
                string potentialPosition = pieceSelected[0] + "1";
                if (positionToMove != "A5" && positionToMove != "E5" && positionToMove != potentialPosition) return false;
                if (positionToMove == "A5") LeftMove(row, column);
                else if (positionToMove == "E5") RightMove(row, column);
                else UpMove(row, column);
            }

            // Left column
            else if (pieceSelected[0] == 'A')
            {
                string potentialPosition = "E" + pieceSelected[1];
                if (positionToMove != "A1" && positionToMove != "A5" && positionToMove != potentialPosition) return false;
                if (positionToMove == "A1") UpMove(row, column);
                else if (positionToMove == "A5") DownMove(row, column);
                else RightMove(row, column);

            }
            // Right column
            else if ((pieceSelected[0] == 'E'))
            {
                string potentialPosition = "A" + pieceSelected[1];
                if (positionToMove != "E1" && positionToMove != "E5" && positionToMove != potentialPosition) return false;
                if (positionToMove == "E1") UpMove(row, column);
                else if (positionToMove == "E5") DownMove(row, column);
                else LeftMove(row, column);
            }
        }

        CleanupAllSelectionAnimations();

        char x = positionToMove[0];
        char y = positionToMove[1];

        string move = x.ToString() + y.ToString();

        board[(int)move[1] - '1', (int)move[0] - 'A'] = temp;
        PrintBoard();

        //Invoke("PrintBoard", 0.5f);

        ResetButtons();
        pieceSelected = null;
        moveInProgress = false;

        bool isxWinner = CheckWin('X');
        bool isoWinner = CheckWin('O');

        if (playerTurn == 'X')
        {
            if (isxWinner)
            {
                Debug.Log("X Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = losePanel;
                else
                    currentActivePanel = winPanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 2.9));
            }
            else if (isoWinner)
            {
                Debug.Log("O Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = winPanel;
                else
                    currentActivePanel = losePanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 4.5));
            }
        }
        else if (playerTurn == 'O')
        {
            if (isoWinner)
            {
                Debug.Log("O Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = winPanel;
                else
                    currentActivePanel = losePanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 4.5));
                playAgainButton.gameObject.SetActive(true);
                currentActivePanel.SetActive(true);
            }
            else if (isxWinner)
            {
                Debug.Log("X Winner");
                isGameFinished = true;
                if (aiMovedFirst)
                    currentActivePanel = losePanel;
                else
                    currentActivePanel = winPanel;
                StartCoroutine(ShowPanelDelay(currentActivePanel, playAgainButton, seeBoardButton, 2.9));
            }
        }

        moveCounter++;
        GameObject AI = GameObject.Find("Board");
        if (!isGameFinished)
        {
            AI.GetComponent<AIValueIteration>().StartAIMove(board);
            moveCounter++;
        }
        Debug.Log(moveCounter);
        if (moveCounter > 30)
        {
            drawButton.gameObject.SetActive(true);
        }
          
        return true;
    }


    // Checks to See if Piece Selected is on the Edge of the board 
    private bool CheckPieceOnEdge(char row, char column, GameObject piece)
    {
        if (column != 'A' && column != 'E' && row != '1' && row != '5')
        {
            PrintBoard();
            moveInProgress = false;
            pieceSelected = null;
            piece.GetComponent<SquareSelect>().isSelected = false;
            return false;
        }
        return true;
    }

    private bool CheckPieceBlankorYours(char pieceState, char playerTurn, GameObject piece)
    {
        if (pieceState != playerTurn && pieceState != '-')
        {
            PrintBoard();
            moveInProgress = false;
            pieceSelected = null;
            piece.GetComponent<SquareSelect>().isSelected = false;
            return false;
        }
        return true;
    }

    //Reset Buttons for Potential Moves after making move
    void ResetButtons()
    {
        GameObject piece = GameObject.Find(pieceSelected);
        string[] possibleMoves = GetMoves(pieceSelected);
        ActivatePossibleMoves(possibleMoves, false);
        piece.GetComponent<SquareSelect>().isSelected = false;
    }

    //Determines (Given letter) wheter there was a winner
    public bool CheckWin(char letter)
    {
        // Check Columns for Winner
        if (board[0, 0] == letter && board[1, 0] == letter && board[2, 0] == letter && board[3, 0] == letter && board[4, 0] == letter) return true;
        if (board[0, 1] == letter && board[1, 1] == letter && board[2, 1] == letter && board[3, 1] == letter && board[4, 1] == letter) return true;
        if (board[0, 2] == letter && board[1, 2] == letter && board[2, 2] == letter && board[3, 2] == letter && board[4, 2] == letter) return true;
        if (board[0, 3] == letter && board[1, 3] == letter && board[2, 3] == letter && board[3, 3] == letter && board[4, 3] == letter) return true;
        if (board[0, 4] == letter && board[1, 4] == letter && board[2, 4] == letter && board[3, 4] == letter && board[4, 4] == letter) return true;

        // Check Rows for Winner
        if (board[0, 0] == letter && board[0, 1] == letter && board[0, 2] == letter && board[0, 3] == letter && board[0, 4] == letter) return true;
        if (board[1, 0] == letter && board[1, 1] == letter && board[1, 2] == letter && board[1, 3] == letter && board[1, 4] == letter) return true;
        if (board[2, 0] == letter && board[2, 1] == letter && board[2, 2] == letter && board[2, 3] == letter && board[2, 4] == letter) return true;
        if (board[3, 0] == letter && board[3, 1] == letter && board[3, 2] == letter && board[3, 3] == letter && board[3, 4] == letter) return true;
        if (board[4, 0] == letter && board[4, 1] == letter && board[4, 2] == letter && board[4, 3] == letter && board[4, 4] == letter) return true;

        // Check Diagonals for Winner
        if (board[0, 0] == letter && board[1, 1] == letter && board[2, 2] == letter && board[3, 3] == letter && board[4, 4] == letter) return true;
        if (board[0, 4] == letter && board[1, 3] == letter && board[2, 2] == letter && board[3, 1] == letter && board[4, 0] == letter) return true;

        return false;
    }


    // Helper function to shift board pieces when making moves
    private void LeftMove(int row, int column)
    {
        for (int i = column; i > 0; i--)
        {
            board[row, i] = board[row, i - 1];

        }
    }
    private void DownMove(int row, int column)
    {
        for (int i = row; i < 4; i++)
        {
            board[i, column] = board[i + 1, column];
        }
    }
    private void UpMove(int row, int column)
    {
        for (int i = row; i > 0; i--)
        {
            board[i, column] = board[i - 1, column];

        }
    }
    private void RightMove(int row, int column)
    {
        for (int i = column; i < 4; i++)
        {
            board[row, i] = board[row, i + 1];
        }
    }

    //Gets all potential Moves based on piece chosen by player
    string[] GetMoves(string selectedPiece)
    {
        string[] possibleMoves = new string[3];


        if (selectedPiece == "A1")
        {
            possibleMoves[0] = "A5";
            possibleMoves[1] = "E1";
            return possibleMoves;
        }

        if (selectedPiece == "A5")
        {
            possibleMoves[0] = "A1";
            possibleMoves[1] = "E5";
            return possibleMoves;
        }

        if (selectedPiece == "E1")
        {
            possibleMoves[0] = "A1";
            possibleMoves[1] = "E5";
            return possibleMoves;
        }

        if (selectedPiece == "E5")
        {
            possibleMoves[0] = "E1";
            possibleMoves[1] = "A5";
            return possibleMoves;
        }

        if (selectedPiece[0] == 'A')
        {
            possibleMoves[0] = "A1";
            possibleMoves[1] = "A5";
            possibleMoves[2] = "E" + selectedPiece[1];
            return possibleMoves;
        }

        if (selectedPiece[0] == 'E')
        {
            possibleMoves[0] = "E1";
            possibleMoves[1] = "E5";
            possibleMoves[2] = "A" + selectedPiece[1];
            return possibleMoves;
        }

        if (selectedPiece[1] == '1')
        {
            possibleMoves[0] = "A1";
            possibleMoves[1] = "E1";
            possibleMoves[2] = selectedPiece[0] + "5";
            return possibleMoves;
        }

        if (selectedPiece[1] == '5')
        {
            possibleMoves[0] = "A5";
            possibleMoves[1] = "E5";
            possibleMoves[2] = selectedPiece[0] + "1";
            return possibleMoves;
        }
        return possibleMoves;
    }

    // Activates the Pieces for player to Make Move
    void ActivatePossibleMoves(string[] possibleMoves, bool activate)
    {
        GameObject piece;
        for (int i = 0; i < possibleMoves.Length; i++)
        {
            piece = GameObject.Find(possibleMoves[i]);
            if (piece != null)
            {
                if (activate)
                {
                    piece.GetComponent<SquareSelect>().isAvailableMove = true;
                    SpriteRenderer spriteRenderer = piece.GetComponent<SpriteRenderer>();
                    spriteRenderer.color = Color.yellow;
                }
                else
                {
                    piece.GetComponent<SquareSelect>().isAvailableMove = false;
                }
            }
        }
    }

    // Allows Player to Deselect Piece 
    public void UndoPieceSelect()
    {
        PrintBoard();
        ResetButtons();
        moveInProgress = false;
        pieceSelected = null;
        return;
    }

    void PrintBoard()
    {
        string boardPiece = new string("");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                char colChar = (char)('A' + j);
                string col = new string(colChar.ToString());
                char rowChar = (char)('1' + i);
                string row = new string(rowChar.ToString());

                boardPiece = (col + row);
                GameObject gameObject = GameObject.Find(boardPiece);
                SpriteRenderer spritePicker = gameObject.GetComponent<SpriteRenderer>();

                if (board[i, j] == 'O')
                {
                    StartCoroutine(ShowMoveDelay(spritePicker, OSprite));
                    spritePicker.color = Color.white;
                }
                else if (board[i, j] == 'X')
                {
                    StartCoroutine(ShowMoveDelay(spritePicker, XSprite));
                    spritePicker.color = Color.white;
                }
                else
                {
                    StartCoroutine(ShowMoveDelay(spritePicker, nullSprite));
                    spritePicker.color = Color.white;
                }

            }
        }
    }

    void PrintBoardNoDelay()
    {
        string boardPiece = new string("");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                char colChar = (char)('A' + j);
                string col = new string(colChar.ToString());
                char rowChar = (char)('1' + i);
                string row = new string(rowChar.ToString());

                boardPiece = (col + row);
                GameObject gameObject = GameObject.Find(boardPiece);
                SpriteRenderer spritePicker = gameObject.GetComponent<SpriteRenderer>();

                if (board[i, j] == 'O')
                {
                    spritePicker.sprite = OSprite;
                    spritePicker.color = Color.white;
                }
                else if (board[i, j] == 'X')
                {
                    spritePicker.sprite = XSprite;
                    spritePicker.color = Color.white;
                }
                else
                {
                    spritePicker.sprite = nullSprite;
                    spritePicker.color = Color.white;
                }

            }
        }
    }

    public void CleanupAllSelectionAnimations()
    {
        SquareSelect[] allTiles = FindObjectsOfType<SquareSelect>();
        foreach (SquareSelect tile in allTiles)
        {
            tile.CleanupSelectionAnimation();
        }
    }

    public char GetTileState(string tileName)
    {
        int row = tileName[1] - '1';
        int column = tileName[0] - 'A';
        return board[row, column];
    }

    private IEnumerator ShowMoveDelay(SpriteRenderer spritePicker, Sprite piece)
    {
        yield return new WaitForSeconds((float)1.1);
        spritePicker.sprite = piece;
    }

    private IEnumerator ShowPanelDelay(GameObject panel, GameObject button, GameObject button2, double delay)
    {
        yield return new WaitForSeconds((float)delay);
        panel.SetActive(true);
        button.SetActive(true);
        button2.SetActive(true);
    }
}
