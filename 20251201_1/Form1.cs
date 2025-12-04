 //실습. 변수 및 캐스팅

namespace _20251201_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            byte studentCount = 30;
            short celcius = -5;
            int eatCount = 4;
            float length = 15.4f;
            double d_num = -0.123113;
            decimal de_num = 5.32144m;

            textBox1.Text += studentCount.GetType() + " studentCount: " + studentCount.ToString();
            textBox1.Text += "\r\n";
            textBox1.Text += celcius.GetType() + " celcius: " + celcius.ToString();
            textBox1.Text += "\r\n";
            textBox1.Text += eatCount.GetType() + " eatCount: " + eatCount.ToString();
            textBox1.Text += "\r\n";
            textBox1.Text += length.GetType() + " length: " + length.ToString();
            textBox1.Text += "\r\n";
            textBox1.Text += d_num.GetType() + " d_num: " + d_num.ToString();
            textBox1.Text += "\r\n";
            textBox1.Text += de_num.GetType() + " de_num: " + de_num.ToString();


        }
    }
}
