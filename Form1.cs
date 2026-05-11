using System;
using System.Linq;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        private char player, computer;
        private bool gameOver = false;
        private Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            AskPlayerChoice();
        }

        private void AskPlayerChoice()
        {
            var result = MessageBox.Show("Do you want to be X?\n(Click No to be O)",
                "Choose Side", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                player = 'X';
                computer = 'O';
            }
            else
            {
                player = 'O';
                computer = 'X';
            }
        }

        private void ButtonClick(object sender, EventArgs e)
        {
            if (gameOver) return;

            Button b = (Button)sender;

            if (b.Text != "") return;

            b.Text = player.ToString();
            b.Enabled = false;

            if (CheckWinner(player))
            {
                EndGame("You win!");
                return;
            }

            if (IsDraw())
            {
                EndGame("Draw!");
                return;
            }

            ComputerMove();

            if (CheckWinner(computer))
            {
                EndGame("You lose!");
                return;
            }

            if (IsDraw())
            {
                EndGame("Draw!");
            }
        }

        private void ComputerMove()
        {
            var buttons = Controls.OfType<Button>()
                .Where(x => x.Name != "btnRestart" && x.Text == "").ToList();

            if (buttons.Count > 0)
            {
                int idx = rand.Next(buttons.Count);
                buttons[idx].Text = computer.ToString();
                buttons[idx].Enabled = false;
            }
        }

        private bool CheckWinner(char c)
        {
            string s = c.ToString();

            // rows
            if (A1.Text == s && A2.Text == s && A3.Text == s) return true;
            if (B1.Text == s && B2.Text == s && B3.Text == s) return true;
            if (C1.Text == s && C2.Text == s && C3.Text == s) return true;

            // cols
            if (A1.Text == s && B1.Text == s && C1.Text == s) return true;
            if (A2.Text == s && B2.Text == s && C2.Text == s) return true;
            if (A3.Text == s && B3.Text == s && C3.Text == s) return true;

            // diagonals
            if (A1.Text == s && B2.Text == s && C3.Text == s) return true;
            if (A3.Text == s && B2.Text == s && C1.Text == s) return true;

            return false;
        }

        private bool IsDraw()
        {
            return Controls.OfType<Button>()
                .Where(x => x.Name != "btnRestart")
                .All(b => b.Text != "");
        }

        private void EndGame(string message)
        {
            gameOver = true;
            DisableButtons();
            MessageBox.Show(message + "\nPress Enter to play again...");
            ResetGame();
        }

        private void DisableButtons()
        {
            foreach (Control c in Controls)
            {
                if (c is Button b && b.Name != "btnRestart")
                {
                    b.Enabled = false;
                }
            }
        }

        private void ResetGame()
        {
            foreach (Control c in Controls)
            {
                if (c is Button b && b.Name != "btnRestart")
                {
                    b.Enabled = true;
                    b.Text = "";
                }
            }

            gameOver = false;
            AskPlayerChoice();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            ResetGame();
        }
    }
}
