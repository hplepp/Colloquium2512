namespace Colloquium
{
    public partial class Main : Form
    {
        private int parkedCarsCount = 0;
        private int totalRevenue = 0;

        public Main()
        {
            InitializeComponent();
        }
        private void UpdateCarsCount()
        {
            labelCarsCount.Text = $"На стоянке: {parkedCarsCount}";
        }
        private void ClearEnterFields()
        {
            textBoxCarNum.Clear();
            textBoxEnterH.Clear();
            textBoxEnterM.Clear();
        }
        private void AddCar()
        {
            string carNumber = textBoxCarNum.Text;

            int entryHours = int.Parse(textBoxEnterH.Text);
            int entryMinutes = int.Parse(textBoxEnterM.Text);

            listBoxCars.Items.Add($"{carNumber} — въезд {entryHours:00}:{entryMinutes:00}");

            parkedCarsCount++;
            UpdateCarsCount();
            ClearEnterFields();
        }

        private void RegisterExit()
        {
            string carNumber = textBoxCarNum.Text;

            for (int i = 0; i < listBoxCars.Items.Count; i++)
            {
                string listItem = (string)listBoxCars.Items[i];

                if (!listItem.StartsWith(carNumber + " —"))
                {
                    continue;
                }

                if (listItem.Contains("выезд"))
                {
                    MessageBox.Show("Эта машина уже уехала.");
                    return;
                }

                int exitHours = int.Parse(textBoxExitH.Text);
                int exitMinutes = int.Parse(textBoxExitM.Text);

                string entryTime = listItem.Split(' ')[3];
                int entryHours = int.Parse(entryTime.Split(':')[0]);
                int entryMinutes = int.Parse(entryTime.Split(':')[1]);

                int entryTotalMinutes = entryHours * 60 + entryMinutes;
                int exitTotalMinutes = exitHours * 60 + exitMinutes;
                int parkingMinutes = exitTotalMinutes - entryTotalMinutes;

                int paidHours = (int)Math.Ceiling(parkingMinutes / 60.0);
                int price = paidHours * 100;

                listBoxCars.Items[i] =
                    $"{carNumber} — въезд {entryHours:00}:{entryMinutes:00}, " +
                    $"выезд {exitHours:00}:{exitMinutes:00} — {price} ₽";

                totalRevenue += price;
                labelProfit.Text = $"Выручка: {totalRevenue} ₽";

                parkedCarsCount--;
                UpdateCarsCount();

                textBoxCarNum.Clear();
                textBoxExitH.Clear();
                textBoxExitM.Clear();
                return;
            }

            MessageBox.Show("Машина с таким номером не найдена.");
        }

        private void buttonExit_Click(object? sender, EventArgs e)
        {
            RegisterExit();
        }

        private void textBox4_TextChanged(object? sender, EventArgs e)
        {
        }

        private void textBox5_TextChanged(object? sender, EventArgs e)
        {
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            AddCar();
        }
    }
}
