using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Photon.Pun;
using Unity.VisualScripting;
using Photon.Realtime;
using System;

public class MultiplayerGameManager : MonoBehaviourPunCallbacks
{
    private new PhotonView photonView;
    private char[,] board;
    public string pieceSelected;
    public bool moveInProgress;
    public bool isGameFinished;

    public Sprite nullSprite;
    public Sprite OSprite;
    public Sprite XSprite;
    public TMP_Text winText;
    public GameObject winPanel;
    public GameObject waitingPanel;
    public GameObject playAgainButton;
    public GameObject themeButton;
    public GameObject seeBoardButton;
    public TMP_Text seeBoardButtonText;
    public TMP_Text CurrentPlayerText;
    public char playerTurn;
    public string playerTurnName;
    public string host;
    public string otherPlayer;
    private int numberOfMoves;


    public void OnClick()
    {   
        if(winPanel.activeInHierarchy)
        {
            winPanel.SetActive(false);
            themeButton.SetActive(false);
            seeBoardButton.SetActive(true);
            seeBoardButtonText.text = "Back";
        }
        else
        {
            winPanel.SetActive(true);
            seeBoardButtonText.text = "Board";
        }
        
    }

    void Start()
    {
        photonView = GetComponent<PhotonView>();
        board = new char[,]
       {
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' },
            { '-', '-', '-', '-', '-' }
       };
        playerTurnName = PhotonNetwork.MasterClient.NickName;
        host = PhotonNetwork.MasterClient.NickName;
        otherPlayer = getOtherPlayerName();
        char savedPlayerTurn = PlayerPrefs.HasKey("playerTurn") ?
            PlayerPrefs.GetString("playerTurn")[0] : 'X';

        if (savedPlayerTurn == 'O')
        {
            playerTurn = 'O';
            CurrentPlayerText.text = otherPlayer + "'s turn!";
        }
        else {
            playerTurn = 'X';
            CurrentPlayerText.text = host + "'s turn!";
        }
        char nextPlayerTurn = (playerTurn == 'X') ? 'O' : 'X';
        PlayerPrefs.SetString("playerTurn", nextPlayerTurn.ToString());
        PlayerPrefs.Save();
        numberOfMoves = 0;

        isGameFinished = false;
        moveInProgress = false;
        playAgainButton.gameObject.SetActive(false);
        winPanel.SetActive(false);
        waitingPanel.SetActive(false);
        seeBoardButton.SetActive(false);
        PrintBoard();
    }

    private string getOtherPlayerName() {
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            // Check if the player is not the host
            if (player.NickName != host)
            {
                // This player is not the host, you can use it here
                return player.NickName;
                // Do something with otherPlayerNickname
            }
        }
        return "No name found";
    }

    private bool IsMyTurn()
    {
        if (PhotonNetwork.IsMasterClient && playerTurn == 'X')
        {
            return true;
        }
        else if (!PhotonNetwork.IsMasterClient && playerTurn == 'O')
        {
            return true;
        }
        return false;
    }

    public bool PlayMove(string positionToMove, string pieceSelected) {

            if (pieceSelected == null) {
                Debug.Log("pieceSelect was null ... ");
            }

            int column = (int)pieceSelected[0] - 'A';
            int row = (int)pieceSelected[1] - '1';


            if (playerTurn == 'O')
            {
                board[row, column] = 'O';
            }
            else
            {
                board[row, column] = 'X';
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
                else if (pieceSelected[0] == 'E')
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
            ResetButtons();
            pieceSelected = null;
            moveInProgress = false;
            numberOfMoves++;
            Debug.Log("Number Of Moves: " + numberOfMoves);

            bool isxWinner = CheckWin('X');
            bool isoWinner = CheckWin('O');

            if (playerTurn == 'X')
            {
                if (isxWinner)
                {
                    Debug.Log("X Winner");
                    isGameFinished = true;
                    playAgainButton.gameObject.SetActive(true);
                    CurrentPlayerText.text = " ";
                    winText.text = host + " won " + otherPlayer + " lost";
                    winPanel.SetActive(true);
                    seeBoardButton.SetActive(true);
            }
                else if (isoWinner)
                {
                    Debug.Log("O Winner");
                    isGameFinished = true;
                    CurrentPlayerText.text = " ";
                    playAgainButton.gameObject.SetActive(true);
                    winText.text = host + " lost " + otherPlayer + " won ";
                    winPanel.SetActive(true);
                    seeBoardButton.SetActive(true);
            }

            }
            else if (playerTurn == 'O')
            {
                if (isoWinner)
                {
                    Debug.Log("O Winner");
                    isGameFinished = true;
                    CurrentPlayerText.text = " ";
                    playAgainButton.gameObject.SetActive(true);
                    winText.text = host + " lost " + otherPlayer + " won ";
                    winPanel.SetActive(true);
                    seeBoardButton.SetActive(true);
                }
                else if (isxWinner)
                {
                    Debug.Log("X Winner");
                    isGameFinished = true;
                    CurrentPlayerText.text = " ";
                    playAgainButton.gameObject.SetActive(true);
                    winText.text = host + " won " + otherPlayer + " lost";
                    winPanel.SetActive(true);
                    seeBoardButton.SetActive(true);
                }
            }
            else if (numberOfMoves == 30)
            {
                Debug.Log("Draw");
                isGameFinished = true;
                CurrentPlayerText.text = "Draw";
                playAgainButton.gameObject.SetActive(true);
            }
        return true;
    }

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

    void ResetButtons()
    {
        GameObject piece = GameObject.Find(pieceSelected);
        string[] possibleMoves = GetMoves(pieceSelected);
        ActivatePossibleMoves(possibleMoves, false);
        piece.GetComponent<SquareSelect>().isSelected = false;
    }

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

    public char GetTileState(string tileName)
    {
        int row = tileName[1] - '1';
        int column = tileName[0] - 'A';
        return board[row, column];
    }

    public void CleanupAllSelectionAnimations()
    {
        SquareSelect[] allTiles = FindObjectsOfType<SquareSelect>();
        foreach (SquareSelect tile in allTiles)
        {
            tile.CleanupSelectionAnimation();
        }
    }

    [PunRPC]
    void RPC_PlayMove(string move, string pieceSelected) {
        PlayMove(move, pieceSelected);
    }

    [PunRPC]
    void SwitchTurn() {
        if(playerTurn == 'X') {
            CurrentPlayerText.text = otherPlayer + "'s turn!";
            playerTurn = 'O';
        }
        else if(playerTurn == 'O') {
            CurrentPlayerText.text = host + "'s turn!";
            playerTurn = 'X';
        }
    }


    public void Gamelogic(string move) {
        string piece = GameObject.Find(pieceSelected).ToString();
        if(!IsMyTurn()) {
            Debug.Log("Not My turn");
        }
        else {
            photonView.RPC("RPC_PlayMove", RpcTarget.All, move, piece);
            if (!CheckWin('X') && !CheckWin('O')) {
                photonView.RPC("SwitchTurn", RpcTarget.AllBuffered);
            }
        }
    }

}

