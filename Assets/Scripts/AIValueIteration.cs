using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using UnityEngine;

class MoveList
{
    public string moveToMake;
    public int rewardWorth = 0;
    public short branch = 0;
}


public class AIValueIteration : MonoBehaviour
{
    public int layersToSearch = 2;

    private List<MoveList> listOfMoves = new List<MoveList>();
    private char[,] masterBoard = new char[5, 5];
    private char AIChar;
    private bool isOMove;
    private GameObject console;
    private string sendToPositionString;
    private short layersDeep = 0;

    // rewards for the reward system function for the AI
    private const short win_reward = 10;
    private const short loss_reward = -10;
    private const short draw_reward = 1;
    private const short tile_reward = 1;
    private const short rowcol_reward = 2;
    private const short nearWin_reward = 3;

    // Start is called before the first frame update
    void Start()
    {
        console = GameObject.Find("Board");
    }

    void Update()
    {

    }

    // defining the action space, aka all possible actions on the board
    private List<string> AllPossibleActions(char[,] board)
    {
        List<string> currentListOfMoves = new List<string>();
        if (board != null)
        {
            for (int i = 0; i < 5; i++)
            {
                if ((board[i, 0] == AIChar || board[i, 0] == '-') && i != 4) // check left side
                {
                    currentListOfMoves.Add("A" + (i + 1) + " E" + (i + 1)); // Right Move
                    if (i != 0) currentListOfMoves.Add("A" + (i + 1) + " A1"); // Up Move
                    if (i != 4) currentListOfMoves.Add("A" + (i + 1) + " A5"); // Down Move
                }
                if ((board[i, 4] == AIChar || board[i, 4] == '-') && i != 0) // check right side
                {
                    currentListOfMoves.Add("E" + (i + 1) + " A" + (i + 1)); // Left Move
                    if (i != 0) currentListOfMoves.Add("E" + (i + 1) + " E1"); // Up Move
                    if (i != 4) currentListOfMoves.Add("E" + (i + 1) + " E5"); // Down Move
                }
                if ((board[0, i] == AIChar || board[0, i] == '-') && i != 0) // check top side
                {
                    if (i != 4) currentListOfMoves.Add(Convert.ToChar(i + 'A') + "1" + " E1"); // Right Move
                    if (i != 0) currentListOfMoves.Add(Convert.ToChar(i + 'A') + "1" + " A1"); // Left Move
                    currentListOfMoves.Add(Convert.ToChar(i + 'A') + "1 " + Convert.ToChar(i + 'A') + "5"); // Down Move
                }
                if ((board[4, i] == AIChar || board[4, i] == '-') && i != 4) // check bottom side
                {
                    if (i != 4) currentListOfMoves.Add((Convert.ToChar(i + 'A')) + "5" + " E5"); // Right Move
                    if (i != 0) currentListOfMoves.Add(Convert.ToChar(i + 'A') + "5" + " A5"); // Left Move
                    currentListOfMoves.Add(Convert.ToChar(i + 'A') + "5 " + Convert.ToChar(i + 'A') + "1"); // Up Move
                }
            }
        }
        return currentListOfMoves;
    }

    private int RewardSystem(char[,] board)
    {
        int reward = 0;
        char opponentChar;

        if (AIChar == 'O')
            opponentChar = 'X';
        else
            opponentChar = 'O';

        if (console.GetComponent<AIGameManager>().CheckWin(AIChar))
            reward += win_reward;
        else if (console.GetComponent<AIGameManager>().CheckWin(opponentChar))
            reward += loss_reward;

        else
        {
            reward += rowcol_reward * ControlledRowsAndColumnsReward(board, AIChar);
            reward -= rowcol_reward * ControlledRowsAndColumnsReward(board, opponentChar);

            reward += tile_reward * ControlledTiles(board, AIChar);

            if (NearWinReward(board, AIChar))
            {
                reward += nearWin_reward;
            }
            if (NearWinReward(board, opponentChar))
            {
                reward -= nearWin_reward;
            }
        }
        return reward;
    }

    private int ControlledRowsAndColumnsReward(char[,] board, char controlChar)
    {
        int rowControl = 0;
        int colControl = 0;
        int totalControl = 0;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (board[i, j] == controlChar)
                    rowControl++;
                if (board[j, i] == controlChar)
                    colControl++;
            }
            if (rowControl > 2)
                totalControl++;
            if (colControl > 2)
                totalControl++;
        }
        return totalControl;
    }

    private int ControlledTiles(char[,] board, char controlChar)
    {
        int controlledTiles = 0;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (board[i, j] == controlChar)
                    controlledTiles++;
            }
        }
        return controlledTiles;
    }

    private bool NearWinReward(char[,] board, char nearWinChar)
    {
        int rowControl = 0;
        int colControl = 0;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (board[i, j] == nearWinChar)
                    rowControl++;
                if (board[j, i] == nearWinChar)
                    colControl++;
            }
            if (rowControl > 4 || colControl > 4)
                return true;
        }
        return false;
    }

    private bool SimulateMove(char[,] board, MoveList moveSet, int currentLayer, short currentBranch)
    {

        char[,] currentBoard = new char[5, 5];
        Array.Copy(board, currentBoard, board.Length);

        string sendToPositionString = moveSet.moveToMake[3].ToString() + moveSet.moveToMake[4].ToString();
        string selectedBoardPosition = moveSet.moveToMake[0].ToString() + moveSet.moveToMake[1].ToString();

        int column = (int)sendToPositionString[0] - 'A';
        int row = (int)sendToPositionString[1] - '1';

        // changes the character value at the specified part of the board.
        currentBoard[row, column] = AIChar;

        char temp = currentBoard[row, column];

        //Top Left
        if (selectedBoardPosition == "A1")
        {
            if (sendToPositionString != "A5" && sendToPositionString != "E1") return false;
            if (sendToPositionString == "A5") currentBoard = DownMove(row, column, currentBoard);
            if (sendToPositionString == "E1") currentBoard = RightMove(row, column, currentBoard);
        }
        // Bottom Left
        else if (selectedBoardPosition == "A5")
        {
            if (sendToPositionString != "A1" && sendToPositionString != "E5") return false;
            if (sendToPositionString == "A1") currentBoard = UpMove(row, column, currentBoard);
            if (sendToPositionString == "E5") currentBoard = RightMove(row, column, currentBoard);
        }
        // Top Right
        else if (selectedBoardPosition == "E1")
        {
            if (sendToPositionString != "A1" && sendToPositionString != "E5") return false;
            if (sendToPositionString == "A1") currentBoard = LeftMove(row, column, currentBoard);
            if (sendToPositionString == "E5") currentBoard = DownMove(row, column, currentBoard);
        }
        // Bottom Right
        else if (selectedBoardPosition == "E5")
        {
            if (sendToPositionString != "A5" && sendToPositionString != "E1") return false;
            if (sendToPositionString == "A5") currentBoard = LeftMove(row, column, currentBoard);
            if (sendToPositionString == "E1") currentBoard = UpMove(row, column, currentBoard);
        }

        else
        {
            // Top Row
            if (selectedBoardPosition[1] == '1')
            {
                string potentialPosition = selectedBoardPosition[0] + "5";

                if (sendToPositionString != "A1" && sendToPositionString != "E1" && sendToPositionString != potentialPosition) return false;
                if (sendToPositionString == "A1") currentBoard = LeftMove(row, column, currentBoard);
                else if (sendToPositionString == "E1") currentBoard = RightMove(row, column, currentBoard);
                else currentBoard = DownMove(row, column, currentBoard);
            }
            // Bottom Row
            else if (selectedBoardPosition[1] == '5')
            {
                string potentialPosition = selectedBoardPosition[0] + "1";

                if (sendToPositionString != "A5" && sendToPositionString != "E5" && sendToPositionString != potentialPosition) return false;
                if (sendToPositionString == "A5") currentBoard = LeftMove(row, column, currentBoard);
                else if (sendToPositionString == "E5") currentBoard = RightMove(row, column, currentBoard);
                else currentBoard = UpMove(row, column, currentBoard);
            }

            // Left column
            else if (selectedBoardPosition[0] == 'A')
            {
                string potentialPosition = "E" + selectedBoardPosition[1];

                if (sendToPositionString != "A1" && sendToPositionString != "A5" && sendToPositionString != potentialPosition) return false;
                if (sendToPositionString == "A1") currentBoard = UpMove(row, column, currentBoard);
                else if (sendToPositionString == "A5") currentBoard = DownMove(row, column, currentBoard);
                else currentBoard = RightMove(row, column, currentBoard);

            }
            // Right column
            else if ((sendToPositionString[0] == 'E'))
            {
                string potentialPosition = "A" + selectedBoardPosition[1];

                if (sendToPositionString != "E1" && sendToPositionString != "E5" && sendToPositionString != potentialPosition) return false;

                if (sendToPositionString == "E1") currentBoard = UpMove(row, column, currentBoard);
                else if (sendToPositionString == "E5") currentBoard = DownMove(row, column, currentBoard);
                else currentBoard = LeftMove(row, column, currentBoard);
            }
        }

        currentBoard[(int)sendToPositionString[1] - '1', (int)sendToPositionString[0] - 'A'] = temp;

        List<string> moveList = AllPossibleActions(currentBoard);
        List<MoveList> moveLists = new List<MoveList>();
        MoveList move = new MoveList();

        for (int i = 0; i < moveList.Count; i++)
        {
            move.moveToMake = moveList[i];
            move.branch = (short)i;
            moveLists.Add(move);
        }

        IterateBoards(currentBoard, currentLayer + 1, moveLists, currentBranch);
        listOfMoves[currentBranch].rewardWorth += RewardSystem(currentBoard);

        return true;
    }

    public void StartAIMove(char[,] board)
    {
        listOfMoves = new List<MoveList>();
        bool isOMove;
        if (console.GetComponent<AIGameManager>().playerTurn == 'O')
        {
             isOMove = true;
        }
        else
        {
            isOMove = false;
        }
        if (isOMove)
            AIChar = 'O';
        else
            AIChar = 'X';

        masterBoard = board;
        layersDeep = 0;

        char[,] moveToMake = new char[5, 5];
        Array.Copy(masterBoard, moveToMake, moveToMake.Length);
        MoveList move = new MoveList();

        List<string> moveList = AllPossibleActions(moveToMake);
        for (int i = 0; i < moveList.Count; i++)
        {
            move = new MoveList();
            move.moveToMake = moveList[i];
            move.branch = (short)i;
            listOfMoves.Add(move);
        }
        IterateBoards(moveToMake, layersDeep, listOfMoves);

        int optimalMove = FindMaxReward(listOfMoves);
        string firstSelectedPiece = Convert.ToString(listOfMoves[optimalMove].moveToMake[0]) + Convert.ToString(listOfMoves[optimalMove].moveToMake[1]);
        string secondSelectedPiece = Convert.ToString(listOfMoves[optimalMove].moveToMake[3]) + Convert.ToString(listOfMoves[optimalMove].moveToMake[4]);

        console.GetComponent<AIGameManager>().PlayAIMove(firstSelectedPiece, secondSelectedPiece);
        //console.SendMessage("GetPieceToBeMoved", firstSelectedPiece);
        //console.SendMessage("PlayMove", secondSelectedPiece);
    }

    private void IterateBoards(char[,] board, int layers, List<MoveList> moveSet, short originalBranch = 0)
    {
        if (layersToSearch != layers)
        {
            foreach (var move in moveSet)
            {
                if (layers == 0)
                    SimulateMove(board, move, layers, move.branch);
                else
                    SimulateMove(board, move, layers, originalBranch);
            }
        }
    }

    //General structure from stack overflow at https://stackoverflow.com/questions/3464934/get-max-value-from-listmytype
    private int FindMaxReward(List<MoveList> list)
    {
        int maxReward = int.MinValue;
        int maxRewardBranch = 0;
        foreach (var move in list)
        {
            if (move.rewardWorth > maxReward)
            {
                maxReward = move.rewardWorth;
                maxRewardBranch = move.branch;
            }
        }
        return maxRewardBranch;
    }

    // Helper function to shift board pieces when making down move
    private char[,] LeftMove(int row, int column, char[,] board)
    {
        for (int i = column; i > 0; i--)
        {
            board[row, i] = board[row, i - 1];
        }
        return board;
    }
    private char[,] DownMove(int row, int column, char[,] board)
    {
        for (int i = row; i < 4; i++)
        {
            board[i, column] = board[i + 1, column];
        }
        return board;
    }
    private char[,] UpMove(int row, int column, char[,] board)
    {
        for (int i = row; i > 0; i--)
        {
            board[i, column] = board[i - 1, column];
        }
        return board;
    }
    private char[,] RightMove(int row, int column, char[,] board)
    {
        for (int i = column; i < 4; i++)
        {
            board[row, i] = board[row, i + 1];
        }
        return board;
    }
}
