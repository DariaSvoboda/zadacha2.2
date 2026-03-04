namespace zadacha2._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        private bool CheckPasswordDigits(string password)
        {
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                {
                    return true;
                }
            }
            return false;
        }

        private string ShowPasswordStrength(string password)
        {
            bool hasLength = CheckPasswordLength(password);
            bool hasDigits = CheckPasswordDigits(password);

            if (hasLength && hasDigits)
            {
                return "Надёжный";
            }
            else if (hasLength || hasDigits)
            {
                return "Средний";
            }
            else
            {
                return "Слабый";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string password = textBox1.Text;

            if (CheckPasswordLength(password))
            {
                label2.Text = "Длина: соответствует";
                label2.ForeColor = Color.Green;
            }
            else
            {
                label2.Text = "Пароль слишком короткий (минимум 8 символов)";
                label2.ForeColor = Color.Red;
            }

            if (CheckPasswordDigits(password))
            {
                label3.Text = "Цифры: есть";
                label3.ForeColor = Color.Green;
            }
            else
            {
                label3.Text = "В пароле должна быть хотя бы одна цифра";
                label3.ForeColor = Color.Red;
            }

            string strength = ShowPasswordStrength(password);
            label4.Text = $"Надёжность пароля: {strength}";


           
        }
    }
}
