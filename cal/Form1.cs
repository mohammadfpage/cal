namespace cal
{
    public partial class Form1 : Form
    {

        bool plus = false, mines = false, equals = false, division = false, percent = false, multiplication = false;

        double result1, result2;

        public Form1()
        {

            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // دیده شدن دکمه های عدد در تکست باکس
        private void Numbers(object sender, EventArgs e)
        {
            if (textBox1.Text != "0")
            {
                textBox1.Text += ((Button)sender).Text;
            }

            else
            {
                textBox1.Text = ((Button)sender).Text;
            }
        }

        // .
        private void button24_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                textBox1.Text += ".";
            }
        }
        // plus
        private void button12_Click(object sender, EventArgs e)
        {
            result1 = Convert.ToDouble(textBox1.Text);

            textBox1.Text = "";

            plus = true;
        }
        // =
        private void button23_Click(object sender, EventArgs e)
        {

            result2 = Convert.ToDouble(textBox1.Text);

            if (plus)
            {
                double result_plus = result1 + result2;

                textBox1.Text = result_plus.ToString();

                plus = false;
            }

            else if (mines)
            {
                double mines_Result = result1 - result2;
                textBox1.Text = mines_Result.ToString();
                mines = false;
            }

            else if (multiplication)
            {
                double multiplication_Result = result1 * result2;
                textBox1.Text = multiplication_Result.ToString();
                multiplication = false;
            }
            else if (division)
            {
                double division_Result = result1 / result2;
                textBox1.Text = division.ToString();
                division = false;
            }
        }

        // mines
        private void button7_Click(object sender, EventArgs e)
        {
            result1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "";
            mines = true;
        }

        //multiplication
        private void button2_Click_1(object sender, EventArgs e)
        {
            result1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "";
            multiplication = true;
        }
        // division
        private void button22_Click(object sender, EventArgs e)
        {
            result1 = double.Parse(textBox1.Text);

            textBox1.Text = "";
            division = true;
        }
        // percent
        private void button1_Click(object sender, EventArgs e)
        {
            result1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "";
            percent = true;
        }

        // c
        private void button11_Click(object sender, EventArgs e)
        {

            result1 = 0;
            result2 = 0;
            textBox1.Text = "";
            plus = false;
            mines = false;
            equals = false;
            division = false;
            percent = false;
            multiplication = false;
        }
        // CE
        private void button6_Click(object sender, EventArgs e)
        {
            result1 = 0;
            result2 = 0;
            textBox1.Clear();
            plus = false;
            mines = false;
            equals = false;
            division = false;
            percent = false;
            multiplication = false;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != "0")
                {
                    textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1);
                }
            }
            catch
            {

            }

        }
        // لیبل برای نمایش عملیات 
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
