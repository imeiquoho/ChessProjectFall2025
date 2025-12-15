using ChessProjectFall2025.BaseGameLogic;
using ChessProjectFall2025.ChessPieces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ChessProjectFall2025
{
    public class ChessBoard
    {
        private ChessPiece[,] squares = new ChessPiece[8, 8];
        private List<Move> moveHistory = new List<Move>();

        private Point topLeftOfBoard = new Point(50, 50);
        private int squareSize = 80;

        private Brush darkSquareBrush = Brushes.SaddleBrown;
        private Brush lightSquareBrush = Brushes.Beige;
        private Brush selectedSquareBrush = new SolidBrush(Color.FromArgb(200, Color.Yellow));

        public PieceColor CurrentPlayer { get; private set; } = PieceColor.White;
        public GameState State { get; private set; } = GameState.InProgress;

        public ChessBoard()
        {
            InitializeBoard();
        }

        public void InitializeBoard()
        {
            ClearBoard();
            moveHistory.Clear();

            CurrentPlayer = PieceColor.White;
            State = GameState.InProgress;

            SetupPawns();
            SetupPieces();
            UpdateAllPiecePositions();
        }

        private void ClearBoard()
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    squares[x, y] = null;
        }

        private void SetupPawns()
        {
            for (int x = 0; x < 8; x++)
            {
                squares[x, 1] = new Pawn(PieceColor.White, new BoardPosition(x, 1));
                squares[x, 6] = new Pawn(PieceColor.Black, new BoardPosition(x, 6));
            }
        }

        private void SetupPieces()
        {
            squares[0, 0] = new Rook(PieceColor.White, new BoardPosition(0, 0));
            squares[1, 0] = new Knight(PieceColor.White, new BoardPosition(1, 0));
            squares[2, 0] = new Bishop(PieceColor.White, new BoardPosition(2, 0));
            squares[3, 0] = new Queen(PieceColor.White, new BoardPosition(3, 0));
            squares[4, 0] = new King(PieceColor.White, new BoardPosition(4, 0));
            squares[5, 0] = new Bishop(PieceColor.White, new BoardPosition(5, 0));
            squares[6, 0] = new Knight(PieceColor.White, new BoardPosition(6, 0));
            squares[7, 0] = new Rook(PieceColor.White, new BoardPosition(7, 0));

            squares[0, 7] = new Rook(PieceColor.Black, new BoardPosition(0, 7));
            squares[1, 7] = new Knight(PieceColor.Black, new BoardPosition(1, 7));
            squares[2, 7] = new Bishop(PieceColor.Black, new BoardPosition(2, 7));
            squares[3, 7] = new Queen(PieceColor.Black, new BoardPosition(3, 7));
            squares[4, 7] = new King(PieceColor.Black, new BoardPosition(4, 7));
            squares[5, 7] = new Bishop(PieceColor.Black, new BoardPosition(5, 7));
            squares[6, 7] = new Knight(PieceColor.Black, new BoardPosition(6, 7));
            squares[7, 7] = new Rook(PieceColor.Black, new BoardPosition(7, 7));
        }

        private void UpdateAllPiecePositions()
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    squares[x, y]?.UpdateScreenPosition(topLeftOfBoard, squareSize);
        }

        // ===== Drawing =====
        public void Draw(PaintEventArgs e, BoardPosition? selected = null, List<BoardPosition> validMoves = null)
        {
            DrawBoard(e, selected, validMoves);
            DrawPieces(e);
        }

        private void DrawBoard(PaintEventArgs e, BoardPosition? selected, List<BoardPosition> validMoves)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var pos = new BoardPosition(x, y);
                    var rect = GetSquareRectangle(pos);

                    bool light = (x + y) % 2 == 0;
                    Brush brush = light ? lightSquareBrush : darkSquareBrush;

                    e.Graphics.FillRectangle(brush, rect);

                    if (selected.HasValue && selected.Value == pos)
                        e.Graphics.FillRectangle(selectedSquareBrush, rect);

                    if (validMoves != null && validMoves.Contains(pos))
                        e.Graphics.FillRectangle(
                            new SolidBrush(Color.FromArgb(120, Color.LightGreen)), rect);

                    e.Graphics.DrawRectangle(Pens.Black, rect);
                }
            }
        }

        private void DrawPieces(PaintEventArgs e)
        {
            foreach (var piece in squares)
                piece?.Draw(e);
        }

        // ===== Board Helpers =====
        public Rectangle GetSquareRectangle(BoardPosition pos)
        {
            return new Rectangle(
                topLeftOfBoard.X + pos.X * squareSize,
                topLeftOfBoard.Y + pos.Y * squareSize,
                squareSize,
                squareSize);
        }

        public BoardPosition? ScreenToBoardPosition(Point p)
        {
            int x = (p.X - topLeftOfBoard.X) / squareSize;
            int y = (p.Y - topLeftOfBoard.Y) / squareSize;
            return BoardPosition.IsValid(x, y) ? new BoardPosition(x, y) : (BoardPosition?)null;

        }

        public ChessPiece GetPieceAt(BoardPosition pos) =>
            pos.IsValid() ? squares[pos.X, pos.Y] : null;

        private void SetPieceAt(BoardPosition pos, ChessPiece piece)
        {
            squares[pos.X, pos.Y] = piece;
            piece?.UpdateScreenPosition(topLeftOfBoard, squareSize);
        }

        public bool IsSquareOccupied(BoardPosition pos) => GetPieceAt(pos) != null;
        public bool IsSquareOccupiedByFriend(BoardPosition pos, PieceColor c) =>
            GetPieceAt(pos)?.Color == c;
        public bool IsSquareOccupiedByOpponent(BoardPosition pos, PieceColor c) =>
            GetPieceAt(pos)?.Color != c && GetPieceAt(pos) != null;

        // ===== Gameplay =====
        public bool MovePiece(BoardPosition from, BoardPosition to)
        {
            var piece = GetPieceAt(from);
            if (piece == null || piece.Color != CurrentPlayer) return false;
            if (!piece.CanMoveTo(to, this)) return false;

            SetPieceAt(from, null);
            piece.MoveTo(to);
            SetPieceAt(to, piece);

            CurrentPlayer = CurrentPlayer == PieceColor.White ? PieceColor.Black : PieceColor.White;
            return true;
        }

        public List<BoardPosition> GetValidMovesForPiece(BoardPosition pos)
        {
            var piece = GetPieceAt(pos);
            return piece == null ? new List<BoardPosition>() : piece.GetValidMoves(this);
        }

        // ===== AI SUPPORT =====
        public List<Move> GetAllValidMoves(PieceColor player)
        {
            var list = new List<Move>();

            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                {
                    var piece = squares[x, y];
                    if (piece != null && piece.Color == player)
                        foreach (var to in piece.GetValidMoves(this))
                            list.Add(new Move(new BoardPosition(x, y), to, piece, GetPieceAt(to)));
                }

            return list;
        }
    }
}
