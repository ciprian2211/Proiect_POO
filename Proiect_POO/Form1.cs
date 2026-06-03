using System.Linq;
namespace Proiect_POO
{
    public partial class Form1 : Form
    {
        Game joc;
        Image imagineFundal;
        SaveManager saveManager;
        Configurare config;
        List<Celule> patrate;
        bool apasatStart = false;
        bool hintActiv = false;
        int offsetButoaneHint = 50;
        private Hint? hintSpecific = null;
        //Pentru trasare linii in cerc
        private List<BulaHitbox> buleCerc = new List<BulaHitbox>();
        private List<BulaHitbox> traseuCurent = new List<BulaHitbox>();
        private bool trage = false;
        private Point pozitieMouseCurent;
        private string cuvantTemporar = "";

        public Form1()
        {

            InitializeComponent();
            config = Configurare.getInstance();

        }

        private void butonStart_Click(object sender, EventArgs e)
        {

            string nume = textNume.Text.Trim();
            if (string.IsNullOrEmpty(nume))
            {
                MessageBox.Show("Trebuie sa introduci un nume");
                return;
            }
            //incarcare jucator
            Player? jucatorSalvat = config.Jucator;
            //verificare daca nume introdus = nume salvat
            if (jucatorSalvat != null && jucatorSalvat.Nume.Equals(nume, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(jucatorSalvat.Nume))
            {
                joc = new Game();
                joc.Jucator = jucatorSalvat;
                MessageBox.Show($"Bine ai revenit {jucatorSalvat.Nume}! Continui de la nivelul {jucatorSalvat.NivelCurent} cu {jucatorSalvat.ScorTotal} puncte. ");
            }
            else
            {
                //incepere cu numele cel nou si suprascriere
                joc = new Game();
                joc.Jucator.Nume = nume;


                if (jucatorSalvat != null)
                {
                    MessageBox.Show($"Salvare anterioara stearsa! ");
                }
            }
            //afisare ecran joc
            tableLayoutPanel1.Visible = false;
            p.Visible = true;
            labelPuncte.Visible = true;
            labelTimp.Visible = true;
            p.Dock = DockStyle.Fill;
            joc.TimpActualizat += ActualizareLabelTimp;
            joc.TimpExpirat += JocPierdutTimpScurs;

            butonHintSpecific.Location = new Point(p.Width - butonHintSpecific.Width - offsetButoaneHint, p.Height / 2);
            butonHintAleatoriu.Location = new Point(p.Width - butonHintAleatoriu.Width - offsetButoaneHint, p.Height / 2 - butonHintAleatoriu.Height - 10);
            butonHintSpecific.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            butonHintAleatoriu.Anchor = AnchorStyles.Right | AnchorStyles.Top;

            labelTimp.Location = new Point(20, 20);
            labelPuncte.Location = new Point(20, labelTimp.Bottom + 10);
            labelTimp.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            labelPuncte.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            labelPuncte.Text = $"Scor: {joc.Jucator.ScorTotal}";
            apasatStart = true;
            p.Invalidate();

            joc.startNivel();
            saveManager.Save(joc.Jucator, joc);
        }
        private void ActualizareLabelTimp(string timpFormatat)
        {
            labelTimp.Text = $"Timp: {timpFormatat}";
        }
        private void JocPierdutTimpScurs()
        {
            apasatStart = false;
            p.Invalidate();


            MessageBox.Show($"Timp expirat!\n Ai ajuns la nivelul {joc.Jucator.NivelCurent} cu un scor de {joc.Jucator.ScorTotal}","Game Over!"
                ,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            //resetare
            joc.Jucator.NivelCurent = 1;
            joc.Jucator.ScorTotal = 0;
            saveManager.Save(joc.Jucator, joc);

            p.Visible = false;
            labelPuncte.Visible = false;
            labelTimp.Visible = false;

            textNume.Text = "";
            tableLayoutPanel1.Visible = true;
        }
        private void p_Paint(object sender, PaintEventArgs e)
        {
            if (apasatStart)
            {

                deseneazaGrila(joc, e.Graphics, p.Width, p.Height);
                deseneazaCercLitere(joc, e.Graphics, p.Width, p.Height);
                deseneazaTraseu(e.Graphics);


            }

        }
        private void deseneazaGrila(Game joc, Graphics g, int latimeEcran, int inaltimeEcran)
        {
            if (patrate == null) patrate = new List<Celule>();
            patrate.Clear();
            var grila = joc.GrilaCuvinte;
            int dimensiunePatrat = config.DimFont * 5;

            //limitele grilei
            int minX = int.MaxValue; int maxX = int.MinValue;
            int minY = int.MaxValue; int maxY = int.MinValue;

            foreach (var item in grila)
            {   //capetele cuvantului
                int capatX = item.EsteOrizontal ? item.StartX + item.Text.Length : item.StartX + 1;
                int capatY = item.EsteOrizontal ? item.StartY + 1 : item.StartY + item.Text.Length;
                //actualizare val min si max
                if (item.StartX < minX) minX = item.StartX;
                if (capatX > maxX) maxX = capatX;
                if (item.StartY < minY) minY = item.StartY;
                if (capatY > maxY) maxY = capatY;
            }

            //dim in pixeli si offset pt centrare

            int latimeTotalaGrila = (maxX - minX) * dimensiunePatrat;
            int inaltimeTotalaGrila = (maxY - minY) * dimensiunePatrat;

            //centrare pe mijlocul ecranului

            int offsetX = (latimeEcran - latimeTotalaGrila) / 2;
            int offsetY = (inaltimeEcran - inaltimeTotalaGrila) / 2;

            using (Pen culoarePatrat = new Pen(Color.Black, 3))
            using (SolidBrush culoareFundal = new SolidBrush(config.CuloareFundal))
            using (SolidBrush culoareText = new SolidBrush(Color.Black))
            using (Font fontLitera = new Font("JetBrains Mono", config.DimFont * 2, FontStyle.Bold))
            {
                //pregatire centrare in patrat a literei 
                StringFormat formatCentrare = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                foreach (var item in grila)
                {
                    for (int i = 0; i < item.Text.Length; i++)
                    {
                        //pozitie curenta 
                        int curentX = item.EsteOrizontal ? item.StartX + i : item.StartX;
                        int curentY = item.EsteOrizontal ? item.StartY : item.StartY + i;
                        //reglare offset pt a ramane centrat pe ecran
                        int pixelX = offsetX + ((curentX - minX) * dimensiunePatrat);
                        int pixelY = offsetY + ((curentY - minY) * dimensiunePatrat);
                        //desenare efectiva patrat
                        Rectangle patrat = new Rectangle(pixelX, pixelY, dimensiunePatrat, dimensiunePatrat);
                        g.FillRectangle(culoareFundal, patrat);
                        g.DrawRectangle(culoarePatrat, patrat);

                        // adaugare hitbox pt hint specific
                        Celule adaugare = new Celule
                        {
                            Zona = patrat,
                            CuvantAsociat = item,
                            IndexLitera = i
                        };
                        patrate.Add(adaugare);
                    }
                }
                //desenare litere in grila (a fost impartit in 2 foreach pt a nu avea probleme la intersectii)
                foreach (var item in grila)
                {
                    for (int i = 0; i < item.Text.Length; i++)
                    {
                        if (item.EsteGasit || item.LitereDescoperite[i])
                        {

                            int curentX = item.EsteOrizontal ? item.StartX + i : item.StartX;
                            int curentY = item.EsteOrizontal ? item.StartY : item.StartY + i;

                            int pixelX = offsetX + ((curentX - minX) * dimensiunePatrat);
                            int pixelY = offsetY + ((curentY - minY) * dimensiunePatrat);

                            Rectangle patrat = new Rectangle(pixelX, pixelY, dimensiunePatrat, dimensiunePatrat);

                            string litera = item.Text[i].ToString();
                            g.DrawString(litera, fontLitera, culoareText, patrat, formatCentrare);
                        }
                    }
                }
            }


        }
        private void deseneazaCercLitere(Game joc, Graphics g, int latimeEcran, int inaltimeEcran)
        {
            buleCerc.Clear();
            string litere = joc.LitereAmestecate;
            if (string.IsNullOrEmpty(litere)) return;

            int razaCerc = 150;
            int razaBula = 35;

            int centruX = latimeEcran / 2;
            int centruY = inaltimeEcran - razaCerc - 50; //50px dist margine jos

            using (SolidBrush fundalCerc = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
            {
                g.FillEllipse(fundalCerc, centruX - razaCerc, centruY - razaCerc, razaCerc * 2, razaCerc * 2);
            }

            //desenare litere in cerc
            //diferenta de pozitie raportata la nr de litere
            double unghiPas = 360 / litere.Length;

            using (SolidBrush fundalBula = new SolidBrush(config.CuloareFundal))
            using (SolidBrush culoareText = new SolidBrush(Color.Black))
            using (Font fontLitera = new Font("JetBrains Mono", config.DimFont, FontStyle.Bold))
            {
                StringFormat formatCentrare = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                };

                for (int i = 0; i < litere.Length; i++)
                {
                    //calc unghi in radiani
                    double unghiGrade = (unghiPas * i) - 90; //scadere 90 grade ca sa pice sus prima litera
                    double unghiRadiani = unghiGrade * (Math.PI / 180f);
                    //inmultesc cu 0.7 ca literele sa nu fie fix pe marginea cercului
                    int literaX = centruX + (int)(razaCerc * 0.7 * Math.Cos(unghiRadiani));
                    int literaY = centruY + (int)(razaCerc * 0.7 * Math.Sin(unghiRadiani));

                    //desenare bula litera
                    Rectangle dreptunghiBula = new Rectangle(literaX - razaBula, literaY - razaBula, razaBula * 2, razaBula * 2);
                    g.FillEllipse(fundalBula, dreptunghiBula);

                    //desenare litera in bula
                    string caracter = litere[i].ToString();
                    g.DrawString(caracter, fontLitera, culoareText, dreptunghiBula, formatCentrare);

                    //pt linii de conectare litere
                    buleCerc.Add(new BulaHitbox
                    {
                        Zona = dreptunghiBula,
                        Litera = litere[i],
                        Centru = new Point(literaX, literaY),
                        Index = i
                    });
                }
            }

        }
        private void deseneazaTraseu(Graphics g)
        {
            if (trage && traseuCurent.Count > 0)
            {
                using (Pen linieTraseu = new Pen(Color.FromArgb(150, 138, 43, 226), 15))
                {
                    //rotunjire capete linie
                    linieTraseu.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    linieTraseu.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                    //desenare linii intre bulele conectate
                    for (int i = 0; i < traseuCurent.Count - 1; i++)
                    {
                        g.DrawLine(linieTraseu, traseuCurent[i].Centru, traseuCurent[i + 1].Centru);
                    }
                    //desenare de la ultima bula pana la poz mouse
                    g.DrawLine(linieTraseu, traseuCurent.Last().Centru, pozitieMouseCurent);
                }
                if (!string.IsNullOrEmpty(cuvantTemporar))
                {
                    using (Font fontCuvant = new Font("JetBrain Mono", config.DimFont, FontStyle.Bold))
                    using (SolidBrush brushText = new SolidBrush(Color.Black))
                    using (SolidBrush brushFundal = new SolidBrush(Color.White))
                    using (Pen penContur = new Pen(Color.Gray, 2))
                    using (StringFormat formatCentrare = new StringFormat())
                    {
                        //centrare orizontal vertical
                        formatCentrare.Alignment = StringAlignment.Center;
                        formatCentrare.LineAlignment = StringAlignment.Center;
                        //masurare pixeli ocupati de text curent
                        SizeF dimensiuneText = g.MeasureString(cuvantTemporar, fontCuvant);

                        int padding = 30;
                        int latimeDreptunghi = (int)dimensiuneText.Width + padding;
                        int inaltimeDreptunghi = (int)fontCuvant.Height + padding;

                        //calc varf cerc
                        int razaCerc = 150;
                        int varfCercY = p.Height - (razaCerc * 2) - 50;
                        int distantaFataDeCerc = 20;

                        //coord x y pt dr
                        int pozitieX = (p.Width - latimeDreptunghi) / 2;
                        int pozitieY = varfCercY - inaltimeDreptunghi - distantaFataDeCerc;
                        //desenare dreptunghi
                        Rectangle dreptunghi = new Rectangle(pozitieX, pozitieY, latimeDreptunghi, inaltimeDreptunghi);
                        g.FillRectangle(brushFundal, dreptunghi);
                        g.DrawRectangle(penContur, dreptunghi);
                        g.DrawString(cuvantTemporar, fontCuvant, brushText, dreptunghi, formatCentrare);
                    }
                }
            }
        }
        private void configurareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Config cfg = new Config();
            cfg.ShowDialog();
            if(saveManager != null && config.Jucator != null)
            {
                saveManager.Save(config.Jucator, config.Joc);
            }
            AplicaSetariVizuale();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            saveManager = new SaveManager();
            saveManager.Load();

            config = Configurare.getInstance();

            //picturebox
            imagineFundal = new Bitmap("imagine_fundal.jpg");
            p.BackgroundImage = new Bitmap(imagineFundal, p.Width, p.Height);
            p.BackgroundImageLayout = ImageLayout.Stretch;
            p.Controls.Add(butonHintSpecific);
            p.Controls.Add(butonHintAleatoriu);
            p.Controls.Add(labelTimp);
            p.Controls.Add(labelPuncte);
            p.Visible = false;

            AplicaSetariVizuale();
        }

        private void p_MouseClick(object sender, MouseEventArgs e)
        {

            if (hintSpecific == null) return;

            bool aFostApasat = false;
            foreach (var patrat in patrate)
            {
                //daca e.Location contine coord X si Y unde s a dat click cu mouse ul
                if (patrat.Zona.Contains(e.Location))
                {
                    if (patrat.CuvantAsociat.LitereDescoperite[patrat.IndexLitera] || patrat.CuvantAsociat.EsteGasit)
                    {
                        continue;
                    }
                    patrat.CuvantAsociat.LitereDescoperite[patrat.IndexLitera] = true;
                    aFostApasat = true;
                }
            }
            if (aFostApasat)
            {

                p.Cursor = Cursors.Default;
                joc.Jucator.ActualizareScor(-hintSpecific.Cost);
                labelPuncte.Text = $"Scor: {joc.Jucator.ScorTotal}";
                saveManager.Save(joc.Jucator, joc);
                hintSpecific = null;
                p.Invalidate();
                VerificaVictorie();
            }
        }

        private void butonHintSpecific_Click(object sender, EventArgs e)
        {
            Hint indiciu = new SugestieSpecifica();

            if (joc.SolicitaHint(indiciu))
            {
                hintActiv = true;
                hintSpecific = indiciu;
                p.Cursor = Cursors.Help;
            }
        }

        private void butonHintAleatoriu_Click(object sender, EventArgs e)
        {
            Hint indiciu = new SugestieAleatorie();

            if (joc.SolicitaHint(indiciu))
            {
                hintActiv = true;
                //scazut puncte 
                joc.Jucator.ActualizareScor(-indiciu.Cost);
                labelPuncte.Text = $"Scor: {joc.Jucator.ScorTotal}";
                p.Invalidate();
                saveManager.Save(joc.Jucator, joc);
                VerificaVictorie();
            }
        }

        private void p_Resize(object sender, EventArgs e)
        {
            if (apasatStart)
            {
                butonHintSpecific.Location = new Point(p.Width - butonHintSpecific.Width - offsetButoaneHint, p.Height / 2);
                butonHintAleatoriu.Location = new Point(p.Width - butonHintAleatoriu.Width - offsetButoaneHint, (p.Height / 2) - butonHintAleatoriu.Height - 10);
            }
        }

        private void p_MouseDown(object sender, MouseEventArgs e)
        {
            if (hintSpecific != null) return; //ignora trasare daca este activ hint ul

            foreach (var bula in buleCerc)
            {   //daca se afla mouse ul pe bula
                if (bula.Zona.Contains(e.Location))
                {
                    trage = true;
                    traseuCurent.Clear();
                    traseuCurent.Add(bula);
                    cuvantTemporar = bula.Litera.ToString();

                    p.Invalidate();
                    break;
                }
            }
        }

        private void p_MouseMove(object sender, MouseEventArgs e)
        {
            if (!trage) return;
            pozitieMouseCurent = e.Location;

            foreach (var bula in buleCerc)
            {
                //daca mouse ul se afla peste bula 
                if (bula.Zona.Contains(e.Location))
                {
                    //verificare daca bula a fost deja adaugata pe baza de index
                    bool bulaDejaAdaugata = traseuCurent.Any(b => b.Index == bula.Index);
                    if (!bulaDejaAdaugata)
                    {
                        traseuCurent.Add(bula);
                        cuvantTemporar += bula.Litera;
                    }

                }
            }
            p.Invalidate();
        }

        private void p_MouseUp(object sender, MouseEventArgs e)
        {
            if (!trage) return;

            trage = false; // oprire trasare

            //verificare cuvant
            bool esteCorect = joc.VerificaCuvant(cuvantTemporar);
            if (esteCorect)
            {
                //actualizare label scor
                labelPuncte.Text = $"Scor: {joc.Jucator.ScorTotal}";
                saveManager.Save(joc.Jucator, joc);
                //verificare daca este gata nivelul
                VerificaVictorie();

            }
            else
            {
                System.Media.SystemSounds.Beep.Play();
            }
            //resetare date temporare pt urm incercare
            traseuCurent.Clear();
            cuvantTemporar = "";

            p.Invalidate();
        }
        private void VerificaVictorie()
        {
            if (joc.EsteNivelComplet())
            {
                joc.OpresteTimp();
                p.Invalidate();
                p.Update();
                MessageBox.Show($"Ai terminat nivelul {joc.Jucator.NivelCurent}");

                joc.TreciLaNivelulUrmator();
                joc.startNivel();
                labelPuncte.Text = $"Scor: {joc.Jucator.ScorTotal}";
                p.Invalidate();
                saveManager.Save(joc.Jucator, joc);
            }
        }
   
    private void AplicaSetariVizuale()
        {
            //preluare date
            config = Configurare.getInstance();

            //aplicare font si culoare pe pag start
            tableLayoutPanel1.BackColor = config.CuloareFundal;
            Font fontNou = new Font("JetBrains Mono", config.DimFont, FontStyle.Bold);

            labelNume.Font = fontNou;
            textNume.Font = fontNou;

            // culori si font pt ecran joc
            butonHintAleatoriu.Font = fontNou;
            butonHintSpecific.Font = fontNou;
            labelPuncte.Font = fontNou;
            labelTimp.Font = fontNou;

            // setare culori fundal pt butoane si label uri
            butonHintAleatoriu.BackColor = config.CuloareFundal;
            butonHintSpecific.BackColor = config.CuloareFundal;
            labelPuncte.BackColor = config.CuloareFundal;
            labelTimp.BackColor = config.CuloareFundal;

            // setare culoare text pt butoane si label uri
            butonHintAleatoriu.ForeColor = Color.Black;
            butonHintSpecific.ForeColor = Color.Black;
            labelPuncte.ForeColor = Color.Black;
            labelTimp.ForeColor = Color.Black;

            // ajustare marime conform dim font
            int latimeAjustata = config.DimFont * 20;
            int inaltimeAjustata = config.DimFont * 10;

            butonHintAleatoriu.Size = new Size(latimeAjustata, inaltimeAjustata);
            butonHintSpecific.Size = new Size(latimeAjustata, inaltimeAjustata);
            labelPuncte.Size = new Size(latimeAjustata, inaltimeAjustata);
            labelTimp.Size = new Size(latimeAjustata, inaltimeAjustata);

            // repozitionare butoane si label uri
            butonHintSpecific.Location = new Point(p.Width - butonHintSpecific.Width - offsetButoaneHint, p.Height / 2);
            butonHintAleatoriu.Location = new Point(p.Width - butonHintAleatoriu.Width - offsetButoaneHint, (p.Height / 2) - butonHintAleatoriu.Height - 10);
            labelTimp.Location = new Point(20, 20);
            labelPuncte.Location = new Point(20, labelTimp.Bottom + 10);

            p.Invalidate(); 
        }
    } 
}

