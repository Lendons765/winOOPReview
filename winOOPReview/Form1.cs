using conShape;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace winOOPReview
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
           
            CircleGB.Visible = false;
            CirclePictureBox.Visible = false;
            Circletxtbox.Visible = false;
            SquareGb.Visible = false;
            SquarePictureBox.Visible = false;
            SquareTxtBox.Visible = false;
            SquareLabel.Visible = false;
            RectangleGB.Visible = true;
            RectanglePictureBox.Visible = true;
            RectangleTxt.Visible = true;
            RectangleWidth.Visible = true;
            RectangeltxtBox.Visible = true;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            SquareGb.Visible = false;
            SquareLabel.Visible = false;
            SquareTxtBox.Visible = false;
            RectanglePictureBox.Visible = false;
            RectangeltxtBox.Visible = false;
            RectangleWidth.Visible = false;
            SquarePictureBox.Visible = false;
            RectangleGB.Visible = false;
            Circletxtbox.Visible = false;
            CircleLabel.Visible = true;
            CirclePictureBox.Visible = true;
            CircleGB.Visible = true;
            Circletxtbox.Visible= true;



        }

        private void SquareButton1_CheckedChanged(object sender, EventArgs e)
        {
            

            RectanglePictureBox.Visible = false;
            RectangleTxt.Visible = false;
            RectangleWidth.Visible = false;
            RectangleGB.Visible = false;
            CircleGB.Visible = false;
            CirclePictureBox.Visible = false;
            Circletxtbox.Visible = false;
            SquareGb.Visible = true;
            SquarePictureBox.Visible = true;
            SquareTxtBox.Visible = true;
            SquareLabel.Visible = true;


        }

        //private void ComputeButton_Click(object sender, EventArgs e)
        //{
        //    double result = 0;

           
        //     if (CircleButton.Checked) // Circle
        //    {
        //        if (double.TryParse(Circletxtbox.Text, out double radius))
        //        {
        //            Circle circ = new Circle("Circle", "N/A", 0, radius);
        //            result = circ.ComputeArea();
        //            lblResult2.Text = $"Area of Circle: {result:F2}";
        //        }
        //        else
        //            MessageBox.Show("Enter a valid number for radius.");
        //    }
        //    else
        //    {
        //        MessageBox.Show("Please select a shape.");
        //    }
        //}

        private void Squarebtn_Click(object sender, EventArgs e)
        {
            double result = 0;

            if (SquareButton1.Checked) // Square
            {
                if (double.TryParse(SquareTxtBox.Text, out double side))
                {
                    Square sq = new Square("Square", "N/A", 4, side);
                    result = sq.ComputeArea();
                    label.Text = $"Area of Square: {result:F2}";
                }
                else
                {
                    MessageBox.Show("Enter a valid number for side.");
                }
                    
                
            }
        }

        private void RectangleBtn_Click(object sender, EventArgs e)
        {
            double result = 0;

            if (radioButton2.Checked) // Rectangle
            {
                if (double.TryParse(RectangeltxtBox.Text, out double length) &&
                    double.TryParse(RectangleWidth.Text, out double width))
                {
                    conShape.Rectangle rect = new conShape.Rectangle("Rectangle", "N/A", 4, length, width);
                    result = rect.ComputeArea();
                    lblResult1.Text = $"Area of Rectangle: {result:F2}";
                }
                else
                {
                    MessageBox.Show("Enter valid numbers for length and width.");
                }
                    
            }
        }

        private void Circlebtn_Click(object sender, EventArgs e)
        {
            double result = 0;


            if (CircleButton.Checked) // Circle
            {
                if (double.TryParse(Circletxtbox.Text, out double radius))
                {
                    Circle circ = new Circle("Circle", "N/A", 0, radius);
                    result = circ.ComputeArea();
                    lblResult2.Text = $"Area of Circle: {result:F2}";
                }
                else
                    MessageBox.Show("Enter a valid number for radius.");
            }
            else
            {
                MessageBox.Show("Please select a shape.");
            }
        }
    }
}
