using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect_POO
{
    public abstract class Hint
    {
        public int Cost{get; set; }
        
        protected Hint(int cost)
        {
            this.Cost = cost;
        }
        public abstract bool AplicaHint(Game joc);
    }

    public class SugestieAleatorie: Hint
    {
        public SugestieAleatorie():base(10){ }
        public override bool AplicaHint(Game joc)
        {
            var coordonateAscunse = new List<Point>();

            foreach (var cuvant in joc.GrilaCuvinte)
            {
                if (!cuvant.EsteGasit)
                {
                    for (int i = 0; i < cuvant.Text.Length; i++)
                    {
                        if (!cuvant.LitereDescoperite[i])
                        {
                            int coordX = cuvant.EsteOrizontal ? cuvant.StartX + i : cuvant.StartX;
                            int coordY = cuvant.EsteOrizontal ? cuvant.StartY : cuvant.StartY + i;

                            Point punctCurent = new Point(coordX, coordY);
                            if (!coordonateAscunse.Contains(punctCurent))
                            {
                                coordonateAscunse.Add(punctCurent);
                            }
                        }
                    }
                }
            }
            if (coordonateAscunse.Count == 0) return false;
            Random rand = new Random();
            Point coordAleasa = coordonateAscunse[rand.Next(coordonateAscunse.Count)];

            foreach (var cuvant in joc.GrilaCuvinte)
            {
                for (int i = 0; i < cuvant.Text.Length; i++)
                {
                    int curentX = cuvant.EsteOrizontal ? cuvant.StartX + i : cuvant.StartX;
                    int curentY = cuvant.EsteOrizontal ? cuvant.StartY : cuvant.StartY + i;

                    if (curentX == coordAleasa.X && curentY == coordAleasa.Y)
                    {
                        cuvant.LitereDescoperite[i] = true;
                    }
                }
                
            }
            return true;
        }
        
    }
    public class SugestieSpecifica: Hint
    {
        public SugestieSpecifica():base(20){ }
        public override bool AplicaHint(Game joc) 
        {
              //verificare daca mai exista ceva invizibil
              foreach(var cuvant in joc.GrilaCuvinte)
            {
                if (!cuvant.EsteGasit)
                {
                    foreach(bool literedescoperite in cuvant.LitereDescoperite)
                    {
                        if (!literedescoperite)
                        {
                            //exista cel putin o litera ascunsa 
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}

