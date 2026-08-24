namespace CaroNet.Shared.AI;

public class EvaluationFunction
{
    private const int AI = 1;
    private const int HUMAN = 2;

    public int EvaluateBoard(int[,] board)
    {
        int aiScore = EvaluatePlayer(board, AI);
        int humanScore = EvaluatePlayer(board, HUMAN);

        return aiScore - humanScore;
    }

    private int EvaluatePlayer(int[,] board, int player)
    {
        int score = 0;

        int size = board.GetLength(0);

        // Horizontal
        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size - 4; col++)
            {
                score += EvaluateLine(
                    board, row, col, 0, 1, player);
            }
        }

        // Vertical
        for (int row = 0; row < size - 4; row++)
        {
            for (int col = 0; col < size; col++)
            {
                score += EvaluateLine(
                    board, row, col, 1, 0, player);
            }
        }

        // Diagonal \
        for (int row = 0; row < size - 4; row++)
        {
            for (int col = 0; col < size - 4; col++)
            {
                score += EvaluateLine(
                    board, row, col, 1, 1, player);
            }
        }

        // Diagonal /
        for (int row = 0; row < size - 4; row++)
        {
            for (int col = 4; col < size; col++)
            {
                score += EvaluateLine(
                    board, row, col, 1, -1, player);
            }
        }

        return score;
    }

    private int EvaluateLine(
        int[,] board,
        int row,
        int col,
        int rowDirection,
        int colDirection,
        int player)
    {
        int opponent = player == AI ? HUMAN : AI;

        int count = 0;
        int empty = 0;

        for (int i = 0; i < 5; i++)
        {
            int r = row + i * rowDirection;
            int c = col + i * colDirection;

            if (board[r, c] == player)
                count++;
            else if (board[r, c] == 0)
                empty++;
            else if (board[r, c] == opponent)
                return 0;
        }

        return GetPatternScore(count, empty);
    }

    private int GetPatternScore(int count, int empty)
    {
        if (count == 5)
            return 100000;

        if (count == 4 && empty == 1)
            return 10000;

        if (count == 3 && empty == 2)
            return 500;

        if (count == 2 && empty == 3)
            return 50;

        if (count == 1 && empty == 4)
            return 10;

        return 0;
    }
}