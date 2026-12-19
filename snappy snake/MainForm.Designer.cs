namespace FundusScore
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.sshinfo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button6 = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.nextref = new System.Windows.Forms.Button();
            this.next10ref = new System.Windows.Forms.Button();
            this.lastref = new System.Windows.Forms.Button();
            this.last10ref = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.score_label = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.comment_label = new System.Windows.Forms.Label();
            this.help_bt = new System.Windows.Forms.Button();
            this.read_score_label = new System.Windows.Forms.Label();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button7 = new System.Windows.Forms.Button();
            this.sideBox1 = new System.Windows.Forms.PictureBox();
            this.sideBox2 = new System.Windows.Forms.PictureBox();
            this.sideBox3 = new System.Windows.Forms.PictureBox();
            this.sideBox4 = new System.Windows.Forms.PictureBox();
            this.sideBox5 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.sidelabel1 = new System.Windows.Forms.Label();
            this.sidelabel2 = new System.Windows.Forms.Label();
            this.sidelabel3 = new System.Windows.Forms.Label();
            this.sidelabel4 = new System.Windows.Forms.Label();
            this.sidelabel5 = new System.Windows.Forms.Label();
            this.button8 = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.your_label = new System.Windows.Forms.Label();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // sshinfo
            // 
            this.sshinfo.Location = new System.Drawing.Point(15, 845);
            this.sshinfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sshinfo.Multiline = true;
            this.sshinfo.Name = "sshinfo";
            this.sshinfo.ReadOnly = true;
            this.sshinfo.TabStop = false;
            this.sshinfo.Size = new System.Drawing.Size(853, 30);
            this.sshinfo.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(901, 540);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 15);
            this.label1.TabIndex = 17;
            this.label1.Text = "Type Score here";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 24F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(907, 15);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(306, 52);
            this.label2.TabIndex = 21;
            this.label2.Text = "FIQA labelling";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(16, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(640, 640);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(904, 116);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 49);
            this.button1.TabIndex = 24;
            this.button1.Text = "Find Not Scored";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1060, 116);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 49);
            this.button2.TabIndex = 25;
            this.button2.Text = "Next Not Scored";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(904, 174);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(139, 49);
            this.button3.TabIndex = 26;
            this.button3.Text = "Show Next";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1060, 174);
            this.button4.Margin = new System.Windows.Forms.Padding(4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(139, 49);
            this.button4.TabIndex = 27;
            this.button4.Text = "Show Last";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(1060, 231);
            this.button5.Margin = new System.Windows.Forms.Padding(4);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(139, 49);
            this.button5.TabIndex = 28;
            this.button5.Text = "search by name";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("SimSun", 16F);
            this.textBox2.Location = new System.Drawing.Point(901, 559);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(125, 38);
            this.textBox2.TabIndex = 30;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(909, 376);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 15);
            this.label4.TabIndex = 32;
            this.label4.Text = "Ref. Score : ";
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("SimSun", 12F);
            this.textBox3.Location = new System.Drawing.Point(904, 249);
            this.textBox3.Margin = new System.Windows.Forms.Padding(4);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(137, 30);
            this.textBox3.TabIndex = 33;
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button6.Location = new System.Drawing.Point(895, 644);
            this.button6.Margin = new System.Windows.Forms.Padding(4);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(256, 62);
            this.button6.TabIndex = 34;
            this.button6.Text = "Confirm";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Location = new System.Drawing.Point(897, 729);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(205, 19);
            this.checkBox1.TabIndex = 35;
            this.checkBox1.Text = "Fin next after confirm";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(1256, 15);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(560, 560);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 36;
            this.pictureBox2.TabStop = false;
            // 
            // nextref
            // 
            this.nextref.Location = new System.Drawing.Point(1261, 740);
            this.nextref.Margin = new System.Windows.Forms.Padding(4);
            this.nextref.Name = "nextref";
            this.nextref.Size = new System.Drawing.Size(139, 49);
            this.nextref.TabIndex = 37;
            this.nextref.Text = "Higher ref. img";
            this.nextref.UseVisualStyleBackColor = true;
            this.nextref.Click += new System.EventHandler(this.nextref_Click);
            // 
            // next10ref
            // 
            this.next10ref.Location = new System.Drawing.Point(1415, 740);
            this.next10ref.Margin = new System.Windows.Forms.Padding(4);
            this.next10ref.Name = "next10ref";
            this.next10ref.Size = new System.Drawing.Size(139, 49);
            this.next10ref.TabIndex = 38;
            this.next10ref.Text = "Higher 10";
            this.next10ref.UseVisualStyleBackColor = true;
            this.next10ref.Click += new System.EventHandler(this.next10ref_Click);
            // 
            // lastref
            // 
            this.lastref.Location = new System.Drawing.Point(1261, 805);
            this.lastref.Margin = new System.Windows.Forms.Padding(4);
            this.lastref.Name = "lastref";
            this.lastref.Size = new System.Drawing.Size(139, 49);
            this.lastref.TabIndex = 39;
            this.lastref.Text = "Lower ref. img";
            this.lastref.UseVisualStyleBackColor = true;
            this.lastref.Click += new System.EventHandler(this.lastref_Click);
            // 
            // last10ref
            // 
            this.last10ref.Location = new System.Drawing.Point(1415, 805);
            this.last10ref.Margin = new System.Windows.Forms.Padding(4);
            this.last10ref.Name = "last10ref";
            this.last10ref.Size = new System.Drawing.Size(139, 49);
            this.last10ref.TabIndex = 40;
            this.last10ref.Text = "Lower 10";
            this.last10ref.UseVisualStyleBackColor = true;
            this.last10ref.Click += new System.EventHandler(this.last10ref_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(1591, 744);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(318, 31);
            this.label3.TabIndex = 41;
            this.label3.Text = "Reference image    Score:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // score_label
            // 
            this.score_label.AutoSize = true;
            this.score_label.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold);
            this.score_label.Location = new System.Drawing.Point(1928, 744);
            this.score_label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.score_label.Name = "score_label";
            this.score_label.Size = new System.Drawing.Size(64, 31);
            this.score_label.TabIndex = 42;
            this.score_label.Text = "Null";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(1591, 794);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 31);
            this.label6.TabIndex = 43;
            this.label6.Text = "Comment: ";
            // 
            // comment_label
            // 
            this.comment_label.AutoSize = true;
            this.comment_label.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comment_label.Location = new System.Drawing.Point(1591, 826);
            this.comment_label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.comment_label.Name = "comment_label";
            this.comment_label.Size = new System.Drawing.Size(169, 31);
            this.comment_label.TabIndex = 44;
            this.comment_label.Text = "No Comment";
            // 
            // help_bt
            // 
            this.help_bt.Location = new System.Drawing.Point(1000, 71);
            this.help_bt.Margin = new System.Windows.Forms.Padding(4);
            this.help_bt.Name = "help_bt";
            this.help_bt.Size = new System.Drawing.Size(85, 34);
            this.help_bt.TabIndex = 45;
            this.help_bt.Text = "helps";
            this.help_bt.UseVisualStyleBackColor = true;
            this.help_bt.Click += new System.EventHandler(this.help_bt_Click);
            // 
            // read_score_label
            // 
            this.read_score_label.AutoSize = true;
            this.read_score_label.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.read_score_label.Location = new System.Drawing.Point(909, 394);
            this.read_score_label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.read_score_label.Name = "read_score_label";
            this.read_score_label.Size = new System.Drawing.Size(129, 31);
            this.read_score_label.TabIndex = 46;
            this.read_score_label.Text = "initializing";
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Checked = true;
            this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox2.Location = new System.Drawing.Point(897, 758);
            this.checkBox2.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(229, 19);
            this.checkBox2.TabIndex = 47;
            this.checkBox2.Text = "Update the num. of scored";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("SimSun", 10F);
            this.label5.Location = new System.Drawing.Point(985, 792);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 17);
            this.label5.TabIndex = 48;
            this.label5.Text = "Scored: NaN/NaN";
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(893, 785);
            this.button7.Margin = new System.Windows.Forms.Padding(4);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(85, 34);
            this.button7.TabIndex = 49;
            this.button7.Text = "Update";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // sideBox1
            // 
            this.sideBox1.Location = new System.Drawing.Point(2037, 11);
            this.sideBox1.Margin = new System.Windows.Forms.Padding(4);
            this.sideBox1.Name = "sideBox1";
            this.sideBox1.Size = new System.Drawing.Size(128, 128);
            this.sideBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.sideBox1.TabIndex = 50;
            this.sideBox1.TabStop = false;
            // 
            // sideBox2
            // 
            this.sideBox2.Location = new System.Drawing.Point(2037, 188);
            this.sideBox2.Margin = new System.Windows.Forms.Padding(4);
            this.sideBox2.Name = "sideBox2";
            this.sideBox2.Size = new System.Drawing.Size(128, 128);
            this.sideBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.sideBox2.TabIndex = 51;
            this.sideBox2.TabStop = false;
            // 
            // sideBox3
            // 
            this.sideBox3.Location = new System.Drawing.Point(2037, 364);
            this.sideBox3.Margin = new System.Windows.Forms.Padding(4);
            this.sideBox3.Name = "sideBox3";
            this.sideBox3.Size = new System.Drawing.Size(128, 128);
            this.sideBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.sideBox3.TabIndex = 52;
            this.sideBox3.TabStop = false;
            // 
            // sideBox4
            // 
            this.sideBox4.Location = new System.Drawing.Point(2037, 540);
            this.sideBox4.Margin = new System.Windows.Forms.Padding(4);
            this.sideBox4.Name = "sideBox4";
            this.sideBox4.Size = new System.Drawing.Size(128, 128);
            this.sideBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.sideBox4.TabIndex = 53;
            this.sideBox4.TabStop = false;
            // 
            // sideBox5
            // 
            this.sideBox5.Location = new System.Drawing.Point(2037, 716);
            this.sideBox5.Margin = new System.Windows.Forms.Padding(4);
            this.sideBox5.Name = "sideBox5";
            this.sideBox5.Size = new System.Drawing.Size(128, 128);
            this.sideBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.sideBox5.TabIndex = 54;
            this.sideBox5.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("SimSun", 10F);
            this.label7.Location = new System.Drawing.Point(2009, 440);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(25, 17);
            this.label7.TabIndex = 55;
            this.label7.Text = "→";
            // 
            // sidelabel1
            // 
            this.sidelabel1.AutoSize = true;
            this.sidelabel1.Font = new System.Drawing.Font("SimSun", 10F);
            this.sidelabel1.Location = new System.Drawing.Point(2228, 88);
            this.sidelabel1.Name = "sidelabel1";
            this.sidelabel1.Size = new System.Drawing.Size(25, 17);
            this.sidelabel1.TabIndex = 56;
            this.sidelabel1.Text = "→";
            // 
            // sidelabel2
            // 
            this.sidelabel2.AutoSize = true;
            this.sidelabel2.Font = new System.Drawing.Font("SimSun", 10F);
            this.sidelabel2.Location = new System.Drawing.Point(2228, 264);
            this.sidelabel2.Name = "sidelabel2";
            this.sidelabel2.Size = new System.Drawing.Size(25, 17);
            this.sidelabel2.TabIndex = 57;
            this.sidelabel2.Text = "→";
            // 
            // sidelabel3
            // 
            this.sidelabel3.AutoSize = true;
            this.sidelabel3.Font = new System.Drawing.Font("SimSun", 10F);
            this.sidelabel3.Location = new System.Drawing.Point(2228, 440);
            this.sidelabel3.Name = "sidelabel3";
            this.sidelabel3.Size = new System.Drawing.Size(25, 17);
            this.sidelabel3.TabIndex = 58;
            this.sidelabel3.Text = "→";
            // 
            // sidelabel4
            // 
            this.sidelabel4.AutoSize = true;
            this.sidelabel4.Font = new System.Drawing.Font("SimSun", 10F);
            this.sidelabel4.Location = new System.Drawing.Point(2228, 616);
            this.sidelabel4.Name = "sidelabel4";
            this.sidelabel4.Size = new System.Drawing.Size(25, 17);
            this.sidelabel4.TabIndex = 59;
            this.sidelabel4.Text = "→";
            // 
            // sidelabel5
            // 
            this.sidelabel5.AutoSize = true;
            this.sidelabel5.Font = new System.Drawing.Font("SimSun", 10F);
            this.sidelabel5.Location = new System.Drawing.Point(2228, 792);
            this.sidelabel5.Name = "sidelabel5";
            this.sidelabel5.Size = new System.Drawing.Size(25, 17);
            this.sidelabel5.TabIndex = 60;
            this.sidelabel5.Text = "→";
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(1060, 289);
            this.button8.Margin = new System.Windows.Forms.Padding(4);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(139, 49);
            this.button8.TabIndex = 61;
            this.button8.Text = "form csv";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(909, 440);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(262, 15);
            this.label8.TabIndex = 62;
            this.label8.Text = "Your score (-1 for not scored):";
            // 
            // your_label
            // 
            this.your_label.AutoSize = true;
            this.your_label.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.your_label.Location = new System.Drawing.Point(911, 455);
            this.your_label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.your_label.Name = "your_label";
            this.your_label.Size = new System.Drawing.Size(129, 31);
            this.your_label.TabIndex = 63;
            this.your_label.Text = "initializing";
            // 
            // radioButton1
            // 
            this.radioButton1.Location = new System.Drawing.Point(1055, 559);
            this.radioButton1.Margin = new System.Windows.Forms.Padding(4);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(127, 20);
            this.radioButton1.TabIndex = 64;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "1(good)";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.Location = new System.Drawing.Point(1055, 581);
            this.radioButton2.Margin = new System.Windows.Forms.Padding(4);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(156, 20);
            this.radioButton2.TabIndex = 65;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "2(usable)";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            this.radioButton3.Location = new System.Drawing.Point(1055, 602);
            this.radioButton3.Margin = new System.Windows.Forms.Padding(4);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(127, 20);
            this.radioButton3.TabIndex = 66;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "3(bad)";
            this.radioButton3.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1051, 540);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(167, 15);
            this.label9.TabIndex = 67;
            this.label9.Text = "Choose a level label";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2292, 885);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.radioButton3);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.your_label);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.sidelabel5);
            this.Controls.Add(this.sidelabel4);
            this.Controls.Add(this.sidelabel3);
            this.Controls.Add(this.sidelabel2);
            this.Controls.Add(this.sidelabel1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.sideBox5);
            this.Controls.Add(this.sideBox4);
            this.Controls.Add(this.sideBox3);
            this.Controls.Add(this.sideBox2);
            this.Controls.Add(this.sideBox1);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.read_score_label);
            this.Controls.Add(this.help_bt);
            this.Controls.Add(this.comment_label);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.score_label);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.last10ref);
            this.Controls.Add(this.lastref);
            this.Controls.Add(this.next10ref);
            this.Controls.Add(this.nextref);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.sshinfo);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "FundusMarking";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TextBox sshinfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button nextref;
        private System.Windows.Forms.Button next10ref;
        private System.Windows.Forms.Button lastref;
        private System.Windows.Forms.Button last10ref;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label score_label;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label comment_label;
        private System.Windows.Forms.Button help_bt;
        private System.Windows.Forms.Label read_score_label;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.PictureBox sideBox1;
        private System.Windows.Forms.PictureBox sideBox2;
        private System.Windows.Forms.PictureBox sideBox3;
        private System.Windows.Forms.PictureBox sideBox4;
        private System.Windows.Forms.PictureBox sideBox5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label sidelabel1;
        private System.Windows.Forms.Label sidelabel2;
        private System.Windows.Forms.Label sidelabel3;
        private System.Windows.Forms.Label sidelabel4;
        private System.Windows.Forms.Label sidelabel5;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label your_label;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.Label label9;
    }
}

