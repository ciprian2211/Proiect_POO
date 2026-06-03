using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect_POO
{
    public class Celule
    {
        public Rectangle Zona {  get; set; }
        public CuvantGrila CuvantAsociat {  get; set; }
        public int IndexLitera{  get; set; }
    
    }
    public class BulaHitbox
    {
        public Rectangle Zona { get; set; }
        public char Litera {  get; set; }
        public Point Centru {  get; set; } //pt trasare linii
        public int Index {  get; set; }
    }
}
