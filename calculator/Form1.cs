namespace calculator
{
    public partial class Form1 : Form
    {
        string input = string.Empty;//User input
        string operand1 = string.Empty;//first operand
        string operand2 = string.Empty;//second operand
        string operation;//char for opeartion

        public Form1()
        {
            InitializeComponent();
        }

        private void button_zero_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";
            input += 0;
            this.textDsiplay.Text += input;
        }

        private void button_point_Click(object sender, EventArgs e)
        {
            input += ".";
            this.textDsiplay.Text = input;
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            input = string.Empty;
            operand1 = string.Empty;
            operand2 = string.Empty;
            operation = string.Empty;
            textDsiplay.Text = "";
        }

        private void button_one_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "1";
            this.textDsiplay.Text += input;
        }

        private void button_two_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "2";
            this.textDsiplay.Text += input;
        }

        private void button_three_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "3";
            this.textDsiplay.Text += input;
        }

        private void button_four_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "4";
            this.textDsiplay.Text += input;
        }

        private void button_five_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "5";
            this.textDsiplay.Text += input;
        }

        private void button_six_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "6";
            this.textDsiplay.Text += input;
        }

        private void button_seven_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "7";
            this.textDsiplay.Text += input;
        }

        private void button_eight_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "8";
            this.textDsiplay.Text += input;
        }

        private void button_nine_Click(object sender, EventArgs e)
        {
            this.textDsiplay.Text = "";//New line
            input += "9";
            this.textDsiplay.Text += input;
        }

        private void button_divide_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = "/";
            input = string.Empty;
        }

        private void button_multip_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = "*";
            input = string.Empty;
        }

        private void button_plus_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = "+";
            input = string.Empty;
        }

        private void button_minus_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = "-";
            input = string.Empty;
        }

        private void button_calculate_Click(object sender, EventArgs e)
        {
            operand2 = input;
            double n1 = double.Parse(operand1);
            double n2 = double.Parse(operand2);
            double r = 0.0;
            switch (operation)
            {
                case "*":
                    r = n1 * n2;
                    break;
                case "+":
                    r = n1 + n2;
                    break;
                case "-":
                    r = n1 - n2;
                    break;
                case "/":
                    r = n1 / n2;
                    break;
            }
            string result = r.ToString();
            textDsiplay.Text = result;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
    }
}
