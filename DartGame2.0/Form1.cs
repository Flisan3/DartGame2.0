using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace DartGame2._0
{
    public partial class Form1 : Form
    {
            public Form1()
            {
                InitializeComponent();
                this.KeyDown += Form1_KeyDown;
            }

            //List to store the points where the darts hit
            List<PointF> dart = new List<PointF>();

            //Create variables
            int dartBoardScale = 500;
            int dartBoardX = 400;
            int dartBoardY = 100;
            int drawLoop = 0;
            bool dartBoardColor = true;
            int crosshairX = 300;
            int crosshairY = 350;
            int crosshairXAuto = 10;
            int crosshairYAuto = 0;
            string direction = "horizontal";
            int score = 0;
            int shotcounter = 0;


            private void Form1_Load(object sender, EventArgs e)
            {
                //Refresh the form and set double buffering to reduce flickering
                Refresh();
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                              ControlStyles.UserPaint |
                              ControlStyles.OptimizedDoubleBuffer, true);
                this.UpdateStyles();
            }

            protected override void OnPaint(PaintEventArgs draw)
            {
                //Loop for drawing darboard
                while (drawLoop < 10)
                {
                    if (dartBoardColor == true)
                    {
                        draw.Graphics.FillEllipse(Brushes.Gray, dartBoardX, dartBoardY, dartBoardScale, dartBoardScale);
                        dartBoardColor = false;
                        dartBoardX += 25;
                        dartBoardY += 25;
                        dartBoardScale -= 50;
                        drawLoop++;
                    }

                    else
                    {
                        draw.Graphics.FillEllipse(Brushes.White, dartBoardX, dartBoardY, dartBoardScale, dartBoardScale);
                        dartBoardColor = true;
                        dartBoardX += 25;
                        dartBoardY += 25;
                        dartBoardScale -= 50;
                        drawLoop++;
                    }

                    //Draw the dart hits on the board
                    foreach (PointF point in dart)
                    {
                        draw.Graphics.FillEllipse(Brushes.Red, point.X, point.Y, 10, 10);
                    }
                }

                //Reset the dartboard variables for the next time it is drawn
                dartBoardX = 400;
                dartBoardY = 100;
                dartBoardScale = 500;
                drawLoop = 0;

                //Draw the crosshair
                draw.Graphics.DrawLine(Pens.Red, crosshairX - 10, crosshairY, crosshairX + 10, crosshairY);
                draw.Graphics.DrawLine(Pens.Red, crosshairX, crosshairY - 10, crosshairX, crosshairY + 10);
            }

            private void timer1_Tick_1(object sender, EventArgs e)
            {
                //Move the crosshair and check for boundaries to reverse direction
                if (crosshairX < 300 && direction == "horizontal")
                {
                    crosshairXAuto = 10;
                    crosshairYAuto = 0;
                }
                else if (crosshairX >= 1000 && direction == "horizontal")
                {
                    crosshairXAuto = -10;
                    crosshairYAuto = 0;
                }
                else if (crosshairY < 0 && direction == "vertical")
                {
                    crosshairYAuto = 10;
                    crosshairXAuto = 0;
                }
                else if (crosshairY >= 700 && direction == "vertical")
                {
                    crosshairYAuto = -10;
                    crosshairXAuto = 0;
                }

                crosshairX += crosshairXAuto;
                crosshairY += crosshairYAuto;
                Refresh();
            }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
            {
                //Change direction of crosshair movement on spacebar press
                if (e.KeyCode == Keys.Space && direction == "horizontal")
                {
                    direction = "vertical";
                    crosshairXAuto = 0;
                    crosshairYAuto = 10;
                }

                //On spacebar press while moving vertically, record the dart hit, calculate score, and reset for next shot
                else if (e.KeyCode == Keys.Space && direction == "vertical")
                {
                    dart.Add(new PointF(crosshairX, crosshairY));

                    shotcounter++;

                    direction = "horizontal";
                    crosshairXAuto = 10;
                    crosshairYAuto = 0;
                    double radius = dartBoardScale / 2;
                    double centerX = dartBoardX + (dartBoardScale / 2);
                    double centerY = dartBoardY + (dartBoardScale / 2);
                    double distance = Math.Sqrt(Math.Pow(crosshairX - centerX, 2) + Math.Pow(crosshairY - centerY, 2));

                    if (distance <= radius)
                    {
                        score += 1 + (int)(Math.Max(0, 10 - (distance / (dartBoardScale / 2) * 10)));
                    }
                    crosshairX = 300;
                    crosshairY = 350;

                    if (shotcounter >= 3)
                    {
                        MessageBox.Show("Game Finished! Your score is: " + score);
                        shotcounter = 0;
                        score = 0;
                        dart.Clear();
                    }
                }

                e.SuppressKeyPress = true;
            }

       
    }
}
