namespace DodoPizza
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.sm25 = new System.Windows.Forms.RadioButton();
            this.sm30 = new System.Windows.Forms.RadioButton();
            this.sm20 = new System.Windows.Forms.RadioButton();
            this.sm35 = new System.Windows.Forms.RadioButton();
            this.moca = new System.Windows.Forms.CheckBox();
            this.bacon = new System.Windows.Forms.CheckBox();
            this.shrimps = new System.Windows.Forms.CheckBox();
            this.sauce = new System.Windows.Forms.CheckBox();
            this.pepperoni = new System.Windows.Forms.RadioButton();
            this.fromage = new System.Windows.Forms.RadioButton();
            this.meat = new System.Windows.Forms.RadioButton();
            this.mushrooms = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.calc = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.Skidka = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.BurlyWood;
            this.groupBox1.Controls.Add(this.mushrooms);
            this.groupBox1.Controls.Add(this.meat);
            this.groupBox1.Controls.Add(this.fromage);
            this.groupBox1.Controls.Add(this.pepperoni);
            this.groupBox1.Location = new System.Drawing.Point(49, 35);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox1.Size = new System.Drawing.Size(266, 157);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Тип пиццы";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Khaki;
            this.groupBox2.Controls.Add(this.shrimps);
            this.groupBox2.Controls.Add(this.bacon);
            this.groupBox2.Controls.Add(this.moca);
            this.groupBox2.Controls.Add(this.sauce);
            this.groupBox2.Location = new System.Drawing.Point(755, 21);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox2.Size = new System.Drawing.Size(266, 157);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Добавки";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.groupBox3.Controls.Add(this.sm35);
            this.groupBox3.Controls.Add(this.sm20);
            this.groupBox3.Controls.Add(this.sm30);
            this.groupBox3.Controls.Add(this.sm25);
            this.groupBox3.Location = new System.Drawing.Point(49, 235);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox3.Size = new System.Drawing.Size(266, 157);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Размер пиццы";
            // 
            // sm25
            // 
            this.sm25.AutoSize = true;
            this.sm25.Location = new System.Drawing.Point(28, 58);
            this.sm25.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.sm25.Name = "sm25";
            this.sm25.Size = new System.Drawing.Size(128, 23);
            this.sm25.TabIndex = 3;
            this.sm25.Text = "25 см | 515 руб";
            this.sm25.UseVisualStyleBackColor = true;
            // 
            // sm30
            // 
            this.sm30.AutoSize = true;
            this.sm30.Checked = true;
            this.sm30.Location = new System.Drawing.Point(28, 89);
            this.sm30.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.sm30.Name = "sm30";
            this.sm30.Size = new System.Drawing.Size(131, 23);
            this.sm30.TabIndex = 4;
            this.sm30.TabStop = true;
            this.sm30.Text = "30 см | 765 руб";
            this.sm30.UseVisualStyleBackColor = true;
            // 
            // sm20
            // 
            this.sm20.AutoSize = true;
            this.sm20.Location = new System.Drawing.Point(28, 27);
            this.sm20.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.sm20.Name = "sm20";
            this.sm20.Size = new System.Drawing.Size(131, 23);
            this.sm20.TabIndex = 0;
            this.sm20.Text = "20 см | 345 руб";
            this.sm20.UseVisualStyleBackColor = true;
            this.sm20.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // sm35
            // 
            this.sm35.AutoSize = true;
            this.sm35.Location = new System.Drawing.Point(28, 120);
            this.sm35.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.sm35.Name = "sm35";
            this.sm35.Size = new System.Drawing.Size(131, 23);
            this.sm35.TabIndex = 5;
            this.sm35.Text = "35 см | 945 руб";
            this.sm35.UseVisualStyleBackColor = true;
            // 
            // moca
            // 
            this.moca.AutoSize = true;
            this.moca.Location = new System.Drawing.Point(27, 55);
            this.moca.Name = "moca";
            this.moca.Size = new System.Drawing.Size(166, 23);
            this.moca.TabIndex = 1;
            this.moca.Text = "Моцарелла | 149 руб";
            this.moca.UseVisualStyleBackColor = true;
            // 
            // bacon
            // 
            this.bacon.AutoSize = true;
            this.bacon.Location = new System.Drawing.Point(27, 85);
            this.bacon.Name = "bacon";
            this.bacon.Size = new System.Drawing.Size(126, 23);
            this.bacon.TabIndex = 2;
            this.bacon.Text = "Бекон | 119 руб";
            this.bacon.UseVisualStyleBackColor = true;
            // 
            // shrimps
            // 
            this.shrimps.AutoSize = true;
            this.shrimps.Location = new System.Drawing.Point(27, 114);
            this.shrimps.Name = "shrimps";
            this.shrimps.Size = new System.Drawing.Size(155, 23);
            this.shrimps.TabIndex = 4;
            this.shrimps.Text = "Креветки | 299 руб";
            this.shrimps.UseVisualStyleBackColor = true;
            // 
            // sauce
            // 
            this.sauce.AutoSize = true;
            this.sauce.Location = new System.Drawing.Point(27, 26);
            this.sauce.Name = "sauce";
            this.sauce.Size = new System.Drawing.Size(174, 23);
            this.sauce.TabIndex = 0;
            this.sauce.Text = "Соус барбекю | 75 руб";
            this.sauce.UseVisualStyleBackColor = true;
            // 
            // pepperoni
            // 
            this.pepperoni.AutoSize = true;
            this.pepperoni.Checked = true;
            this.pepperoni.Location = new System.Drawing.Point(10, 27);
            this.pepperoni.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pepperoni.Name = "pepperoni";
            this.pepperoni.Size = new System.Drawing.Size(106, 23);
            this.pepperoni.TabIndex = 1;
            this.pepperoni.TabStop = true;
            this.pepperoni.Text = "Пепперони";
            this.pepperoni.UseVisualStyleBackColor = true;
            // 
            // fromage
            // 
            this.fromage.AutoSize = true;
            this.fromage.Location = new System.Drawing.Point(10, 58);
            this.fromage.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.fromage.Name = "fromage";
            this.fromage.Size = new System.Drawing.Size(75, 23);
            this.fromage.TabIndex = 2;
            this.fromage.Text = "Сырная";
            this.fromage.UseVisualStyleBackColor = true;
            // 
            // meat
            // 
            this.meat.AutoSize = true;
            this.meat.Location = new System.Drawing.Point(10, 89);
            this.meat.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.meat.Name = "meat";
            this.meat.Size = new System.Drawing.Size(115, 23);
            this.meat.TabIndex = 3;
            this.meat.Text = "Мясной микс";
            this.meat.UseVisualStyleBackColor = true;
            // 
            // mushrooms
            // 
            this.mushrooms.AutoSize = true;
            this.mushrooms.Location = new System.Drawing.Point(10, 120);
            this.mushrooms.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.mushrooms.Name = "mushrooms";
            this.mushrooms.Size = new System.Drawing.Size(140, 23);
            this.mushrooms.TabIndex = 4;
            this.mushrooms.Text = "Ветчина и грибы";
            this.mushrooms.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Comic Sans MS", 15F);
            this.button1.Location = new System.Drawing.Point(491, 450);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(107, 39);
            this.button1.TabIndex = 3;
            this.button1.Text = "Заказать";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.buttoncalc_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FloralWhite;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 15F);
            this.label1.Location = new System.Drawing.Point(706, 450);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 36);
            this.label1.TabIndex = 4;
            this.label1.Text = "К оплате:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FloralWhite;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 15F);
            this.label2.Location = new System.Drawing.Point(947, 450);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 36);
            this.label2.TabIndex = 5;
            this.label2.Text = "рублей";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // calc
            // 
            this.calc.Font = new System.Drawing.Font("Comic Sans MS", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.calc.Location = new System.Drawing.Point(825, 450);
            this.calc.Multiline = true;
            this.calc.Name = "calc";
            this.calc.Size = new System.Drawing.Size(116, 39);
            this.calc.TabIndex = 6;
            this.calc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button2
            // 
            this.button2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button2.BackgroundImage")));
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button2.Location = new System.Drawing.Point(811, 205);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(154, 142);
            this.button2.TabIndex = 7;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Snow;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 13F);
            this.label3.Location = new System.Drawing.Point(778, 350);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(243, 50);
            this.label3.TabIndex = 8;
            this.label3.Text = "Кликни на птичку, чтобы успокоить свои нервишки!";
            // 
            // Skidka
            // 
            this.Skidka.AutoSize = true;
            this.Skidka.BackColor = System.Drawing.Color.FloralWhite;
            this.Skidka.Font = new System.Drawing.Font("Comic Sans MS", 15F);
            this.Skidka.Location = new System.Drawing.Point(87, 432);
            this.Skidka.Name = "Skidka";
            this.Skidka.Size = new System.Drawing.Size(144, 32);
            this.Skidka.TabIndex = 9;
            this.Skidka.Text = "Скидка 20%";
            this.Skidka.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1062, 517);
            this.Controls.Add(this.Skidka);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.calc);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximumSize = new System.Drawing.Size(1078, 556);
            this.MinimumSize = new System.Drawing.Size(1078, 556);
            this.Name = "Form1";
            this.Text = "DoDo";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton sm20;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton sm25;
        private System.Windows.Forms.RadioButton sm30;
        private System.Windows.Forms.RadioButton mushrooms;
        private System.Windows.Forms.RadioButton meat;
        private System.Windows.Forms.RadioButton fromage;
        private System.Windows.Forms.RadioButton pepperoni;
        private System.Windows.Forms.CheckBox shrimps;
        private System.Windows.Forms.CheckBox bacon;
        private System.Windows.Forms.CheckBox moca;
        private System.Windows.Forms.CheckBox sauce;
        private System.Windows.Forms.RadioButton sm35;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox calc;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox Skidka;
    }
}

