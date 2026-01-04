namespace dz2
{
    public partial class Form1 : Form
    {
        Thread Primethread;
        Thread Finabochithread;

        bool primeRunning = false;
        bool fibRunning = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            if (primeRunning) return;

            primeRunning = true;
            listBox_Prime.Items.Clear();

            Primethread = new Thread(GeneratePrime);
            Primethread.IsBackground = true;
            Primethread.Start();
        }

        private void GeneratePrime()
        {
            int from = 2;
            int to = int.MaxValue;

            if (int.TryParse(TextBox_bottom.Text, out int f))
                from = f;

            if (int.TryParse(TextBox_top.Text, out int t))
                to = t;

            for (int i = from; i <= to && primeRunning; i++)
            {
                if (isPrime(i))
                {
                    AddNumberToList(i);
                    Thread.Sleep(200);
                }
            }
        }

        private bool isPrime(int number)
        {
            if (number < 2) return false;

            for (int i = 2; i * i <= number; i++)
                if (number % i == 0)
                    return false;

            return true;
        }

        private void AddNumberToList(int number)
        {
            if (listBox_Prime.InvokeRequired)
                listBox_Prime.Invoke(new Action<int>(AddNumberToList), number);
            else
                listBox_Prime.Items.Add(number);
        }

        private void btn_Start2_Click(object sender, EventArgs e)
        {
            if (fibRunning) return;

            fibRunning = true;
            listBox_Finabochi.Items.Clear();

            Finabochithread = new Thread(GenerateFinabochi);
            Finabochithread.IsBackground = true;
            Finabochithread.Start();
        }

        

        private void GenerateFinabochi()
        {
            long a = 0;
            long b = 1;

            long lower = 0;
            long upper = long.MaxValue;

            if (long.TryParse(TextBox_bottom.Text, out long l))
                lower = l;

            if (long.TryParse(TextBox_top.Text, out long u))
                upper = u;

            while (fibRunning && a <= upper)
            {
                if (a >= lower)
                    AddFib(a);

                long temp = a + b;
                a = b;
                b = temp;

                Thread.Sleep(300);
            }
        }

        private void AddFib(long number)
        {
            if (listBox_Finabochi.InvokeRequired)
                listBox_Finabochi.Invoke(new Action<long>(AddFib), number);
            else
                listBox_Finabochi.Items.Add(number);
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            primeRunning = false;

        }

        private void btn_Stop2_Click(object sender, EventArgs e)
        {
            fibRunning = false;
        }
    }
}
