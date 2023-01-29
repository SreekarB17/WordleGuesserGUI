namespace WordleGuesserGUI
{
    public partial class Form1 : Form
    {
        private const int BUTTON_COUNT = 30;
        private int currentButton = 0;
        private int currentRow = 0;
        private int[] buttonColors = new int[BUTTON_COUNT];
        private bool canGoNextRow = false;

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;

            for (int i = 1; i <= BUTTON_COUNT; i++)
            {
                int j = i; // Creates a copy so that the ID for all the delegates is not 30
                GetButtonFromID(i).Click += new EventHandler((x, y) => button_Press(x, y, j));
                GetButtonFromID(i).TextAlign = ContentAlignment.MiddleCenter;
                panel1.Controls.Add(GetButtonFromID(i));
            }

            Resize += new EventHandler(Form1_Resize1);
        }

        private void Form1_Resize1(object? sender, EventArgs e)
        {
            textBox1.Height = Height - 10;
        }

        public static T[] ArraySubset<T>(T[] src, int first, int last)
        {
            T[] ret = new T[last - first];
            Array.Copy(src, first, ret, 0, last - first);
            return ret;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys e)
        {
            if (e == Keys.Back)
            {
                if (currentButton > 0)
                {
                    GetButtonFromID(currentButton).Text = "";
                    if (currentButton-- % 5 == 4 && currentRow > 0)
                    {
                        currentRow--;
                    }
                }
                else
                    GetButtonFromID(currentButton).Text = "";
            }
            else if (Keys.A <= e && e <= Keys.Z || e == Keys.D0 || e == Keys.Space)
            {
                if (currentButton < 5 * currentRow + 5)
                {
                    currentButton++;
                }
                GetButtonFromID(currentButton).Text = e.ToString();
                canGoNextRow = true;

            }
            else if (e == Keys.Enter && canGoNextRow && currentButton > 0 && currentButton % 5 == 0 && currentButton <= 20)
            {
                canGoNextRow = false;
                currentRow++;
                string[] text = new string[currentRow];
                for (int i = 0; i < currentRow; i++)
                {
                    string s = string.Empty;
                    for (int j = 0; j < 5; j++)
                    {
                        var debug = 5 * i + j + 1;
                        s += GetButtonFromID(debug).Text;
                    }
                    text[i] = s;
                }
                var jeff = ArraySubset(buttonColors, 0, currentButton);
                var temp = WordleGuesser.Guesser.Guess(text, jeff);
                string str = string.Empty;
                foreach (var elem in temp)
                {
                    str += elem + Environment.NewLine;
                }
                textBox1.Text = str;
            }
            else if (e == Keys.Escape)
            {
                currentButton = 0;
                currentRow = 0;
                for (int i = 0; i < buttonColors.Length; i++)
                {
                    buttonColors[i] = 0;
                    GetButtonFromID(i + 1).BackColor = Color.Gray;
                    GetButtonFromID(i + 1).Text = string.Empty;
                }
                textBox1.Text = "";
                canGoNextRow = false;
            }

            return true;
        }

        private void button_Press(object? sender, EventArgs e, int id)
        {
            buttonColors[id - 1] = (buttonColors[id - 1] + 1) % 3;
            GetButtonFromID(id).BackColor = GetColorFromID(buttonColors[id - 1]);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private Color GetColorFromID(int ID)
        {
            switch (ID)
            {
                case 0:
                    return Color.Gray;
                case 1:
                    return Color.Yellow;
                case 2:
                    return Color.Green;
                default:
                    return Color.Gray;
            }
        }

        private Button GetButtonFromID(int ID)
        {
            switch (ID)
            {
                case 1:
                    return button1;
                case 2:
                    return button2;
                case 3:
                    return button3;
                case 4:
                    return button4;
                case 5:
                    return button5;
                case 6:
                    return button6;
                case 7:
                    return button7;
                case 8:
                    return button8;
                case 9:
                    return button9;
                case 10:
                    return button10;
                case 11:
                    return button11;
                case 12:
                    return button12;
                case 13:
                    return button13;
                case 14:
                    return button14;
                case 15:
                    return button15;
                case 16:
                    return button16;
                case 17:
                    return button17;
                case 18:
                    return button18;
                case 19:
                    return button19;
                case 20:
                    return button20;
                case 21:
                    return button21;
                case 22:
                    return button22;
                case 23:
                    return button23;
                case 24:
                    return button24;
                case 25:
                    return button25;
                case 26:
                    return button26;
                case 27:
                    return button27;
                case 28:
                    return button28;
                case 29:
                    return button29;
                case 30:
                    return button30;
                default:
                    return button1;
            }
        }

        #region useless
        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click_1(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click_1(object sender, EventArgs e)
        {

        }

        private void button17_Click_1(object sender, EventArgs e)
        {

        }

        private void button18_Click_1(object sender, EventArgs e)
        {

        }

        private void button19_Click_1(object sender, EventArgs e)
        {

        }

        private void button20_Click_1(object sender, EventArgs e)
        {

        }

        private void button21_Click(object sender, EventArgs e)
        {

        }

        private void button22_Click_1(object sender, EventArgs e)
        {

        }

        private void button23_Click_1(object sender, EventArgs e)
        {

        }

        private void button24_Click_1(object sender, EventArgs e)
        {

        }

        private void button25_Click_1(object sender, EventArgs e)
        {

        }

        private void button26_Click_1(object sender, EventArgs e)
        {

        }

        private void button27_Click_1(object sender, EventArgs e)
        {

        }

        private void button28_Click_1(object sender, EventArgs e)
        {

        }

        private void button29_Click_1(object sender, EventArgs e)
        {

        }

        private void button30_Click_1(object sender, EventArgs e)
        {

        }
        #endregion
    }
}