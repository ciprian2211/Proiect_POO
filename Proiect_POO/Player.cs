using System;

namespace Proiect_POO
{
    public class Player
    {
        private string nume;
        private int scorTotal;
        private int nivelCurent;
        public Player()
        {
            nume="Jucator";
            scorTotal=0;
            nivelCurent=1;
        }
        public string Nume { 
            get { return nume; } 
            set { nume= value; } 
        } 
        public int ScorTotal
        {
            get { return scorTotal; }
            set { scorTotal= value; }
        }
        public int NivelCurent 
        {
            get { return nivelCurent; }
            set { nivelCurent = value; }
        }
        public void ActualizareScor(int puncte) {
            scorTotal += puncte;
        }
        public void NivelUrmator()
        {
            nivelCurent++;
        }
    }
}

