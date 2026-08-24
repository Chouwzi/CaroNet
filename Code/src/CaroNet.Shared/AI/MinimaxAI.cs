namespace CaroNet.Shared.AI;

public class MinimaxAI
{
    private readonly AlphaBeta _alphaBeta;

    public MinimaxAI()
    {
        var evaluator = new EvaluationFunction();

        _alphaBeta = new AlphaBeta(evaluator);
    }

    public (int Row, int Col) GetBestMove(
        int[,] board,
        int depth = 2)
    {
        return _alphaBeta.FindBestMove(
            board,
            depth);
    }
}