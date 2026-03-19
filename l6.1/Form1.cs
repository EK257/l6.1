namespace l6._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Book b1 = new Book() { title = "Мастер и Маргарита", author = "Михаил Булгаков", year = 1967 };
            label1.Text = b1.DisplayInfo();
            label1.Text += "\n" + b1.title;
            label1.Text += "\n" + b1.author;
            label1.Text += "\n" + b1.year;
        }
    }
}
