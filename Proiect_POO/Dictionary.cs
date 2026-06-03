using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Proiect_POO
{
    public class Dictionary
    {
        private List<String> dictionar = new List<String>();
        private Random random = new Random();
        public List<String> ListaCuvinte
        {
            get { return dictionar; }
        }

        public void IncarcaCuvinte()
        {
            try
            {
                using (FileStream fs = new FileStream("cuvinte_ro.txt", FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        while (true)
                        {
                            String linie = sr.ReadLine();
                            if (linie != null)
                            {
                                
                                dictionar.Add(linie);
                            }
                            else break;
                        }
                    }

                }
            }
            catch (System.Exception e)
            {
                Console.WriteLine($"Eroare citire: {e.Message} ");

            }
        }
        public String ExtrageCuvant(int lungime)
        {
            var cuvinte = dictionar.Where(w => w.Length == lungime).ToList();
           
            if (cuvinte.Count == 0) return null;
            int index = random.Next(cuvinte.Count);
            return cuvinte[index];

        }
        public bool ValidareCuvant(String cuvant)
        {
            if (cuvant == null) return false;
            return dictionar.Contains(cuvant);
        }
        public List<String> CuvintePosibile(String cuvantBaza)
        {
            List<String> rezultate = new List<String>();
            foreach (var cuvant in dictionar)
            {
                if (cuvant.Length >= 3 && cuvant.Length <= cuvantBaza.Length && SePoateForma(cuvant, cuvantBaza))
                {
                    rezultate.Add(cuvant);
                }
            }
            return rezultate;
        }
        public bool SePoateForma(String cuvant, String cuvantBaza)
        {
            List<char> litere = cuvantBaza.ToList();
            foreach (char c in cuvant) 
            { 
                if(!litere.Remove(c)) return false;
            }
            return true;
        }
    }
}

