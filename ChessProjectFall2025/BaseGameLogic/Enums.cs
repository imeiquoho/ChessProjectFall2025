using System;

namespace ChessProjectFall2025.BaseGameLogic
{
    public enum PieceColor
    {
        White,
        Black
    }

    public enum PieceType
    {
        King,
        Queen,
        Rook,
        Bishop,
        Knight,
        Pawn
    }

    public enum GameState
    {
        InProgress,
        Check,
        CheckMate,
        StaleMate
    }

    // Game mode selection
    public enum GameMode
    {
        PlayerVsPlayer,
        PlayerVsComputer
    }
}
