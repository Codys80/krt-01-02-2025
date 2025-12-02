using Microsoft.Maui.Controls.Shapes;

namespace TerminsConsoleApp
{
    class Termin
    {
        public string title { get; set; }
        public string desc { get; set; }
        public DateTime date { get; set; }
        public TimeOnly time { get; set; }
        public Termin(string title, string desc, DateTime date, TimeOnly time)
        {
            this.title = title;
            this.desc = desc;
            this.date = date;
            this.time = time;
        }

    }

    public partial class MainPage : ContentPage
    {
        int index = 0;
        List<Termin> termins = new List<Termin>();
        void readTermin()
        {
            String line = "";
            try
            {
                StreamReader sr = new StreamReader("C:/Users/5m/source/repos/TerminsConsoleApp/Resources/data.txt");
                line = sr.ReadLine();

                while (line != null)
                {
                    String[] parts = line.Split(", ");
                    Termin t = new Termin(parts[0], parts[1], DateTime.Parse(parts[2]), TimeOnly.Parse(parts[3]));
                    termins.Add(t);
                    showTermin(termins[0]);
                    line = sr.ReadLine();

                }
                sr.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine("Wystąpił problem: " + e.Message);
            }
            
        }

        void showTermin(Termin termin)
        {
            terminTitle.Text = termin.title;
            terminDesc.Text = termin.desc;
            terminDate.Text = termin.date.ToString("yyyy-MM-dd");
            terminTime.Text = termin.time.ToString("HH:mm");
        }
        private void OnEditClicked(object sender, EventArgs e)
        {
             //CounterBtn.Text = $"Clicked {count} time";
        }
        private void OnNewClicked(object sender, EventArgs e)
        {

            Termin t = new Termin("NOWY "+termins.Count, "Nowe", new DateTime(2025, 12, 01), new TimeOnly(11, 35));
            termins.Add(t);
            
            string filePath = "C:/Users/5m/source/repos/TerminsConsoleApp/Resources/data.txt";
            string content = "";
            termins.ForEach(termin =>
            {
                content += termin.title.ToString() + "," + termin.desc.ToString() + ", " + termin.date.ToString() + ", " + termin.time.ToString() + '\n';
            }
            );

            try
            {
                File.WriteAllText(filePath, content);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd zapisu: {ex.Message}");
            }
        }
        private void OnDeleteClicked(object sender, EventArgs e)
        {
            termins.Remove(termins[index]);
            //termins.TrimExcess();
        }
        private void OnPrevClicked(object sender, EventArgs e)
        {
            if (index == 0)
            {
                index = termins.Count-1;
            }
            else index--;
            showTermin(termins[index]);

        }
        private void OnNextClicked(object sender , EventArgs e)
        {

            if (index >= termins.Count - 1)
            {
                index = 0;
            }
            else index++;
            showTermin(termins[index]);

        }
        public MainPage()
        {
            InitializeComponent();
            readTermin();
            showTermin(termins[index]);
        }

    }

}
