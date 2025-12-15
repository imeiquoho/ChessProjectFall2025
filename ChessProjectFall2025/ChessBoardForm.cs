using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ChessProjectFall2025.BaseGameLogic;

namespace ChessProjectFall2025
{
    public partial class ChessBoardForm : Form
    {
        private ChessBoard board;
        private BoardPosition? selectedPosition = null;
        private List<BoardPosition> validMoves = new List<BoardPosition>();

        private GameMode gameMode;

        // Main constructor (used by MainMenu)
        public ChessBoardForm(GameMode mode)
        {
            InitializeComponent();

            gameMode = mode;
            board = new ChessBoard();

            this.DoubleBuffered = true;
            this.Paint += ChessBoardForm_Paint;
            this.MouseClick += ChessBoardForm_MouseClick;
            this.Resize += (s, e) => Invalidate();
        }

        // Designer-safe constructor
        public ChessBoardForm() : this(GameMode.PlayerVsPlayer) { }

        private void ChessBoardForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            // Draw board + pieces
            board.Draw(e, selectedPosition, validMoves);

            string modeText = gameMode == GameMode.PlayerVsComputer
                ? "Player vs Computer"
                : "Player vs Player";

            e.Graphics.DrawString(
                $"Current Player: {board.CurrentPlayer} ({modeText})",
                new Font("Arial", 12, FontStyle.Bold),
                Brushes.DarkBlue,
                10,
                10
            );
        }

        private void ChessBoardForm_MouseClick(object sender, MouseEventArgs e)
        {
            // Block clicks while AI is playing
            if (gameMode == GameMode.PlayerVsComputer &&
                board.CurrentPlayer == PieceColor.Black)
                return;

            var clickedPos = board.ScreenToBoardPosition(new Point(e.X, e.Y));

            if (!clickedPos.HasValue)
            {
                selectedPosition = null;
                validMoves.Clear();
                Invalidate();
                return;
            }

            if (!selectedPosition.HasValue)
            {
                var piece = board.GetPieceAt(clickedPos.Value);
                if (piece != null && piece.Color == board.CurrentPlayer)
                {
                    selectedPosition = clickedPos.Value;
                    validMoves = board.GetValidMovesForPiece(clickedPos.Value);
                    Invalidate();
                }
            }
            else
            {
                if (clickedPos.Value == selectedPosition.Value)
                {
                    selectedPosition = null;
                    validMoves.Clear();
                    Invalidate();
                    return;
                }

                bool moved = board.MovePiece(selectedPosition.Value, clickedPos.Value);

                selectedPosition = null;
                validMoves.Clear();
                Invalidate();

                if (!moved) return;

                // AI move
                if (gameMode == GameMode.PlayerVsComputer &&
                    board.CurrentPlayer == PieceColor.Black)
                {
                    MakeComputerMove();
                }
            }
        }

        private void MakeComputerMove()
        {
            var moves = board.GetAllValidMoves(board.CurrentPlayer);
            if (moves.Count == 0) return;

            Random rng = new Random();
            var move = moves[rng.Next(moves.Count)];

            board.MovePiece(move.From, move.To);
            Invalidate();
        }

        private void btn_ExitGame_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
