using System;

namespace GiocoOca
{
    public class Casella
    {
        public int Numero { get; set; }
        public string Azione { get; set; }

        public Casella(int numero, string a)
        {
            Numero = numero;
            Azione = a;
        }

        public event EventHandler<int> CasOca;   // passa il valore del tiro
        public event EventHandler CasFermo;
        public event EventHandler CasPrigione;
        public event EventHandler CasLab;
        public event EventHandler CasFine;
        public event EventHandler CasScheletro;

        public void controllacarta(int p)
        {
            switch (this.Azione)
            {
                case "oca":        // avanza di nuovo dello stesso tiro
                    OnOca(p);
                    break;

                case "casa":       // 3 turni fermi
                    OnFermo(EventArgs.Empty);
                    break;

                case "prigione":   // fermi finché l'altro non entra
                    OnPrigione(EventArgs.Empty);
                    break;

                case "labirinto":  // torna alla 39
                    OnTornaIndietro(EventArgs.Empty);
                    break;

                case "VITTORIA":
                    OnFine(EventArgs.Empty);
                    break;

                case "scheletro":  // torni alla casella 1
                    OnScheletro(EventArgs.Empty);
                    break;

                default:
                    // casella bianca
                    break;
            }
        }

        protected virtual void OnOca(int tiro)
        {
            CasOca?.Invoke(this, tiro);
        }

        protected virtual void OnFermo(EventArgs e)
        {
            CasFermo?.Invoke(this, e);
        }

        protected virtual void OnPrigione(EventArgs e)
        {
            CasPrigione?.Invoke(this, e);
        }

        protected virtual void OnTornaIndietro(EventArgs e)
        {
            CasLab?.Invoke(this, e);
        }

        protected virtual void OnFine(EventArgs e)
        {
            CasFine?.Invoke(this, e);
        }

        protected virtual void OnScheletro(EventArgs e)
        {
            CasScheletro?.Invoke(this, e);
        }
    }
}