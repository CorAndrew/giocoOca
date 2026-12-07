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
        private List<Button> bottoniCaselle;
        private bool partitaTerminata;

        public MainWindow()
        {
            InitializeComponent();
            CostruisciGriglia();
            AvviaNuovaPartita();
        }

        private Button CreaBottoneCasella(int numeroCasella)
        {
            Button btn = new Button();
            btn.Content = TestoCasella(numeroCasella);
            return btn;
        }

        private void CostruisciGriglia()
        {
            bottoniCaselle = new List<Button>();

            for (int r = 0; r < Righe; r++)
            {
                RowDefinition rd = new RowDefinition();
            }

            for (int c = 0; c < Colonne; c++)
            {
                ColumnDefinition cd = new ColumnDefinition();
            }

            int numeroCasella = 1;
            for (int r = 0; r < Righe; r++)
            {
                for (int c = 0; c < Colonne; c++)
                {
                    Button btn = CreaBottoneCasella(numeroCasella);
                    bottoniCaselle.Add(btn);
                    numeroCasella = numeroCasella + 1;
                }
            }
        }

        private string TestoCasella(int numero)
        {
            string sigla = "";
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
            if (bottoniCaselle == null || tabellone == null)
            {
                return;
            }

            for (int i = 0; i < bottoniCaselle.Count; i++)
            {
                Button btn = bottoniCaselle[i] as Button;
                if (btn != null)
                {
                    int numero = i + 1;
                    btn.Content = TestoCasella(numero);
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