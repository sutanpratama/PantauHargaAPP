using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace HargaEmasPegadaian
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient http = new HttpClient();

        public MainWindow()
        {
            InitializeComponent();

            AmbilSemuaHarga();

            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(30);
            timer.Tick += async (sender, e) => await AmbilSemuaHarga();
            timer.Start();
        }

        private async Task AmbilSemuaHarga()
        {
            await AmbilHargaEmas();
            await AmbilHargaBitcoin();
        }

        private async Task AmbilHargaEmas()
        {
            try
            {
                string url = "https://sahabat.pegadaian.co.id/gold/prices/savings";
                string json = await http.GetStringAsync(url);

                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement data = doc.RootElement.GetProperty("data");

                string hargaBeli = data.GetProperty("hargaBeli").GetString() ?? "-";
                string hargaJual = data.GetProperty("hargaJual").GetString() ?? "-";
                string tanggal = data.GetProperty("tglBerlaku").GetString() ?? "-";

                EmasJualText.Text = FormatRupiah(hargaJual);
                EmasBeliText.Text = FormatRupiah(hargaBeli);
                EmasKetText.Text = tanggal;
            }
            catch
            {
                EmasKetText.Text = "Error";
            }
        }

        private async Task AmbilHargaBitcoin()
        {
            try
            {
                string url = "https://indodax.com/api/btc_idr/ticker";
                string json = await http.GetStringAsync(url);

                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement ticker = doc.RootElement.GetProperty("ticker");

                string hargaBeli = ticker.GetProperty("buy").GetString() ?? "-";
                string hargaJual = ticker.GetProperty("sell").GetString() ?? "-";
                string last = ticker.GetProperty("last").GetString() ?? "-";

                BtcJualText.Text = FormatRupiah(hargaJual);
                BtcBeliText.Text = FormatRupiah(hargaBeli);
                BtcKetText.Text = "Last: " + FormatRupiah(last);
            }
            catch
            {
                BtcKetText.Text = "Error";
            }
        }

        private string FormatRupiah(string angka)
        {
            if (decimal.TryParse(angka, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal nilai))
            {
                return "Rp " + nilai.ToString("N0", new CultureInfo("id-ID"));
            }

            return angka;
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await AmbilSemuaHarga();
        }
    }
}