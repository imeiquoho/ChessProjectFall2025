using ChessProjectFall2025.BaseGameLogic;
using System;
using System.Windows.Forms;

namespace ChessProjectFall2025
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        // Player vs Player
        private void btn_StartGame_Click(object sender, EventArgs e)
        {
            ChessBoardForm gameForm = new ChessBoardForm(GameMode.PlayerVsPlayer);
            gameForm.Show();
            this.Hide();
        }

        // Player vs Computer
        private void btn_PlayVsComputer_Click(object sender, EventArgs e)
        {
            ChessBoardForm gameForm = new ChessBoardForm(GameMode.PlayerVsComputer);
            gameForm.Show();
            this.Hide();
        }

        // Exit
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
