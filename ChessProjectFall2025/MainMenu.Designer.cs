namespace ChessProjectFall2025
{
    partial class MainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btn_StartGame;
        private System.Windows.Forms.Button btn_PlayVsComputer;
        private System.Windows.Forms.Button btn_Exit;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_StartGame = new System.Windows.Forms.Button();
            this.btn_PlayVsComputer = new System.Windows.Forms.Button();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_StartGame
            // 
            this.btn_StartGame.Location = new System.Drawing.Point(330, 200);
            this.btn_StartGame.Name = "btn_StartGame";
            this.btn_StartGame.Size = new System.Drawing.Size(140, 30);
            this.btn_StartGame.TabIndex = 0;
            this.btn_StartGame.Text = "Player vs Player";
            this.btn_StartGame.UseVisualStyleBackColor = true;
            this.btn_StartGame.Click += new System.EventHandler(this.btn_StartGame_Click);
            // 
            // btn_PlayVsComputer
            // 
            this.btn_PlayVsComputer.Location = new System.Drawing.Point(330, 250);
            this.btn_PlayVsComputer.Name = "btn_PlayVsComputer";
            this.btn_PlayVsComputer.Size = new System.Drawing.Size(140, 30);
            this.btn_PlayVsComputer.TabIndex = 1;
            this.btn_PlayVsComputer.Text = "Player vs Computer";
            this.btn_PlayVsComputer.UseVisualStyleBackColor = true;
            this.btn_PlayVsComputer.Click += new System.EventHandler(this.btn_PlayVsComputer_Click);
            // 
            // btn_Exit
            // 
            this.btn_Exit.Location = new System.Drawing.Point(330, 300);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(140, 30);
            this.btn_Exit.TabIndex = 2;
            this.btn_Exit.Text = "Exit";
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_Exit);
            this.Controls.Add(this.btn_PlayVsComputer);
            this.Controls.Add(this.btn_StartGame);
            this.Name = "MainMenu";
            this.Text = "Chess Game - Main Menu";
            this.ResumeLayout(false);
        }

        #endregion
    }
}
