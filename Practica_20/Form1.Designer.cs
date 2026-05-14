namespace Practica_20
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
            this.pBFigur = new System.Windows.Forms.PictureBox();
            this.lblVid = new System.Windows.Forms.Label();
            this.lblForma = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pBFigur)).BeginInit();
            this.SuspendLayout();
            // 
            // pBFigur
            // 
            this.pBFigur.Location = new System.Drawing.Point(0, 0);
            this.pBFigur.Name = "pBFigur";
            this.pBFigur.Size = new System.Drawing.Size(801, 449);
            this.pBFigur.TabIndex = 0;
            this.pBFigur.TabStop = false;
            // 
            // lblVid
            // 
            this.lblVid.AutoSize = true;
            this.lblVid.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblVid.Location = new System.Drawing.Point(83, 402);
            this.lblVid.Name = "lblVid";
            this.lblVid.Size = new System.Drawing.Size(44, 22);
            this.lblVid.TabIndex = 1;
            this.lblVid.Text = "Вид";
            // 
            // lblForma
            // 
            this.lblForma.AutoSize = true;
            this.lblForma.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblForma.Location = new System.Drawing.Point(353, 402);
            this.lblForma.Name = "lblForma";
            this.lblForma.Size = new System.Drawing.Size(70, 22);
            this.lblForma.TabIndex = 2;
            this.lblForma.Text = "Форма";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblInfo.Location = new System.Drawing.Point(543, 402);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(123, 22);
            this.lblInfo.TabIndex = 3;
            this.lblInfo.Text = "Информация";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblForma);
            this.Controls.Add(this.lblVid);
            this.Controls.Add(this.pBFigur);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pBFigur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pBFigur;
        private System.Windows.Forms.Label lblVid;
        private System.Windows.Forms.Label lblForma;
        private System.Windows.Forms.Label lblInfo;
    }
}

