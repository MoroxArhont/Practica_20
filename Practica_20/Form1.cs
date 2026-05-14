using System;
using System.Drawing;
using System.Windows.Forms;

namespace Practica_20
{
    public partial class Form1 : Form
    {
        Rectangle Rect1;
        Rectangle Circle;
        Rectangle Square;

        bool RectangleClicked = false;
        bool CircleClicked = false;
        bool SquareClicked = false;

        int RectangleX = 0, RectangleY = 0;
        int CircleX = 0, CircleY = 0;
        int SquareX = 0, SquareY = 0;

        int X, Y, dX, dY;
        int LastClicked = 0;
        int ActiveShape = 0;

        public Form1()
        {
            InitializeComponent();

            Rect1 = new Rectangle(10, 10, 200, 100);
            Circle = new Rectangle(220, 10, 150, 150);
            Square = new Rectangle(380, 10, 150, 150);

            pBFigur.Paint += new PaintEventHandler(pBFigur_Paint);
            pBFigur.MouseDown += new MouseEventHandler(pBFigur_MouseDown);
            pBFigur.MouseMove += new MouseEventHandler(pBFigur_MouseMove);
            pBFigur.MouseUp += new MouseEventHandler(pBFigur_MouseUp);
        }

        private void pBFigur_Paint(object sender, PaintEventArgs e)
        {
            if (ActiveShape != 1) e.Graphics.FillRectangle(Brushes.Yellow, Rect1);
            if (ActiveShape != 2) e.Graphics.FillEllipse(Brushes.Red, Circle);
            if (ActiveShape != 3) e.Graphics.FillRectangle(Brushes.Blue, Square);

            if (ActiveShape == 1) e.Graphics.FillRectangle(Brushes.Yellow, Rect1);
            if (ActiveShape == 2) e.Graphics.FillEllipse(Brushes.Red, Circle);
            if (ActiveShape == 3) e.Graphics.FillRectangle(Brushes.Blue, Square);
        }

        private void pBFigur_MouseDown(object sender, MouseEventArgs e)
        {
            ActiveShape = 0;

            if ((e.X >= Rect1.X) && (e.X <= Rect1.X + Rect1.Width) &&
                (e.Y >= Rect1.Y) && (e.Y <= Rect1.Y + Rect1.Height))
            {
                RectangleClicked = true;
                RectangleX = e.X - Rect1.X;
                RectangleY = e.Y - Rect1.Y;
                LastClicked = 1;
                ActiveShape = 1;
                pBFigur.Invalidate();
            }

            if ((e.X >= Circle.X) && (e.X <= Circle.X + Circle.Width) &&
                (e.Y >= Circle.Y) && (e.Y <= Circle.Y + Circle.Height))
            {
                CircleClicked = true;
                CircleX = e.X - Circle.X;
                CircleY = e.Y - Circle.Y;
                LastClicked = 2;
                ActiveShape = 2;
                pBFigur.Invalidate();
            }

            if ((e.X >= Square.X) && (e.X <= Square.X + Square.Width) &&
                (e.Y >= Square.Y) && (e.Y <= Square.Y + Square.Height))
            {
                SquareClicked = true;
                SquareX = e.X - Square.X;
                SquareY = e.Y - Square.Y;
                LastClicked = 3;
                ActiveShape = 3;
                pBFigur.Invalidate();
            }
        }

        private void pBFigur_MouseMove(object sender, MouseEventArgs e)
        {
            if (RectangleClicked)
            {
                Rect1.X = e.X - RectangleX;
                Rect1.Y = e.Y - RectangleY;
            }

            if (CircleClicked)
            {
                Circle.X = e.X - CircleX;
                Circle.Y = e.Y - CircleY;
            }

            if (SquareClicked)
            {
                Square.X = e.X - SquareX;
                Square.Y = e.Y - SquareY;
            }

            pBFigur.Invalidate();

            if ((lblVid.Location.X >= Rect1.X && lblVid.Location.X <= Rect1.X + Rect1.Width) ||
                (lblVid.Location.X + lblVid.Width >= Rect1.X && lblVid.Location.X + lblVid.Width <= Rect1.X + Rect1.Width))
            {
                if ((lblVid.Location.Y >= Rect1.Y && lblVid.Location.Y <= Rect1.Y + Rect1.Height) ||
                    (lblVid.Location.Y + lblVid.Height >= Rect1.Y && lblVid.Location.Y + lblVid.Height <= Rect1.Y + Rect1.Height))
                {
                    lblInfo.Text = "Желтый прямоугольник";
                }
            }

            if ((lblVid.Location.X >= Circle.X && lblVid.Location.X <= Circle.X + Circle.Width) ||
                (lblVid.Location.X + lblVid.Width >= Circle.X && lblVid.Location.X + lblVid.Width <= Circle.X + Circle.Width))
            {
                if ((lblVid.Location.Y >= Circle.Y && lblVid.Location.Y <= Circle.Y + Circle.Height) ||
                    (lblVid.Location.Y + lblVid.Height >= Circle.Y && lblVid.Location.Y + lblVid.Height <= Circle.Y + Circle.Height))
                {
                    lblInfo.Text = "Красный круг";
                }
            }

            if ((lblVid.Location.X >= Square.X && lblVid.Location.X <= Square.X + Square.Width) ||
                (lblVid.Location.X + lblVid.Width >= Square.X && lblVid.Location.X + lblVid.Width <= Square.X + Square.Width))
            {
                if ((lblVid.Location.Y >= Square.Y && lblVid.Location.Y <= Square.Y + Square.Height) ||
                    (lblVid.Location.Y + lblVid.Height >= Square.Y && lblVid.Location.Y + lblVid.Height <= Square.Y + Square.Height))
                {
                    lblInfo.Text = "Синий квадрат";
                }
            }
        }

        private void pBFigur_MouseUp(object sender, MouseEventArgs e)
        {
            if (LastClicked == 2)
            {
                if ((lblForma.Location.X >= Circle.X && lblForma.Location.X <= Circle.X + Circle.Width) ||
                    (lblForma.Location.X + lblForma.Width >= Circle.X && lblForma.Location.X + lblForma.Width <= Circle.X + Circle.Width))
                {
                    if ((lblForma.Location.Y >= Circle.Y && lblForma.Location.Y <= Circle.Y + Circle.Height) ||
                        (lblForma.Location.Y + lblForma.Height >= Circle.Y && lblForma.Location.Y + lblForma.Height <= Circle.Y + Circle.Height))
                    {
                        X = Circle.X;
                        Y = Circle.Y;
                        dX = CircleX;
                        dY = CircleY;

                        Circle.X = Square.X;
                        Circle.Y = Square.Y;
                        CircleX = SquareX;
                        CircleY = SquareY;

                        Square.X = X;
                        Square.Y = Y;
                        SquareX = dX;
                        SquareY = dY;

                        pBFigur.Invalidate();
                    }
                }

            }

            if (LastClicked == 3)
            {
                if ((lblForma.Location.X >= Square.X && lblForma.Location.X <= Square.X + Square.Width) ||
                    (lblForma.Location.X + lblForma.Width >= Square.X && lblForma.Location.X + lblForma.Width <= Square.X + Square.Width))
                {
                    if ((lblForma.Location.Y >= Square.Y && lblForma.Location.Y <= Square.Y + Square.Height) ||
                        (lblForma.Location.Y + lblForma.Height >= Square.Y && lblForma.Location.Y + lblForma.Height <= Square.Y + Square.Height))
                    {
                        X = Square.X;
                        Y = Square.Y;
                        dX = SquareX;
                        dY = SquareY;

                        Square.X = Circle.X;
                        Square.Y = Circle.Y;
                        SquareX = CircleX;
                        SquareY = CircleY;

                        Circle.X = X;
                        Circle.Y = Y;
                        CircleX = dX;
                        CircleY = dY;

                        pBFigur.Invalidate();
                    }
                }
            }
            if (LastClicked == 1)
            {
                if ((lblForma.Location.X >= Rect1.X && lblForma.Location.X <= Rect1.X + Rect1.Width) ||
                    (lblForma.Location.X + lblForma.Width >= Rect1.X && lblForma.Location.X + lblForma.Width <= Rect1.X + Rect1.Width))
                {
                    if ((lblForma.Location.Y >= Rect1.Y && lblForma.Location.Y <= Rect1.Y + Rect1.Height) ||
                        (lblForma.Location.Y + lblForma.Height >= Rect1.Y && lblForma.Location.Y + lblForma.Height <= Rect1.Y + Rect1.Height))
                    {
                        X = Rect1.X;
                        Y = Rect1.Y;
                        dX = RectangleX;
                        dY = RectangleY;

                        Rect1.X = Circle.X;
                        Rect1.Y = Circle.Y;
                        RectangleX = CircleX;
                        RectangleY = CircleY;

                        Circle.X = X;
                        Circle.Y = Y;
                        CircleX = dX;
                        CircleY = dY;

                        pBFigur.Invalidate();
                    }
                }
            }
            RectangleClicked = false;
            CircleClicked = false;
            SquareClicked = false;
            LastClicked = 0;
        }
    }
}