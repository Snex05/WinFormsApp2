namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = textBox1.Lines;
            int[] numbers = new int[data.Length];
            for (int i = 0; i < data.Length; i++) //วนลูปแปลงค่าที่รับมาด้วยตัวเลข
            {
                if (int.TryParse(data[i], out int number))
                {
                    numbers[i] = number;
                }
                else
                {
                    numbers[i] = 0; // Default to 0 กรณีแปลงค่าไม่สำเร็จ
                }
            }
            // คำนวณผลรวม
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++) //วนรอบตามจำนวนสามชิกในอาเรย์
            {
                sum += numbers[i]; //บวกค่าทีละตัวเข้ากับผลรวม เข้าไปในตัวแปร sum
            }
            // คำนวณค่าเฉลี่ย
            //double average = (double)sum / numbers.Length;
            double average = Convert.ToDouble(sum) / numbers.Length;
            // แสดงผลลัพธ์
            lblCount.Text = "จำนวนสมาชิกข้อมูล : " + numbers.Length;
            lblSum.Text = "ผลรวมข้อมูล : " + sum;
            lblAverage.Text = "ค่าเฉลี่ยข้อมูล : " + average;
            lblMax.Text = "ค่าสูงสุด : " + numbers.Max();
            lblMin.Text = "ค่าต่ำสุด : " + numbers.Min();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[,] data = new string[6, 3]
                {
                    {"ณัฐภูมิ", "น็อต" , "หนองคาย"},
                    {"วัชชิระ", "สเน็ค" , "อุดรธานี"},
                    {"ภูริณัฐ", "ที่นนี่" , "อุดรธานี"},
                    {"ทศพล", "อ๊อฟฟี่" , "บึงกาฬ"},
                    {"ขวัญศิริ", "หยกเหยก" , "บึงกาฬ"},
                    {"พงษ์ศธร", "ตี๋ตาตีบ" , "สกลนคร"},
                };
            int row = data.GetLength(0); //จำนวนแถว
            int col = data.GetLength(1); //จำนวนคอลัมน์
            string result = "";
            for (int i = 0; i < row; i++) //วนลูปแถว
            {
                result += "ข้อมูลที่ " + (i + 1) + " : ";
                result += "ชื่อจริง = " + data[i, 0] + ", ";
                result += "ชื่อเล่น = " + data[i, 1] + ", ";
                result += "จังหวัด = " + data[i, 2] + Environment.NewLine;
            }
            textBox2.Text = result;
            MessageBox.Show(result,"ข้อมูลใน Array 2 มิติ");
        }
    }
}
