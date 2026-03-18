namespace minut
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            sekundes = new TextBox();
            minutes = new TextBox();
            label3 = new Label();
            label2 = new Label();
            button_stop = new Button();
            button_start = new Button();
            liczbes = new Label();
            tabPage2 = new TabPage();
            resetto = new Button();
            button_stop2 = new Button();
            button_start2 = new Button();
            liczbes2 = new Label();
            timer2 = new System.Windows.Forms.Timer(components);
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // timer1
            // 
            
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(776, 426);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(sekundes);
            tabPage1.Controls.Add(minutes);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(button_stop);
            tabPage1.Controls.Add(button_start);
            tabPage1.Controls.Add(liczbes);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(768, 398);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Minutnik";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // sekundes
            // 
            sekundes.Font = new Font("Stencil", 9F);
            sekundes.Location = new Point(451, 252);
            sekundes.Name = "sekundes";
            sekundes.Size = new Size(100, 22);
            sekundes.TabIndex = 6;
            // 
            // minutes
            // 
            minutes.Font = new Font("Stencil", 9F);
            minutes.Location = new Point(185, 252);
            minutes.Name = "minutes";
            minutes.Size = new Size(100, 22);
            minutes.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 9F);
            label3.Location = new Point(451, 234);
            label3.Name = "label3";
            label3.Size = new Size(61, 14);
            label3.TabIndex = 4;
            label3.Text = "sekundy";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 9F);
            label2.Location = new Point(234, 235);
            label2.Name = "label2";
            label2.Size = new Size(51, 14);
            label2.TabIndex = 3;
            label2.Text = "minuty";
            // 
            // button_stop
            // 
            button_stop.Font = new Font("Stencil", 9F);
            button_stop.Location = new Point(451, 162);
            button_stop.Name = "button_stop";
            button_stop.Size = new Size(75, 23);
            button_stop.TabIndex = 2;
            button_stop.Text = "Stop";
            button_stop.UseVisualStyleBackColor = true;
            button_stop.Click += button_stop_Click;
            // 
            // button_start
            // 
            button_start.Font = new Font("Stencil", 9F);
            button_start.Location = new Point(210, 162);
            button_start.Name = "button_start";
            button_start.Size = new Size(75, 23);
            button_start.TabIndex = 1;
            button_start.Text = "Start";
            button_start.UseVisualStyleBackColor = true;
            button_start.Click += button_start_Click;
            // 
            // liczbes
            // 
            liczbes.AutoSize = true;
            liczbes.Font = new Font("Stencil", 60.25F);
            liczbes.Location = new Point(240, 3);
            liczbes.Name = "liczbes";
            liczbes.Size = new Size(254, 96);
            liczbes.TabIndex = 0;
            liczbes.Text = "00:00";
            liczbes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(resetto);
            tabPage2.Controls.Add(button_stop2);
            tabPage2.Controls.Add(button_start2);
            tabPage2.Controls.Add(liczbes2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(768, 398);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Stoper";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // resetto
            // 
            resetto.Location = new Point(454, 241);
            resetto.Name = "resetto";
            resetto.Size = new Size(75, 23);
            resetto.TabIndex = 3;
            resetto.Text = "Reset";
            resetto.UseVisualStyleBackColor = true;
            // 
            // button_stop2
            // 
            button_stop2.Location = new Point(347, 241);
            button_stop2.Name = "button_stop2";
            button_stop2.Size = new Size(75, 23);
            button_stop2.TabIndex = 2;
            button_stop2.Text = "Stop";
            button_stop2.UseVisualStyleBackColor = true;
            // 
            // button_start2
            // 
            button_start2.Location = new Point(242, 241);
            button_start2.Name = "button_start2";
            button_start2.Size = new Size(75, 23);
            button_start2.TabIndex = 1;
            button_start2.Text = "Start";
            button_start2.UseVisualStyleBackColor = true;
            // 
            // liczbes2
            // 
            liczbes2.AutoSize = true;
            liczbes2.Font = new Font("Stencil", 60F);
            liczbes2.Location = new Point(263, 27);
            liczbes2.Name = "liczbes2";
            liczbes2.Size = new Size(250, 95);
            liczbes2.TabIndex = 0;
            liczbes2.Text = "00:00";
            // 
            // timer2
            // 
            timer2.Tick += timer2_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TextBox sekundes;
        private TextBox minutes;
        private Label label3;
        private Label label2;
        private Button button_stop;
        private Button button_start;
        private Label liczbes;
        private TabPage tabPage2;
        private Label liczbes2;
        private Button button_stop2;
        private Button button_start2;
        private Button resetto;
        private System.Windows.Forms.Timer timer2;
    }
}
