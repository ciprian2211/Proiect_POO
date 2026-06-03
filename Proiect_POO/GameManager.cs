using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows.Forms;
namespace Proiect_POO
{
    public class Game
    {
        private Player jucator;
        [JsonIgnore]
        private Dictionary dictionary;
        private System.Windows.Forms.Timer timerJoc;
        private List<String> listaCuvinteDeGasit;
        private String? cuvantBaza;
        private Random random;
        private List<CuvantGrila> grilaCuvinte;
        public event Action<string>? TimpActualizat;
        public event Action? TimpExpirat;
        private int timpRamas;
        public Game()
        {
            jucator=new Player();
            dictionary = new Dictionary();
            dictionary.IncarcaCuvinte();
            listaCuvinteDeGasit = new List<string>();
            timerJoc=new System.Windows.Forms.Timer();
            timerJoc.Interval = 1000;
            grilaCuvinte = new List<CuvantGrila>();
            timerJoc.Tick += TimerJoc_Tick;
        }
      
        public List<String> ListaCuvinteDeGasit
        {
            get { return listaCuvinteDeGasit; }
            set { listaCuvinteDeGasit = value; }
        }
        public List<CuvantGrila> GrilaCuvinte
        {
            get { return grilaCuvinte; }
            set { grilaCuvinte = value; }
        }
        public String CuvantBaza
        {
            get { return cuvantBaza; }
            set { cuvantBaza = value; }
        }
        public Player Jucator
        {
            get { return jucator; }
            set { jucator = value; }
        }
        public String LitereAmestecate { get; private set; }
        public bool VerificaCuvant(String cuvantIntrodus) 
        {
            var cuvant = grilaCuvinte.FirstOrDefault(c => c.Text == cuvantIntrodus);
            if(cuvant != null && !cuvant.EsteGasit)
            {
                cuvant.EsteGasit = true;
                jucator.ActualizareScor(cuvantIntrodus.Length * 10);
                return true;
            }
            return false;
        }
        public bool SolicitaHint(Hint hint)
        {
            
            if (jucator.ScorTotal < hint.Cost)
            {
                MessageBox.Show("Nu ai suficiente puncte!");
                return false; 
            }

            
            bool sePoateAplica = hint.AplicaHint(this);

            if (!sePoateAplica)
            {
                MessageBox.Show("Nu mai sunt litere ascunse de descoperit!");
            }

            return sePoateAplica;
        }
        public void GenereazaGrila(List<String> cuvintePosibile) 
        {
            grilaCuvinte.Clear();
            if (cuvintePosibile == null || cuvintePosibile.Count == 0) return;
            //sortare cuvinte descrescator
            var cuvinte=cuvintePosibile.OrderByDescending(c =>c.Length).ToList();

            grilaCuvinte.Add(new CuvantGrila(cuvinte[0], 0, 0,true));

            //setare limita cuvinte 
            int maxCuvintePeNivel = jucator.NivelCurent + 3;
            if(maxCuvintePeNivel >7)
            {
                maxCuvintePeNivel = 7;
            }
            int cuvintePlasate = 1;
            for (int i = 1; i < cuvinte.Count; i++) 
            {
                if(cuvintePlasate >= maxCuvintePeNivel)
                {
                    break;
                }
                string cuvantDePlasat = cuvinte[i];

                var grilaCurenta = grilaCuvinte.ToList();

                foreach(var cuvant in grilaCurenta)
                {
                    if (Intersectie(cuvantDePlasat, cuvant))
                    {
                        cuvintePlasate++;
                        break;
                    }
                }
            }

        }
        private bool Intersectie(string cuvantNou,CuvantGrila cuvantBaza)
        {
            for(int i = 0; i < cuvantNou.Length; i++)
            {
                for(int j = 0; j < cuvantBaza.Text.Length; j++)
                {
                    
                    if (cuvantNou[i] == cuvantBaza.Text[j])
                    {
                        int nouX, nouY;
                        bool vaFiOrizontal = !cuvantBaza.EsteOrizontal;//orientare opusa
                        if (cuvantBaza.EsteOrizontal)
                        {
                            nouX = cuvantBaza.StartX + j;
                            nouY = cuvantBaza.StartY - i;
                        }
                        else
                        {
                            nouX = cuvantBaza.StartX - i;
                            nouY= cuvantBaza.StartY + j;
                        }
                        if (VerfColiziune(cuvantNou, nouX, nouY, vaFiOrizontal))
                        {
                            grilaCuvinte.Add(new CuvantGrila(cuvantNou, nouX, nouY, vaFiOrizontal));
                            return true;
                        }
                    }

                }
            }
            return false;
        }
        private bool VerfColiziune(string cuvantNou,int startX,int startY,bool esteOrizontal)
        {
            for (int i = 0; i < cuvantNou.Length; i++)
            {
                int curentX = esteOrizontal ? startX + i : startX;
                int curentY = esteOrizontal ? startY : startY + i;

                bool esteIntersectie = false;
                foreach (var cuvantExistent in grilaCuvinte)
                {
                    for (int j = 0; j < cuvantExistent.Text.Length; j++)
                    {
                        int exX = cuvantExistent.EsteOrizontal ? cuvantExistent.StartX + j : cuvantExistent.StartX;
                        int exY = cuvantExistent.EsteOrizontal ? cuvantExistent.StartY : cuvantExistent.StartY + j;
                        //daca cad pe acelasi (x,y) literele
                        if (curentX == exX && curentY == exY)
                        {
                            //daca merg pe aceeasi directie nu are voie sa puna 
                            if (esteOrizontal == cuvantExistent.EsteOrizontal)
                                return false;
                            //daca literele difera nu se poate pune
                            if (cuvantNou[i] != cuvantExistent.Text[j])
                                return false;

                            esteIntersectie = true;
                        }
                    }
                }
                //daca este o litera noua, are nevoie de spatiu pentru a nu fi inghesuit rebusu
                if (!esteIntersectie)
                {
                    if (esteOrizontal)
                    {//orizontal
                        if (CelulaOcupata(curentX, curentY - 1)) return false; // fara litere deasupra
                        if (CelulaOcupata(curentX, curentY + 1)) return false; // fara litere dedesubt

                        // capetele cuvantului trebuie sa fie libere
                        if (i == 0 && CelulaOcupata(curentX - 1, curentY)) return false;
                        if (i == cuvantNou.Length - 1 && CelulaOcupata(curentX + 1, curentY)) return false;
                    }
                    else
                    {//vertical
                        if (CelulaOcupata(curentX - 1, curentY)) return false; // fara litere în stânga
                        if (CelulaOcupata(curentX + 1, curentY)) return false; // fara litere în dreapta


                        if (i == 0 && CelulaOcupata(curentX, curentY - 1)) return false;
                        if (i == cuvantNou.Length - 1 && CelulaOcupata(curentX, curentY + 1)) return false;

                    }
                }
                else
                {   //verificare capete si pt intersectii
                    if (esteOrizontal)
                    {
                        if (i == 0 && CelulaOcupata(curentX - 1, curentY)) return false;
                        if (i == cuvantNou.Length - 1 && CelulaOcupata(curentX + 1, curentY)) return false;
                    }
                    else
                    {
                        if (i == 0 && CelulaOcupata(curentX, curentY - 1)) return false;
                        if (i == cuvantNou.Length - 1 && CelulaOcupata(curentX, curentY + 1)) return false;
                    }
                }
            }
            
            return true;
        }
        //verifica daca coord x y au deja litera
        private bool CelulaOcupata(int x,int y)
        {
            foreach(var cuvant in grilaCuvinte)
            {
                for(int j=0;j<cuvant.Text.Length;j++)
                {
                    int exX = cuvant.EsteOrizontal ? cuvant.StartX + j : cuvant.StartX;
                    int exY = cuvant.EsteOrizontal ? cuvant.StartY : cuvant.StartY + j;
                    if (exX == x && exY == y) return true;
                }
            }
            return false;
        }
        public void startNivel() 
        {
            int nrLitere = 2 + jucator.NivelCurent;
            if(nrLitere>7)
                nrLitere= 7;
            cuvantBaza = dictionary.ExtrageCuvant(nrLitere);
            LitereAmestecate = AmestecaCuvant(cuvantBaza);
            listaCuvinteDeGasit = dictionary.CuvintePosibile(cuvantBaza);
            GenereazaGrila(listaCuvinteDeGasit);
            timpRamas = 60 * jucator.NivelCurent;
            timerJoc.Start();
            TimpActualizat?.Invoke(FormatareTimp(timpRamas));
        }
        private void TimerJoc_Tick(object sender, EventArgs e)
        {
            timpRamas--;

            if(timpRamas > 0)
            {
                TimpActualizat?.Invoke(FormatareTimp(timpRamas));
            }
            else
            {
                timerJoc.Stop();
                TimpExpirat?.Invoke();
            }
        }
        public string FormatareTimp(int secundeTotale)
        {
            int minute = secundeTotale / 60;
            int secunde = secundeTotale % 60;
            return $"{minute:D2}:{secunde:D2}";
        }
        //oprire prematura daca a terminat 
        public void OpresteTimp()
        {
            timerJoc.Stop();
        }
        public String AmestecaCuvant(string cuvantOriginal)
        {
            Random rand = new Random();
            return new string(cuvantOriginal.OrderBy(c => rand.Next()).ToArray());
        }
        public bool EsteNivelComplet()
        {
            //verificare daca mai sunt litere ascunse
            return grilaCuvinte.All(c => c.EsteGasit || !c.LitereDescoperite.Contains(false));

        }
        public void TreciLaNivelulUrmator()
        {
            jucator.NivelUrmator();
            grilaCuvinte.Clear();
            listaCuvinteDeGasit.Clear();

        }
    }
    public class CuvantGrila
    {
        public string Text {  get; set; }
        public bool[] LitereDescoperite {  get; set; }
        public int StartX { get; set; }
        public int StartY {  get; set; }
        public bool EsteOrizontal {  get; set; }
        public bool EsteGasit {  get; set; }
        public CuvantGrila()
        {
            //pt fisierul json e lasat asa
        }
        public CuvantGrila(string text,int x,int y,bool orizontal)
        {
            Text = text;
            LitereDescoperite = new bool[text.Length];
            StartX = x;
            StartY = y;
            EsteOrizontal= orizontal;
            EsteGasit = false;
        }
    }
}

