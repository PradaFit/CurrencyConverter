using System;
using System.Drawing;
using System.Windows.Forms;
using DiscordRPC;

namespace _2024_Currency_Converter
{
    public partial class CurrencyConverter : Form
    {
        private DiscordRpcClient? client;
        private Point lastPoint;

        // Exchange rates as of 4-7-2024 (source: oanda.com)
        private readonly decimal Nigerian_Naira = 1294.63m;
        private readonly decimal US_Dollars = 1m;
        private readonly decimal Kenyan_Shilling = 129.81m;
        private readonly decimal Euro = 0.92288m;
        private readonly decimal BritishPound = 0.79132m;
        private readonly decimal IndianRupee = 83.3132m;
        private readonly decimal JapaneseYen = 151.643m;
        private readonly decimal AustralianDollar = 1.52015m;
        private readonly decimal CanadianDollar = 1.3592m;
        private readonly decimal SwissFranc = 0.90236m;
        private readonly decimal ChineseYuan = 7.23542m;
        private readonly decimal Philippine_Peso = 56.6046m;
        private readonly decimal Mexican_Peso = 16.4565m;
        private readonly decimal Bitcoin = 0.00001m;
        private readonly decimal Ethereum = 0.0003m;
        private readonly decimal Bangladeshi_Taka = 110.955m;
        private readonly decimal Korean_Won = 1351.91m;
        private readonly decimal Iraqi_Dinar = 1312m;
        private readonly decimal Arab_Emirates = 3.67315m;
        private readonly decimal Armenian_Dram = 402.359m;
        private readonly decimal Russian_Rouble = 91.7776m;

        public CurrencyConverter()
        {
            InitializeComponent();
            InitializeDiscordRpc();
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void InitializeDiscordRpc()
        {
            client = new DiscordRpcClient("YOUR_CLIENT_ID");
            client.Initialize();
            client.SetPresence(new RichPresence()
            {
                Details = "Converting currency",
                State = "Using 2024 Currency Converter",
                Assets = new Assets
                {
                    LargeImageKey = "image_key",
                    LargeImageText = "2024 Currency Converter"
                }
            });
        }

        public void UpdatePresence()
        {
            var discordPresence = new RichPresence()
            {
                State = "Doing Business",
                Details = "Converting Currency",
                Timestamps = new Timestamps()
                {
                    Start = DateTime.UtcNow.AddMinutes(-5)
                },
                Assets = new Assets()
                {
                    LargeImageKey = "numbani",
                    LargeImageText = "Numbani",
                    SmallImageKey = "rogue",
                    SmallImageText = "Rogue - Level 100"
                },
                Party = new Party()
                {
                    ID = "ae488379-351d-4a4f-ad32-2b9b01c91657",
                    Size = 1,
                    Max = 99
                }
            };
            client?.SetPresence(discordPresence);
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            client?.Dispose();
        }

        private void CurrencyConverter_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void CurrencyConverter_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMain.Text, out decimal usdAmount))
            {
                MessageBox.Show("Please enter a valid number.");
                return;
            }

            string? selectedCurrency = cmbCurrency.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedCurrency) || selectedCurrency == "Choose One...")
            {
                MessageBox.Show("Please select a currency.");
                return;
            }

            decimal exchangeRate = 0;
            switch (selectedCurrency)
            {
                case "USA":
                    exchangeRate = US_Dollars;
                    break;
                case "Nigeria":
                    exchangeRate = Nigerian_Naira;
                    break;
                case "Kenya":
                    exchangeRate = Kenyan_Shilling;
                    break;
                case "Euro Zone":
                    exchangeRate = Euro;
                    break;
                case "United Kingdom":
                    exchangeRate = BritishPound;
                    break;
                case "India":
                    exchangeRate = IndianRupee;
                    break;
                case "Japan":
                    exchangeRate = JapaneseYen;
                    break;
                case "Australia":
                    exchangeRate = AustralianDollar;
                    break;
                case "Canada":
                    exchangeRate = CanadianDollar;
                    break;
                case "Switzerland":
                    exchangeRate = SwissFranc;
                    break;
                case "China":
                    exchangeRate = ChineseYuan;
                    break;
                case "Philippines":
                    exchangeRate = Philippine_Peso;
                    break;
                case "Mexico":
                    exchangeRate = Mexican_Peso;
                    break;
                case "Bitcoin":
                    exchangeRate = Bitcoin;
                    break;
                case "Ethereum":
                    exchangeRate = Ethereum;
                    break;
                case "Bangladesh":
                    exchangeRate = Bangladeshi_Taka;
                    break;
                case "South Korea":
                    exchangeRate = Korean_Won;
                    break;
                case "Iraq":
                    exchangeRate = Iraqi_Dinar;
                    break;
                case "United Arab Emirates":
                    exchangeRate = Arab_Emirates;
                    break;
                case "Armenia":
                    exchangeRate = Armenian_Dram;
                    break;
                case "Russia":
                    exchangeRate = Russian_Rouble;
                    break;
            }

            if (exchangeRate == 0)
            {
                MessageBox.Show("Invalid currency selection.");
                return;
            }

            decimal convertedAmount = usdAmount * exchangeRate;
            txtConvert.Text = convertedAmount.ToString("N2");
        }

        private void CurrencyConverter_Load(object sender, EventArgs e)
        {
            cmbCurrency.Items.Add("USA");
            cmbCurrency.Items.Add("Nigeria");
            cmbCurrency.Items.Add("Kenya");
            cmbCurrency.Items.Add("Euro Zone");
            cmbCurrency.Items.Add("United Kingdom");
            cmbCurrency.Items.Add("India");
            cmbCurrency.Items.Add("Japan");
            cmbCurrency.Items.Add("Australia");
            cmbCurrency.Items.Add("Canada");
            cmbCurrency.Items.Add("Switzerland");
            cmbCurrency.Items.Add("China");
            cmbCurrency.Items.Add("Philippines");
            cmbCurrency.Items.Add("Mexico");
            cmbCurrency.Items.Add("Bitcoin");
            cmbCurrency.Items.Add("Ethereum");
            cmbCurrency.Items.Add("Bangladesh");
            cmbCurrency.Items.Add("South Korea");
            cmbCurrency.Items.Add("Iraq");
            cmbCurrency.Items.Add("United Arab Emirates");
            cmbCurrency.Items.Add("Armenia");
            cmbCurrency.Items.Add("Russia");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMain.Text = "";
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            txtMain.Text = "";
            txtConvert.Text = "";
        }

        private void btnGithub_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://github.com/PradaFit",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open link: " + ex.Message);
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClearBottom_Click(object sender, EventArgs e)
        {
            txtConvert.Text = "";
        }
    }
}