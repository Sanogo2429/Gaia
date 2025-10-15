using Gaia.Models;
using System;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Windows;
using System.Globalization;

namespace Gaia.ViewModels
{
    public class CapteurViewModel : MainViewModel
    {
        public ObservableCollection<Capteur> Capteurs { get; set; }
        public ObservableCollection<Historique> HistoriqueHumidite { get; set; }
        public ObservableCollection<Historique> HistoriqueLuminosite { get; set; }
        public ObservableCollection<Historique> HistoriqueTemperature { get; set; }

        private SerialPort _serialPort;
        private DateTime _lastUpdateTime;

        public CapteurViewModel()
        {
            Capteurs = new ObservableCollection<Capteur>
            {
                new Capteur { Type = TypeCapteur.CapteurHumidite, Unite = "%", Valeur = 0, DateMesure = DateTime.Now },
                new Capteur { Type = TypeCapteur.CapteurLuminosite, Unite = "Lux", Valeur = 0, DateMesure = DateTime.Now },
                new Capteur { Type = TypeCapteur.CapteurTemperature, Unite = "°C", Valeur = 0, DateMesure = DateTime.Now }
            };

            HistoriqueHumidite = new ObservableCollection<Historique>();
            HistoriqueLuminosite = new ObservableCollection<Historique>();
            HistoriqueTemperature = new ObservableCollection<Historique>();

            _lastUpdateTime = DateTime.Now;

            InitializeSerialPort();
        }

        private void InitializeSerialPort()
        {
            _serialPort = new SerialPort("COM4", 9600);
            _serialPort.DataReceived += SerialDataReceived;

            try
            {
                _serialPort.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur port série : " + ex.Message);
            }
        }

        private void SerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = _serialPort.ReadLine().Trim(); // Exemple: H:450;L:600;T:24.5
                string[] parts = data.Split(';');

                double humidite = 0, lumiere = 0, temperature = 0;

                foreach (var part in parts)
                {
                    Console.WriteLine("Segment reçu : " + part); // Log pour chaque partie

                    if (part.StartsWith("H:"))
                        double.TryParse(part.Substring(2), NumberStyles.Float, CultureInfo.InvariantCulture, out humidite);
                    else if (part.StartsWith("L:"))
                        double.TryParse(part.Substring(2), NumberStyles.Float, CultureInfo.InvariantCulture, out lumiere);
                    else if (part.StartsWith("T:"))
                    {
                        string tempString = part.Substring(2).Replace(',', '.'); // remplace la virgule par un point
                        bool success = double.TryParse(tempString, NumberStyles.Float, CultureInfo.InvariantCulture, out temperature);
                        Console.WriteLine($"Température brute : {tempString}, Conversion réussie : {success}, Valeur : {temperature}");
                    }
                }

                Application.Current.Dispatcher.Invoke(() =>
                {
                    Capteurs[0].Valeur = humidite;
                    Capteurs[0].DateMesure = DateTime.Now;

                    Capteurs[1].Valeur = lumiere;
                    Capteurs[1].DateMesure = DateTime.Now;

                    Capteurs[2].Valeur = temperature;
                    Capteurs[2].DateMesure = DateTime.Now;

                    // Mise à jour historique toutes les 30 secondes
                    if ((DateTime.Now - _lastUpdateTime).TotalSeconds >= 30)
                    {
                        HistoriqueHumidite.Insert(0, new Historique { Valeur = humidite, DateMesure = DateTime.Now });
                        HistoriqueLuminosite.Insert(0, new Historique { Valeur = lumiere, DateMesure = DateTime.Now });
                        HistoriqueTemperature.Insert(0, new Historique { Valeur = temperature, DateMesure = DateTime.Now });

                        if (HistoriqueHumidite.Count > 10) HistoriqueHumidite.RemoveAt(HistoriqueHumidite.Count - 1);
                        if (HistoriqueLuminosite.Count > 10) HistoriqueLuminosite.RemoveAt(HistoriqueLuminosite.Count - 1);
                        if (HistoriqueTemperature.Count > 10) HistoriqueTemperature.RemoveAt(HistoriqueTemperature.Count - 1);

                        _lastUpdateTime = DateTime.Now;
                    }
                });
            }
            catch
            {
                // Ignorer les erreurs
            }
        }

        public void Close()
        {
            if (_serialPort != null && _serialPort.IsOpen)
                _serialPort.Close();
        }
    }

    public class Historique
    {
        public double Valeur { get; set; }
        public DateTime DateMesure { get; set; }
    }
}
