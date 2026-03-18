namespace minut
{
    public partial class Form1 : Form
    {
        int all_seconds = 0;
        int all_seconds_stoper = 0;

        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 1000;
            timer2.Interval = 1000;
        }


        //minutnik
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (all_seconds > 0)
            {
                all_seconds++;

            }


        }

        private void button_start_Click(object sender, EventArgs e)
        {
            if (int.TryParse(minutes.Text, out int minutees))
            {
                if (int.TryParse(sekundes.Text, out int sekundees))
                {
                    all_seconds = minutees * 60 + sekundees;
                    liczbes.Text = TimeSpan.FromSeconds(all_seconds).ToString(@"mm\:ss");
                }
                else
                {
                    MessageBox.Show("Nieprawid³owa liczba");
                }
            }
            else
            {
                MessageBox.Show("Niepoprawna liczba");
                return;
            }
        }

        private void button_stop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

















        //stoper
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (all_seconds > 0)
            {
                all_seconds--;
                liczbes.Text = TimeSpan.FromSeconds(all_seconds).ToString(@"mm\:ss");
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("");

            }
        }


    }
}
