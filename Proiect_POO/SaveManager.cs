using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Proiect_POO
{
    public class SaveManager
    {
        public void Load()
        {
            try
            {
                if (!File.Exists("config.json")) return;
                using (FileStream fs = new FileStream("config.json", FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        
                       string json=sr.ReadToEnd();
                        DateSalvare dateIncarcate = JsonSerializer.Deserialize<DateSalvare>(json);
                        Configurare.getInstance().AplicaDate(dateIncarcate);
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Eroare la incarcare {ex.Message}");
                
            }
        }
        public void Save(Player p, Game g)
        {
            try
            {
                Configurare.getInstance().Jucator = p;
                Configurare.getInstance().Joc = g;
                using (FileStream fs = new FileStream("config.json", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {

                        DateSalvare dateDeSalvat = Configurare.getInstance().CreazaDateSalvare();
                        string json = JsonSerializer.Serialize(dateDeSalvat, new JsonSerializerOptions { WriteIndented = true }); ;
                        sw.WriteLine(json);

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la salvare: {ex.Message} ");

            }
        }
    }
   
}
