namespace TextEditor
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.rtxtMain = new System.Windows.Forms.RichTextBox();
            this.pnlFindReplace = new System.Windows.Forms.Panel();
            this.btnReplaceAll = new System.Windows.Forms.Button();
            this.btnReplace = new System.Windows.Forms.Button();
            this.txtReplace = new System.Windows.Forms.TextBox();
            this.lblReplace = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.lblFind = new System.Windows.Forms.Label();
            this.lblMatchesFoundText = new System.Windows.Forms.Label();
            this.lblMatchesFound = new System.Windows.Forms.Label();
            this.lblCurrentMatchText = new System.Windows.Forms.Label();
            this.lblCurrentMatch = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.pnlFindReplace.SuspendLayout();
            this.SuspendLayout();
            // 
            // rtxtMain
            // 
            this.rtxtMain.BackColor = System.Drawing.Color.Black;
            this.rtxtMain.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtxtMain.ForeColor = System.Drawing.Color.White;
            this.rtxtMain.Location = new System.Drawing.Point(55, 32);
            this.rtxtMain.Name = "rtxtMain";
            this.rtxtMain.Size = new System.Drawing.Size(765, 317);
            this.rtxtMain.TabIndex = 0;
            this.rtxtMain.Text = "";
            // 
            // pnlFindReplace
            // 
            this.pnlFindReplace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(46)))));
            this.pnlFindReplace.Controls.Add(this.btnReplaceAll);
            this.pnlFindReplace.Controls.Add(this.btnReplace);
            this.pnlFindReplace.Controls.Add(this.txtReplace);
            this.pnlFindReplace.Controls.Add(this.lblReplace);
            this.pnlFindReplace.Controls.Add(this.txtFind);
            this.pnlFindReplace.Controls.Add(this.lblFind);
            this.pnlFindReplace.Location = new System.Drawing.Point(55, 368);
            this.pnlFindReplace.Name = "pnlFindReplace";
            this.pnlFindReplace.Size = new System.Drawing.Size(453, 246);
            this.pnlFindReplace.TabIndex = 1;
            // 
            // btnReplaceAll
            // 
            this.btnReplaceAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(116)))), ((int)(((byte)(77)))));
            this.btnReplaceAll.Location = new System.Drawing.Point(236, 176);
            this.btnReplaceAll.Name = "btnReplaceAll";
            this.btnReplaceAll.Size = new System.Drawing.Size(167, 40);
            this.btnReplaceAll.TabIndex = 5;
            this.btnReplaceAll.Text = "Replace All";
            this.btnReplaceAll.UseVisualStyleBackColor = false;
            // 
            // btnReplace
            // 
            this.btnReplace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(61)))), ((int)(((byte)(104)))));
            this.btnReplace.Location = new System.Drawing.Point(45, 176);
            this.btnReplace.Name = "btnReplace";
            this.btnReplace.Size = new System.Drawing.Size(167, 40);
            this.btnReplace.TabIndex = 4;
            this.btnReplace.Text = "Replace";
            this.btnReplace.UseVisualStyleBackColor = false;
            // 
            // txtReplace
            // 
            this.txtReplace.Location = new System.Drawing.Point(89, 104);
            this.txtReplace.Multiline = true;
            this.txtReplace.Name = "txtReplace";
            this.txtReplace.Size = new System.Drawing.Size(314, 44);
            this.txtReplace.TabIndex = 3;
            // 
            // lblReplace
            // 
            this.lblReplace.Location = new System.Drawing.Point(15, 114);
            this.lblReplace.Name = "lblReplace";
            this.lblReplace.Size = new System.Drawing.Size(64, 25);
            this.lblReplace.TabIndex = 2;
            this.lblReplace.Text = "Replace";
            this.lblReplace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(89, 39);
            this.txtFind.Multiline = true;
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(314, 44);
            this.txtFind.TabIndex = 1;
            // 
            // lblFind
            // 
            this.lblFind.Location = new System.Drawing.Point(15, 48);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(40, 25);
            this.lblFind.TabIndex = 0;
            this.lblFind.Text = "Find";
            this.lblFind.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMatchesFoundText
            // 
            this.lblMatchesFoundText.BackColor = System.Drawing.Color.Transparent;
            this.lblMatchesFoundText.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatchesFoundText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(164)))), ((int)(((byte)(65)))));
            this.lblMatchesFoundText.Location = new System.Drawing.Point(558, 405);
            this.lblMatchesFoundText.Name = "lblMatchesFoundText";
            this.lblMatchesFoundText.Size = new System.Drawing.Size(250, 44);
            this.lblMatchesFoundText.TabIndex = 2;
            this.lblMatchesFoundText.Text = "Matches Found";
            // 
            // lblMatchesFound
            // 
            this.lblMatchesFound.BackColor = System.Drawing.Color.Transparent;
            this.lblMatchesFound.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatchesFound.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(164)))), ((int)(((byte)(65)))));
            this.lblMatchesFound.Location = new System.Drawing.Point(554, 431);
            this.lblMatchesFound.Name = "lblMatchesFound";
            this.lblMatchesFound.Size = new System.Drawing.Size(66, 44);
            this.lblMatchesFound.TabIndex = 3;
            this.lblMatchesFound.Text = "0";
            // 
            // lblCurrentMatchText
            // 
            this.lblCurrentMatchText.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentMatchText.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentMatchText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(164)))), ((int)(((byte)(65)))));
            this.lblCurrentMatchText.Location = new System.Drawing.Point(558, 500);
            this.lblCurrentMatchText.Name = "lblCurrentMatchText";
            this.lblCurrentMatchText.Size = new System.Drawing.Size(250, 44);
            this.lblCurrentMatchText.TabIndex = 4;
            this.lblCurrentMatchText.Text = "Current Match";
            // 
            // lblCurrentMatch
            // 
            this.lblCurrentMatch.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentMatch.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentMatch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(164)))), ((int)(((byte)(65)))));
            this.lblCurrentMatch.Location = new System.Drawing.Point(554, 529);
            this.lblCurrentMatch.Name = "lblCurrentMatch";
            this.lblCurrentMatch.Size = new System.Drawing.Size(147, 44);
            this.lblCurrentMatch.TabIndex = 5;
            this.lblCurrentMatch.Text = "0 / 0";
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(14)))), ((int)(((byte)(24)))));
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(745, 416);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(75, 59);
            this.btnNext.TabIndex = 6;
            this.btnNext.Text = "▲";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // btnPrev
            // 
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(14)))), ((int)(((byte)(24)))));
            this.btnPrev.ForeColor = System.Drawing.Color.White;
            this.btnPrev.Location = new System.Drawing.Point(745, 500);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(75, 59);
            this.btnPrev.TabIndex = 7;
            this.btnPrev.Text = "▼";
            this.btnPrev.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(882, 653);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lblCurrentMatch);
            this.Controls.Add(this.lblCurrentMatchText);
            this.Controls.Add(this.lblMatchesFound);
            this.Controls.Add(this.lblMatchesFoundText);
            this.Controls.Add(this.pnlFindReplace);
            this.Controls.Add(this.rtxtMain);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Find & Replace";
            this.pnlFindReplace.ResumeLayout(false);
            this.pnlFindReplace.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtxtMain;
        private System.Windows.Forms.Panel pnlFindReplace;
        private System.Windows.Forms.TextBox txtReplace;
        private System.Windows.Forms.Label lblReplace;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.Button btnReplaceAll;
        private System.Windows.Forms.Button btnReplace;
        private System.Windows.Forms.Label lblMatchesFoundText;
        private System.Windows.Forms.Label lblMatchesFound;
        private System.Windows.Forms.Label lblCurrentMatchText;
        private System.Windows.Forms.Label lblCurrentMatch;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrev;
    }
}

