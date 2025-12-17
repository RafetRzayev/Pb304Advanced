using CommonInterfaces;

namespace CommonInterfacesPractise
{
    public partial class Form1 : Form
    {
        private Car[] cars = new Car[6];

        public Form1()
        {
            InitializeComponent();
            comboBox1.Items.Add(CarComparer.SortBy.Name);
            comboBox1.Items.Add(CarComparer.SortBy.Year);
            comboBox1.Items.Add(CarComparer.SortBy.Id);

            cars =
            [
                new Car { Id = 1, Name = "Car A", Year = 2020 },
                new Car { Id = 2, Name = "Car B", Year = 2018 },
                new Car { Id = 3, Name = "Car C", Year = 2021 },
                new Car { Id = 4, Name = "Car D", Year = 2019 },
                new Car { Id = 5, Name = "Car E", Year = 2022 },
                new Car { Id = 6, Name = "Car F", Year = 2021 },
            ];
            listView1.View = View.Details;

            FillListView();
        }

        private void FillListView()
        {
            listView1.Items.Clear();
            foreach (var car in cars)
            {
                ListViewItem item = new ListViewItem(car.Name);
                item.SubItems.Add(car.Id.ToString());
                item.SubItems.Add(car.ToString());
                listView1.Items.Add(item);
            }

            foreach (ColumnHeader item in listView1.Columns)
            {
                item.Width = -2;
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Array.Sort(cars);
            FillListView();
        }

        private void AyCamahatAdamDoyuller(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Array.Sort(cars);
            FillListView();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarComparer carComparer = new CarComparer((CarComparer.SortBy)comboBox1.SelectedItem);
            Array.Sort(cars, carComparer);
            FillListView();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
