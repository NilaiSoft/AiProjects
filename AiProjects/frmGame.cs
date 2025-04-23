using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects {
    public partial class frmGame : Form {

        private int gridSize = 3; // اندازه پازل (3x3)
        private int pieceSize = 100; // اندازه هر قطعه (1 سانتی‌متر = 100 پیکسل)
        private Button[,] puzzlePieces;
        private Point emptySpot;

        public frmGame() {
            InitializeComponent();
            InitializePuzzle();
        }

        private void InitializePuzzle() {
            puzzlePieces = new Button[gridSize, gridSize];
            emptySpot = new Point(gridSize - 1, gridSize - 1); // جای خالی در انتها

            int count = 1;
            for (int i = 0; i < gridSize; i++) {
                for (int j = 0; j < gridSize; j++) {
                    if (i == gridSize - 1 && j == gridSize - 1) break; // آخرین خانه خالی

                    Button btn = new Button {
                        Size = new Size(pieceSize, pieceSize),
                        Location = new Point(j * pieceSize, i * pieceSize),
                        Text = count.ToString(), // شماره قطعه
                        Font = new Font("Arial", 16, FontStyle.Bold),
                        BackColor = Color.LightBlue,
                    };
                    btn.Click += Piece_Click;
                    puzzlePieces[i, j] = btn;
                    Controls.Add(btn);

                    count++;
                }
            }
        }

        private void Piece_Click(object sender, EventArgs e) {
            Button clickedPiece = sender as Button;
            if (clickedPiece == null) return;

            Point piecePosition = GetPiecePosition(clickedPiece);
            if (IsAdjacentToEmptySpot(piecePosition)) {
                // جابجایی قطعه با جای خالی
                SwapWithEmptySpot(clickedPiece, piecePosition);
            }
        }

        private Point GetPiecePosition(Button piece) {
            for (int i = 0; i < gridSize; i++) {
                for (int j = 0; j < gridSize; j++) {
                    if (puzzlePieces[i, j] == piece)
                        return new Point(j, i);
                }
            }
            return Point.Empty;
        }

        private bool IsAdjacentToEmptySpot(Point piecePosition) {
            return (Math.Abs(piecePosition.X - emptySpot.X) == 1 && piecePosition.Y == emptySpot.Y) ||
                   (Math.Abs(piecePosition.Y - emptySpot.Y) == 1 && piecePosition.X == emptySpot.X);
        }

        private void SwapWithEmptySpot(Button piece, Point piecePosition) {
            // جای جدید دکمه
            piece.Location = new Point(emptySpot.X * pieceSize, emptySpot.Y * pieceSize);

            // به‌روزرسانی جای خالی
            puzzlePieces[emptySpot.Y, emptySpot.X] = piece;
            puzzlePieces[piecePosition.Y, piecePosition.X] = null;
            emptySpot = piecePosition;
        }
    }
}
