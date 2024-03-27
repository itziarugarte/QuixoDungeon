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
    // note: do NOT change this to 10
    public int layersToSearch = 2;

    private List<MoveList> listOfMoves = new List<MoveList>();
    private char[,] masterBoard = new char[5, 5];
    private char AIChar;
    private char opponentChar;
    private bool isAIMove;
    private GameObject console;
    private short layersDeep = 0;
    int alpha = int.MinValue;
    int beta = int.MinValue;

    // rewards for the reward system function for the AI
    private const short win_reward = short.MaxValue;
    private const short loss_reward = short.MinValue;
    private const short tile_reward = 2;
    private const short rowcol_reward = 3;
    private const short nearWin_reward = 5;

    // Start is called before the first frame update
    void Start()
    {
        console = GameObject.Find("Board");
    }

    void Update()
    {

    }

    // defining the action space, aka all possible actions on the board
    private List<MoveList> AllPossibleActions(char[,] board)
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

        List<MoveList> moveLists = new List<MoveList>();
        MoveList move = new MoveList();

        for (int i = 0; i < currentListOfMoves.Count; i++)
        {
            move.moveToMake = currentListOfMoves[i];
            move.branch = (short)i;
            moveLists.Add(move);
            move = new MoveList();
        }

        return moveLists;
    }

    private int RewardSystem(char[,] board)
    {
        int reward = 0;

        if (CheckSimWin(AIChar, board))
            return win_reward;
        else if (CheckSimWin(opponentChar, board))
            return loss_reward;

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
        int topDownDiagonalControl = 0;
        int bottomUpDiagonalControl = 0;

        for (int i = 0; i < 5; i++)
        {
            if (board[i, i] == nearWinChar)
                topDownDiagonalControl++;
            if (board[i, 4 - i] == nearWinChar)
                bottomUpDiagonalControl++;
            for (int j = 0; j < 5; j++)
            {
                if (board[i, j] == nearWinChar)
                    rowControl++;
                if (board[j, i] == nearWinChar)
                    colControl++;
            }
            if (rowControl > 3 || colControl > 3 || topDownDiagonalControl > 3 || bottomUpDiagonalControl > 3)
                return true;
            rowControl = 0;
            colControl = 0;
        }
        return false;
    }

    public bool CheckSimWin(char letter, char[,] board)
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

    private char[,] SimulateMove(char[,] board, MoveList moveSet, int currentLayer, short currentBranch, bool isAITurn, bool pruned = true)
    {

        char[,] currentBoard = new char[5, 5];
        Array.Copy(board, currentBoard, board.Length);

        string sendToPositionString = moveSet.moveToMake[3].ToString() + moveSet.moveToMake[4].ToString();
        string selectedBoardPosition = moveSet.moveToMake[0].ToString() + moveSet.moveToMake[1].ToString();

        int column = (int)selectedBoardPosition[0] - 'A';
        int row = (int)selectedBoardPosition[1] - '1';

        // changes the character value at the specified part of the board.
        if (isAITurn)
            currentBoard[row, column] = AIChar;
        else
            currentBoard[row, column] = opponentChar;

        char temp = currentBoard[row, column];

        if (selectedBoardPosition[0] == sendToPositionString[0])
        {
            if (selectedBoardPosition[1] < sendToPositionString[1]) currentBoard = DownMove(row, column, currentBoard);
            else if (selectedBoardPosition[1] > sendToPositionString[1]) currentBoard = UpMove(row, column, currentBoard);
        }
        else if (selectedBoardPosition[1] == sendToPositionString[1])
        {
            if (selectedBoardPosition[0] < sendToPositionString[0]) currentBoard = RightMove(row, column, currentBoard);
            else if (selectedBoardPosition[0] > sendToPositionString[0]) currentBoard = LeftMove(row, column, currentBoard);
        }

        currentBoard[(int)sendToPositionString[1] - '1', (int)sendToPositionString[0] - 'A'] = temp;

        //List<MoveList> moveList = AllPossibleActions(currentBoard);

        //if (masterBoard != board && pruned && (!CheckSimWin(AIChar, board) || !CheckSimWin(opponentChar, board)))
        //    IterateBoards(currentBoard, currentLayer + 1, moveList, !isAITurn, true, currentBranch);

        return currentBoard;
    }

    void PrintBoard(char[,] board)
    {
        string printedBoard = new string("\n");
        for (int i = 0; i < 5; i++)
        {
            for(int j = 0; j < 5; j++)
            {
                printedBoard += (board[i, j] + " ");
            }
            printedBoard += "\n";
        }
        Debug.Log(printedBoard);
    }

    public void StartAIMove(char[,] board)
    {
        listOfMoves = new List<MoveList>();
        isAIMove = true;
        bool isOMove;

        if(console.GetComponent<AIGameManager>() != null)
        {
            if(console.GetComponent<AIGameManager>().playerTurn == 'O')
                 isOMove = true;
            else
                isOMove = false;
        }
        else
        {
            if (console.GetComponent<AIStoryModeGameManager>().playerTurn == 'O')
                isOMove = true;
            else
                isOMove = false;
        }
        

        if (isOMove)
        {
            AIChar = 'O';
            opponentChar = 'X';
        }
        else
        {
            AIChar = 'X';
            opponentChar = 'O';
        }

        masterBoard = board;
        layersDeep = 0;

        char[,] moveToMake = new char[5, 5];
        Array.Copy(masterBoard, moveToMake, moveToMake.Length);

        listOfMoves = AllPossibleActions(moveToMake);
        

        int optimalMove = IterateBoards(moveToMake, layersDeep, listOfMoves, isAIMove);
        string firstSelectedPiece = Convert.ToString(listOfMoves[optimalMove].moveToMake[0]) + Convert.ToString(listOfMoves[optimalMove].moveToMake[1]);
        string secondSelectedPiece = Convert.ToString(listOfMoves[optimalMove].moveToMake[3]) + Convert.ToString(listOfMoves[optimalMove].moveToMake[4]);

        if (console.GetComponent<AIGameManager>() != null)
            console.GetComponent<AIGameManager>().PlayAIMove(firstSelectedPiece, secondSelectedPiece);
        else
            console.GetComponent<AIStoryModeGameManager>().PlayAIMove(firstSelectedPiece,secondSelectedPiece);
    }

    private int IterateBoards(char[,] board, int layers, List<MoveList> moveSet, bool isAITurn, bool pruned = false, short originalBranch = 0)
    {

        int bestMoveBranch = 0;
        int value;
        int bestValue = int.MinValue;
        char[,] newBoard = new char[5, 5];

        foreach (var move in moveSet)
        {
            Array.Copy(SimulateMove(board, move, layers, move.branch, isAITurn), newBoard, newBoard.Length);
            value = ABPrune(newBoard, layers + 1, int.MinValue, int.MaxValue, !isAITurn);
            if (value > bestValue)
            {
                bestValue = value;
                bestMoveBranch = move.branch;
            }
        }
        return bestMoveBranch;
    }

    private int FindAverageReward(List<MoveList> moveSet)
    {
        int sum = 0;
        foreach (var move in moveSet)
        {
            sum += move.rewardWorth;
        }
        return sum / moveSet.Count;
    }

    private int ABPrune(char[,] board, int layers, int alpha, int beta, bool isAITurn, short originalBranch = 0)
    {
        if (layers >= layersToSearch || CheckSimWin(opponentChar, board) || CheckSimWin(AIChar, board))
        {
            return RewardSystem(board);
            //if (isAITurn)
            //    return int.MaxValue;
            //else
            //    return int.MinValue;
        }

        List<MoveList> moveSet = AllPossibleActions(board);

        if (isAITurn)
        {
            int value = int.MinValue;
            char[,] newBoard;
            foreach (var move in moveSet)
            {
                newBoard = new char[5, 5];
                Array.Copy(SimulateMove(board, move, layers, move.branch, isAITurn), newBoard, newBoard.Length);
                value = Mathf.Max(value, ABPrune(board, layers + 1, alpha, beta, !isAITurn, move.branch));
                alpha = Mathf.Max(alpha, value);
                if (value > beta) break;
            }
            return value;
        }
        else
        {
            int value = int.MaxValue;
            char[,] newBoard;
            foreach (var move in moveSet)
            {
                newBoard = new char[5, 5];
                Array.Copy(SimulateMove(board, move, layers, move.branch, isAITurn), newBoard, newBoard.Length);
                value = Mathf.Min(value, ABPrune(board, layers + 1, alpha, beta, !isAITurn, move.branch));
                beta = Mathf.Min(beta, value);
                if (value < alpha) break;
            }
            return value;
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
