using System;
using System.Collections.Generic;

namespace GiocoOca
{
    public class Tabellone
    {
        List<Casella> percorso;
        public int pos1, pos2;
        public bool turno = true;                          // true = tocca a G1, false = tocca a G2
        int fermo1 = 0, fermo2 = 0;
        bool prigione1 = false, prigione2 = false;

        static Random rnd = new Random();

        public event EventHandler<string> Messaggio;   // testo del messaggio
        public event EventHandler<int> Stop;           // numero del vincitore

        public Tabellone()
        {
            percorso = new List<Casella>();
            creaTabellone();
            pos1 = pos2 = -1;
        }

        private void Notifica(string msg)
        {
            Messaggio?.Invoke(this, msg);
        }

        private void creaTabellone()
        {
            for (int i = 0; i < 63; i++)
                percorso.Add(new Casella(i + 1, "bianca"));

            int[] oche = { 5, 9, 18, 27, 36, 45, 54 };
            foreach (int x in oche)
            {
                percorso[x - 1].Azione = "oca";
                percorso[x - 1].CasOca += Oca;
            }

            percorso[5].Azione = "oca";
            percorso[5].CasOca += Oca;

            percorso[18].Azione = "casa";
            percorso[18].CasFermo += Fermo;

            percorso[30].Azione = "prigione";
            percorso[30].CasPrigione += Prigione;

            percorso[41].Azione = "labirinto";
            percorso[41].CasLab += TornaIndietro;

            percorso[57].Azione = "scheletro";
            percorso[57].CasScheletro += Scheletro;

            percorso[62].Azione = "VITTORIA";
            percorso[62].CasFine += Vittoria;
        }
        public void avanza()
        {
            if (turno && prigione1)
            {
                Notifica("G1 e' in prigione e salta il turno.");
                turno = false;
                return;
            }

            if (!turno && prigione2)
            {
                Notifica("G2 e' in prigione e salta il turno.");
                turno = true;
                return;
            }

            if (turno && fermo1 > 0)
            {
                fermo1--;
                Notifica($"G1 e' fermo nella CASA e salta il turno (ancora {fermo1}).");
                turno = false;
                return;
            }

            if (!turno && fermo2 > 0)
            {
                fermo2--;
                Notifica($"G2 e' fermo nella CASA e salta il turno (ancora {fermo2}).");
                turno = true;
                return;
            }

            int tiro = tiradadi();

            if (turno)
            {
                muoviGiocatore(ref pos1, tiro, 1);
                percorso[pos1].controllacarta(tiro);
            }
            else
            {
                muoviGiocatore(ref pos2, tiro, 2);
                percorso[pos2].controllacarta(tiro);
            }


            turno = !turno;
        }

        private void muoviGiocatore(ref int pos, int dado, int numG)
        {
            if (pos + dado < 63)
                pos += dado;
            else
                pos = 62 - (pos + dado - 62);   // rimbalzo oltre la 63

            Notifica($"GIOCATORE {numG}: tiro {dado} : casella {pos + 1}");
        }

        private int tiradadi()
        {
            return rnd.Next(1, 7) + rnd.Next(1, 7);
        }


        private void Oca(object sender, int tiro)
        {
            if (turno)
            {
                Notifica($"Casella OCA: G1 avanza di nuovo di {tiro}");
                muoviGiocatore(ref pos1, tiro, 1);
                percorso[pos1].controllacarta(tiro);
            }
            else
            {
                Notifica($"Casella OCA: G2 avanza di nuovo di {tiro}");
                muoviGiocatore(ref pos2, tiro, 2);
                percorso[pos2].controllacarta(tiro);
            }
        }

        private void Fermo(object sender, EventArgs e)
        {
            if (turno)
            {
                fermo1 = 3;
                Notifica("G1 entra nella CASA: fermo 3 turni");
            }
            else
            {
                fermo2 = 3;
                Notifica("G2 entra nella CASA: fermo 3 turni");
            }
        }

        private void Prigione(object sender, EventArgs e)
        {
            if (turno)
            {
                if (prigione2)
                {
                    prigione2 = false;
                    Notifica("G2 viene liberato dalla PRIGIONE");
                }
                prigione1 = true;
                Notifica("G1 entra in PRIGIONE: fermo finche' l'avversario non ci arriva");
            }
            else
            {
                if (prigione1)
                {
                    prigione1 = false;
                    Notifica("G1 viene liberato dalla PRIGIONE");
                }
                prigione2 = true;
                Notifica("G2 entra in PRIGIONE: fermo finche' l'avversario non ci arriva");
            }
        }

        private void TornaIndietro(object sender, EventArgs e)
        {
            if (turno)
            {
                pos1 = 38;
                Notifica("G1 - LABIRINTO: ritorno alla casella 39");
            }
            else
            {
                pos2 = 38;
                Notifica("G2 - LABIRINTO: ritorno alla casella 39");
            }
        }

        private void Scheletro(object sender, EventArgs e)
        {
            if (turno)
            {
                pos1 = 0;
                Notifica("G1 - SCHELETRO: ritorno alla casella 1!");
            }
            else
            {
                pos2 = 0;
                Notifica("G2 - SCHELETRO: ritorno alla casella 1!");
            }
        }

        private void Vittoria(object sender, EventArgs e)
        {
            int vincitore = turno ? 1 : 2;
            Stop?.Invoke(this, vincitore);
        }
    }
}