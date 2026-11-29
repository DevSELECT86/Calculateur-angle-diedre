// Decompiled with JetBrains decompiler
// Type: WindowsFormsApplication1.Form1
// Assembly: Angle dièdre, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C9960029-A76A-4860-9BBE-DE5AAAC5FCE7
// Assembly location: O:\98_Conception-CAO\6-Logiciels maison pour préparateurs\Angle dièdre\Angle dièdre.exe

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApplication1.Properties;


namespace WindowsFormsApplication1
{
  public class Form1 : Form
  {
    private IContainer components;
    private TextBox A;
    private Label label1;
    private Label label2;
    private TextBox B;
    private Label label3;
    private TextBox C;
    private Label label4;
    private TextBox F;
    private Label label5;
    private TextBox E;
    private Label label6;
    private TextBox D;
    private Label label7;
    private TextBox I;
    private Label label8;
    private TextBox H;
    private Label label9;
    private TextBox G;
    private Panel panel1;
    private Panel panel2;
    private Panel panel3;
    private Label label10;
    private Label label11;
    private Label label12;
    private Button button1;
    private TextBox resultat;
    private PictureBox pictureBox1;
    private Label label14;
    private TextBox NormeAB;
    private Label label15;
    private TextBox NormeAC;
    private Label label16;
    private TextBox NormeAD;
    private Label label17;
    private Label label18;
    private Button button2;
    private Label label13;

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.A = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.B = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.C = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.F = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.E = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.D = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.I = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.H = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.G = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.NormeAB = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.NormeAC = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.NormeAD = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.resultat = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // A
            // 
            this.A.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A.Location = new System.Drawing.Point(26, 6);
            this.A.Margin = new System.Windows.Forms.Padding(2);
            this.A.Name = "A";
            this.A.Size = new System.Drawing.Size(61, 19);
            this.A.TabIndex = 0;
            this.A.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(2, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "X :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(91, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(23, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Y :";
            // 
            // B
            // 
            this.B.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B.Location = new System.Drawing.Point(115, 6);
            this.B.Margin = new System.Windows.Forms.Padding(2);
            this.B.Name = "B";
            this.B.Size = new System.Drawing.Size(61, 19);
            this.B.TabIndex = 2;
            this.B.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(180, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Z :";
            // 
            // C
            // 
            this.C.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C.Location = new System.Drawing.Point(204, 6);
            this.C.Margin = new System.Windows.Forms.Padding(2);
            this.C.Name = "C";
            this.C.Size = new System.Drawing.Size(61, 19);
            this.C.TabIndex = 4;
            this.C.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(180, 9);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Z :";
            // 
            // F
            // 
            this.F.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.F.ForeColor = System.Drawing.Color.Red;
            this.F.Location = new System.Drawing.Point(204, 6);
            this.F.Margin = new System.Windows.Forms.Padding(2);
            this.F.Name = "F";
            this.F.Size = new System.Drawing.Size(61, 19);
            this.F.TabIndex = 10;
            this.F.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(91, 9);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(23, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Y :";
            // 
            // E
            // 
            this.E.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E.ForeColor = System.Drawing.Color.Red;
            this.E.Location = new System.Drawing.Point(115, 6);
            this.E.Margin = new System.Windows.Forms.Padding(2);
            this.E.Name = "E";
            this.E.Size = new System.Drawing.Size(61, 19);
            this.E.TabIndex = 8;
            this.E.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(2, 9);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(23, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "X :";
            // 
            // D
            // 
            this.D.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D.ForeColor = System.Drawing.Color.Red;
            this.D.Location = new System.Drawing.Point(26, 6);
            this.D.Margin = new System.Windows.Forms.Padding(2);
            this.D.Name = "D";
            this.D.Size = new System.Drawing.Size(61, 19);
            this.D.TabIndex = 6;
            this.D.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(180, 9);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(23, 13);
            this.label7.TabIndex = 17;
            this.label7.Text = "Z :";
            // 
            // I
            // 
            this.I.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.I.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.I.Location = new System.Drawing.Point(204, 5);
            this.I.Margin = new System.Windows.Forms.Padding(2);
            this.I.Name = "I";
            this.I.Size = new System.Drawing.Size(61, 19);
            this.I.TabIndex = 16;
            this.I.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(91, 9);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(23, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Y :";
            // 
            // H
            // 
            this.H.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.H.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.H.Location = new System.Drawing.Point(115, 6);
            this.H.Margin = new System.Windows.Forms.Padding(2);
            this.H.Name = "H";
            this.H.Size = new System.Drawing.Size(61, 19);
            this.H.TabIndex = 14;
            this.H.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(2, 9);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(23, 13);
            this.label9.TabIndex = 13;
            this.label9.Text = "X :";
            // 
            // G
            // 
            this.G.BackColor = System.Drawing.SystemColors.Window;
            this.G.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.G.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.G.Location = new System.Drawing.Point(26, 5);
            this.G.Margin = new System.Windows.Forms.Padding(2);
            this.G.Name = "G";
            this.G.Size = new System.Drawing.Size(61, 19);
            this.G.TabIndex = 12;
            this.G.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // panel1
            // 
            this.panel1.AccessibleDescription = "";
            this.panel1.AccessibleName = "";
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.NormeAB);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.A);
            this.panel1.Controls.Add(this.B);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.C);
            this.panel1.Location = new System.Drawing.Point(11, 29);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(443, 33);
            this.panel1.TabIndex = 18;
            this.panel1.Tag = "";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(283, 9);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(74, 13);
            this.label14.TabIndex = 7;
            this.label14.Text = "Norme AB =";
            // 
            // NormeAB
            // 
            this.NormeAB.Enabled = false;
            this.NormeAB.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NormeAB.Location = new System.Drawing.Point(365, 6);
            this.NormeAB.Margin = new System.Windows.Forms.Padding(2);
            this.NormeAB.Name = "NormeAB";
            this.NormeAB.ReadOnly = true;
            this.NormeAB.Size = new System.Drawing.Size(61, 19);
            this.NormeAB.TabIndex = 6;
            this.NormeAB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.NormeAC);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.D);
            this.panel2.Controls.Add(this.E);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.F);
            this.panel2.Location = new System.Drawing.Point(9, 89);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(446, 33);
            this.panel2.TabIndex = 19;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label15.Location = new System.Drawing.Point(283, 9);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(74, 13);
            this.label15.TabIndex = 13;
            this.label15.Text = "Norme AC =";
            // 
            // NormeAC
            // 
            this.NormeAC.Enabled = false;
            this.NormeAC.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NormeAC.ForeColor = System.Drawing.Color.Red;
            this.NormeAC.Location = new System.Drawing.Point(365, 6);
            this.NormeAC.Margin = new System.Windows.Forms.Padding(2);
            this.NormeAC.Name = "NormeAC";
            this.NormeAC.ReadOnly = true;
            this.NormeAC.Size = new System.Drawing.Size(61, 19);
            this.NormeAC.TabIndex = 12;
            this.NormeAC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label16);
            this.panel3.Controls.Add(this.NormeAD);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.G);
            this.panel3.Controls.Add(this.H);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.I);
            this.panel3.Location = new System.Drawing.Point(9, 149);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(446, 33);
            this.panel3.TabIndex = 20;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(283, 9);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(75, 13);
            this.label16.TabIndex = 19;
            this.label16.Text = "Norme AD =";
            // 
            // NormeAD
            // 
            this.NormeAD.Enabled = false;
            this.NormeAD.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NormeAD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.NormeAD.Location = new System.Drawing.Point(365, 6);
            this.NormeAD.Margin = new System.Windows.Forms.Padding(2);
            this.NormeAD.Name = "NormeAD";
            this.NormeAD.ReadOnly = true;
            this.NormeAD.Size = new System.Drawing.Size(61, 19);
            this.NormeAD.TabIndex = 18;
            this.NormeAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(9, 9);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(119, 13);
            this.label10.TabIndex = 21;
            this.label10.Text = "Vecteur AB (pivot) :";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(9, 69);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 13);
            this.label11.TabIndex = 22;
            this.label11.Text = "Vecteur AC :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(9, 129);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(80, 13);
            this.label12.TabIndex = 23;
            this.label12.Text = "Vecteur AD :";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button1.Location = new System.Drawing.Point(112, 192);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(184, 50);
            this.button1.TabIndex = 24;
            this.button1.Text = "Calculer l\'angle de pliage et les normes";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // resultat
            // 
            this.resultat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultat.Location = new System.Drawing.Point(372, 207);
            this.resultat.Margin = new System.Windows.Forms.Padding(2);
            this.resultat.Name = "resultat";
            this.resultat.ReadOnly = true;
            this.resultat.Size = new System.Drawing.Size(58, 22);
            this.resultat.TabIndex = 25;
            this.resultat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.resultat.TextChanged += new System.EventHandler(this.resultat_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApplication1.Properties.Resources._11;
            this.pictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pictureBox1.Location = new System.Drawing.Point(8, 249);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(446, 243);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 26;
            this.pictureBox1.TabStop = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(430, 201);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(14, 17);
            this.label13.TabIndex = 27;
            this.label13.Text = "°";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label17.Location = new System.Drawing.Point(300, 207);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(70, 20);
            this.label17.TabIndex = 28;
            this.label17.Text = "Angle =";
            // 
            // label18
            // 
            this.label18.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label18.Enabled = false;
            this.label18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label18.Location = new System.Drawing.Point(176, 499);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(332, 34);
            this.label18.TabIndex = 29;
            this.label18.Text = "par  Romu  pour  Steco Ind.";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label18.UseCompatibleTextRendering = true;
            this.label18.UseMnemonic = false;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button2.Location = new System.Drawing.Point(8, 192);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 50);
            this.button2.TabIndex = 30;
            this.button2.Text = "Remise à 0";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(459, 533);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.resultat);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Angle dièdre v2.2";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    public Form1() => this.InitializeComponent();

    private void label1_Click(object sender, EventArgs e)
    {
    }

    private void label10_Click(object sender, EventArgs e)
    {
    }

    private void TbAmount_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar != '.')
        return;
      e.KeyChar = ',';
    }

    private void button1_Click(object sender, EventArgs e)
    {
      if (this.A.Text != "" && this.B.Text != "" && this.C.Text != "" && this.D.Text != "" && this.E.Text != "" && this.F.Text != "" && this.G.Text != "" && this.H.Text != "" && this.I.Text != "")
      {
        Decimal num1 = Convert.ToDecimal(this.A.Text.Replace('.', ','));
        Decimal num2 = Convert.ToDecimal(this.B.Text.Replace('.', ','));
        Decimal num3 = Convert.ToDecimal(this.C.Text.Replace('.', ','));
        Decimal num4 = Convert.ToDecimal(this.D.Text.Replace('.', ','));
        Decimal num5 = Convert.ToDecimal(this.E.Text.Replace('.', ','));
        Decimal num6 = Convert.ToDecimal(this.F.Text.Replace('.', ','));
        Decimal num7 = Convert.ToDecimal(this.G.Text.Replace('.', ','));
        Decimal num8 = Convert.ToDecimal(this.H.Text.Replace('.', ','));
        Decimal num9 = Convert.ToDecimal(this.I.Text.Replace('.', ','));
        this.NormeAB.Text = Math.Round(Math.Sqrt((double) (num1 * num1 + num2 * num2 + num3 * num3)), 1).ToString();
        this.NormeAC.Text = Math.Round(Math.Sqrt((double) (num4 * num4 + num5 * num5 + num6 * num6)), 1).ToString();
        this.NormeAD.Text = Math.Round(Math.Sqrt((double) (num7 * num7 + num8 * num8 + num9 * num9)), 1).ToString();
        double num10 = (double) (num1 * num5 - num2 * num4);
        double num11 = (double) (num2 * num6 - num3 * num5);
        double num12 = (double) (num3 * num4 - num1 * num6);
        double num13 = (double) (num1 * num8 - num2 * num7);
        double num14 = (double) (num2 * num9 - num3 * num8);
        double num15 = (double) (num3 * num7 - num1 * num9);
        Decimal num16 = (Decimal) Math.Sqrt(num10 * num10 + num12 * num12 + num11 * num11);
        Decimal num17 = (Decimal) Math.Sqrt(num13 * num13 + num14 * num14 + num15 * num15);
        this.resultat.Text = Convert.ToString(Math.Round(Math.Acos((double) (Decimal) (num10 * num13 + num14 * num11 + num12 * num15) / ((double) num16 * (double) num17)) * 180.0 / Math.PI, 2));
      }
      else
      {
        int num = (int) MessageBox.Show("Remplir toutes les cases !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      }
    }

    private void panel3_Paint(object sender, PaintEventArgs e)
    {
    }

    private void button2_Click(object sender, EventArgs e)
    {
      this.A.Text = "";
      this.B.Text = "";
      this.C.Text = "";
      this.D.Text = "";
      this.E.Text = "";
      this.F.Text = "";
      this.G.Text = "";
      this.H.Text = "";
      this.I.Text = "";
      this.resultat.Text = "";
      this.NormeAB.Text = "";
      this.NormeAC.Text = "";
      this.NormeAD.Text = "";
    }

    private void resultat_TextChanged(object sender, EventArgs e)
    {
    }
  }
}
