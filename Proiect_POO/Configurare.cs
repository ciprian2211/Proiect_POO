using Proiect_POO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect_POO
{
    public class Configurare
    {
        static Configurare? instance;
        int dimFont;
        Color culoare_fundal;
        Game? joc;
        Player? jucator;
        private Configurare()
        {
            dimFont = 20;
            culoare_fundal = Color.White;
            
        }
        public static Configurare getInstance()
        {
            if (instance == null) 
                instance = new Configurare();
            return instance; 
        }
        public DateSalvare CreazaDateSalvare()
        {
            DateSalvare ds= new DateSalvare();
            ds.DimFont = this.DimFont;
            ds.CuloareFundalArgb = this.CuloareFundal.ToArgb();
            ds.Jucator = this.Jucator;
            ds.Joc = this.Joc;
            return ds;
        }
        public void AplicaDate(DateSalvare dateSalvare)
        {
            this.dimFont = dateSalvare.DimFont;
            this.CuloareFundal = Color.FromArgb(dateSalvare.CuloareFundalArgb);
            if (dateSalvare.Jucator != null)
            {
                this.Jucator = dateSalvare.Jucator;
            }
            if (dateSalvare.Joc != null)
            {
                this.Joc = dateSalvare.Joc;
            }
        }
        public int DimFont{
            get { return dimFont; }
            set { dimFont = value; }
        }
        public Color CuloareFundal
        {
            get { return culoare_fundal; }
            set { culoare_fundal = value; }
        }
        public Player? Jucator
        {
            get { return jucator; }
            set { jucator = value; }
        }
        
        public Game? Joc
        {
            get { return joc; }
            set { joc = value; }
        }
    }
}
public class DateSalvare
{
    public int DimFont {  get; set; }
    public int CuloareFundalArgb {  get; set; }
    public Player Jucator { get; set; }
    public Game Joc { get; set; }
}

