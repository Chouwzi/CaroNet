namespace CaroNet.Shared.AI;

public class AlphaBeta
{
    private const int AI = 1;
    private const int HUMAN = 2;

    private readonly EvaluationFunction _evaluator;

    public AlphaBeta(EvaluationFunction evaluator)
    {
        _evaluator = evaluator;
    }

    public (int Row, int Col) FindBestMove(
        int[,] board,
        int depth)
    {
        int bestScore = int.MinValue;
        (int Row, int Col) bestMove = (-1, -1);

        int size = board.GetLength(0);

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                if (board[row, col] != 0)
                    continue;

                board[row, col] = AI;

                int score = Minimax(
                    board,
                    depth - 1,
                    int.MinValue,
                    int.MaxValue,
                    false);

                board[row, col] = 0;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = (row, col);
                }
            }
        }

        return bestMove;
    }

    private int Minimax(
        int[,] board,
        int depth,
        int alpha,
        int beta,
        bool maximizingPlayer)
    {
        if (depth == 0)
        {
            return _evaluator.EvaluateBoard(board);
        }

        int size = board.GetLength(0);

        if (maximizingPlayer)
        {
            int maxScore = int.MinValue;

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    if (board[row, col] != 0)
                        continue;

                    board[row, col] = AI;

                    int score = Minimax(
                        board,
                        depth - 1,
                        alpha,
                        beta,
                        false);

                    board[row, col] = 0;

                    maxScore = Math.Max(maxScore, score);

                    alpha = Math.Max(alpha, score);

                    // Alpha-Beta Pruning
                    if (beta <= alpha)
                        break;
                }
            }

            return maxScore;
        }
        else
        {
            int minScore = int.MaxValue;

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    if (board[row, col] != 0)
                        continue;

                    board[row, col] = HUMAN;

                    int score = Minimax(
                        board,
                        depth - 1,
                        alpha,
                        beta,
                        true);

                    board[row, col] = 0;

                    minScore = Math.Min(minScore, score);

                    beta = Math.Min(beta, score);

                    // Alpha-Beta Pruning
                    if (beta <= alpha)
                        break;
                }
            }

            return minScore;
        }
    }
}