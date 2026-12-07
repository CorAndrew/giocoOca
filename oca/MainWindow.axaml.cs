using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using GiocoOca;

namespace oca
{
    public partial class MainWindow : Window
    {
        private const int Righe = 7;
        private const int Colonne = 9;

        private Tabellone tabellone;
        private List<string> logMosse;
        private List<TextBlock> etichetteCaselle;
        private bool partitaTerminata;

        public MainWindow()
        {
            InitializeComponent();
            CostruisciGriglia();
            AvviaNuovaPartita();
        }

        private void CostruisciGriglia()
        {
            GrigliaTabellone.Children.Clear();
            GrigliaTabellone.RowDefinitions.Clear();
            GrigliaTabellone.ColumnDefinitions.Clear();
            etichetteCaselle = new List<TextBlock>();

            for (int r = 0; r < Righe; r++)
            {
                RowDefinition rd = new RowDefinition();
                rd.Height = GridLength.Auto;
                GrigliaTabellone.RowDefinitions.Add(rd);
            }

            for (int c = 0; c < Colonne; c++)
            {
                ColumnDefinition cd = new ColumnDefinition();
                cd.Width = GridLength.Auto;
                GrigliaTabellone.ColumnDefinitions.Add(cd);
            }

            int numeroCasella = 1;
            for (int r = 0; r < Righe; r++)
            {
                for (int c = 0; c < Colonne; c++)
                {
                    Border riquadro = new Border();
                    riquadro.Width = 78;
                    riquadro.Height = 66;
                    riquadro.Margin = new Thickness(3);
                    riquadro.Padding = new Thickness(4);
                    riquadro.BorderBrush = Brushes.DimGray;
                    riquadro.BorderThickness = new Thickness(1);
                    riquadro.CornerRadius = new CornerRadius(4);
                    riquadro.Background = ColoreSfondoCasella(numeroCasella);

                    TextBlock tb = new TextBlock();
                    tb.Text = TestoCasella(numeroCasella);
                    tb.TextWrapping = TextWrapping.Wrap;
                    tb.FontSize = 11;
                    tb.HorizontalAlignment = HorizontalAlignment.Center;
                    tb.VerticalAlignment = VerticalAlignment.Center;
                    tb.TextAlignment = TextAlignment.Center;

                    riquadro.Child = tb;
                    Grid.SetRow(riquadro, r);
                    Grid.SetColumn(riquadro, c);

                    GrigliaTabellone.Children.Add(riquadro);
                    etichetteCaselle.Add(tb);

                    numeroCasella = numeroCasella + 1;
                }
            }
        }

        private IBrush ColoreSfondoCasella(int numero)
        {
            if (numero == 63)
            {
                return Brushes.Gold;
            }
            if (numero == 5 || numero == 9 || numero == 18 || numero == 27 || numero == 36 || numero == 45 || numero == 54)
            {
                return Brushes.LightSkyBlue;
            }
            if (numero == 6)
            {
                return Brushes.LightGreen;
            }
            if (numero == 19)
            {
                return Brushes.PeachPuff;
            }
            if (numero == 31)
            {
                return Brushes.LightCoral;
            }
            if (numero == 42)
            {
                return Brushes.Plum;
            }
            if (numero == 58)
            {
                return Brushes.Gainsboro;
            }
            return Brushes.White;
        }

        private string SiglaSpeciale(int numero)
        {
            if (numero == 63)
            {
                return "FINE";
            }
            if (numero == 5 || numero == 9 || numero == 18 || numero == 27 || numero == 36 || numero == 45 || numero == 54)
            {
                return "OCA";
            }
            if (numero == 6)
            {
                return "PONTE";
            }
            if (numero == 19)
            {
                return "CASA";
            }
            if (numero == 31)
            {
                return "PRIGIONE";
            }
            if (numero == 42)
            {
                return "LABIRINTO";
            }
            if (numero == 58)
            {
                return "SCHELETRO";
            }
            return "";
        }

        private string TestoCasella(int numero)
        {
            string sigla = SiglaSpeciale(numero);
            string pedine = "";

            if (tabellone != null)
            {
                int casellaG1 = tabellone.pos1 + 1;
                int casellaG2 = tabellone.pos2 + 1;

                if (casellaG1 == numero && casellaG2 == numero)
                {
                    pedine = "[G1, G2]";
                }
                else if (casellaG1 == numero)
                {
                    pedine = "[G1]";
                }
                else if (casellaG2 == numero)
                {
                    pedine = "[G2]";
                }
            }

            string riga = numero.ToString();
            if (sigla != "")
            {
                riga = riga + "\n" + sigla;
            }
            if (pedine != "")
            {
                riga = riga + "\n" + pedine;
            }
            return riga;
        }

        private void AvviaNuovaPartita()
        {
            tabellone = new Tabellone();
            logMosse = new List<string>();
            partitaTerminata = false;

            tabellone.Messaggio += Tabellone_Messaggio;
            tabellone.Stop += Tabellone_Stop;

            TxtVincitore.Text = "";
            TxtTurno.Text = "Turno: Giocatore 1";
            BtnAvanza.IsEnabled = true;

            AggiornaTabelloneGrafico();
            AggiornaLista();
        }

        private void BtnAvanza_Click(object sender, RoutedEventArgs e)
        {
            if (tabellone == null || partitaTerminata)
            {
                return;
            }

            tabellone.avanza();
            AggiornaTabelloneGrafico();

            if (!partitaTerminata)
            {
                if (tabellone.turno)
                {
                    TxtTurno.Text = "Turno: Giocatore 1";
                }
                else
                {
                    TxtTurno.Text = "Turno: Giocatore 2";
                }
            }
        }

        private void BtnNuovaPartita_Click(object sender, RoutedEventArgs e)
        {
            AvviaNuovaPartita();
        }

        private void Tabellone_Messaggio(object sender, string msg)
        {
            if (msg != null)
            {
                logMosse.Add(msg);
                AggiornaLista();
            }
        }

        private void Tabellone_Stop(object sender, int vincitore)
        {
            partitaTerminata = true;
            BtnAvanza.IsEnabled = false;
            TxtTurno.Text = "Partita conclusa";
            string testoVittoria = "Ha vinto il giocatore n°: " + vincitore;
            TxtVincitore.Text = testoVittoria;
            logMosse.Add(testoVittoria);
            AggiornaTabelloneGrafico();
            AggiornaLista();
        }

        private void AggiornaTabelloneGrafico()
        {
            if (etichetteCaselle == null || tabellone == null)
            {
                return;
            }

            for (int i = 0; i < etichetteCaselle.Count; i++)
            {
                TextBlock tb = etichetteCaselle[i] as TextBlock;
                if (tb != null)
                {
                    int numero = i + 1;
                    tb.Text = TestoCasella(numero);
                }
            }

            string p1 = "Partenza";
            if (tabellone.pos1 >= 0)
            {
                p1 = "Casella " + (tabellone.pos1 + 1);
            }

            string p2 = "Partenza";
            if (tabellone.pos2 >= 0)
            {
                p2 = "Casella " + (tabellone.pos2 + 1);
            }

            TxtPosizioni.Text = "G1: " + p1 + " | G2: " + p2;
        }

        private void AggiornaLista()
        {
            LstLog.Items.Clear();

            for (int i = 0; i < logMosse.Count; i++)
            {
                string riga = logMosse[i] as string;
                if (riga != null)
                {
                    LstLog.Items.Add(riga);
                }
            }
        }
    }
}