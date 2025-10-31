
namespace janken
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.computer = new System.Windows.Forms.TextBox();
            this.judge = new System.Windows.Forms.TextBox();
            this.record = new System.Windows.Forms.TextBox();
            this.start = new System.Windows.Forms.Button();
            this.once_again = new System.Windows.Forms.Button();
            this.end = new System.Windows.Forms.Button();
            this.gu = new System.Windows.Forms.Button();
            this.tyoki = new System.Windows.Forms.Button();
            this.par = new System.Windows.Forms.Button();
            this.game = new System.Windows.Forms.Button();
            this.player = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 15F);
            this.label1.Location = new System.Drawing.Point(67, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "自分の手";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS UI Gothic", 15F);
            this.label2.Location = new System.Drawing.Point(595, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "コンピューターの手";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS UI Gothic", 15F);
            this.label3.Location = new System.Drawing.Point(359, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "勝敗";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS UI Gothic", 15F);
            this.label4.Location = new System.Drawing.Point(607, 261);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "戦績";
            // 
            // computer
            // 
            this.computer.Location = new System.Drawing.Point(618, 130);
            this.computer.MaximumSize = new System.Drawing.Size(100, 100);
            this.computer.MinimumSize = new System.Drawing.Size(100, 100);
            this.computer.Multiline = true;
            this.computer.Name = "computer";
            this.computer.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.computer.Size = new System.Drawing.Size(100, 100);
            this.computer.TabIndex = 5;
            this.computer.TextChanged += new System.EventHandler(this.computer_TextChanged);
            // 
            // judge
            // 
            this.judge.Location = new System.Drawing.Point(282, 73);
            this.judge.Multiline = true;
            this.judge.Name = "judge";
            this.judge.Size = new System.Drawing.Size(200, 30);
            this.judge.TabIndex = 6;
            this.judge.TextChanged += new System.EventHandler(this.judge_TextChanged);
            // 
            // record
            // 
            this.record.Location = new System.Drawing.Point(558, 297);
            this.record.Multiline = true;
            this.record.Name = "record";
            this.record.Size = new System.Drawing.Size(150, 121);
            this.record.TabIndex = 7;
            this.record.TextChanged += new System.EventHandler(this.record_TextChanged);
            // 
            // start
            // 
            this.start.Location = new System.Drawing.Point(3, 12);
            this.start.Name = "start";
            this.start.Size = new System.Drawing.Size(75, 23);
            this.start.TabIndex = 8;
            this.start.Text = "開始";
            this.start.UseVisualStyleBackColor = true;
            this.start.Click += new System.EventHandler(this.button1_Click);
            // 
            // once_again
            // 
            this.once_again.Location = new System.Drawing.Point(282, 223);
            this.once_again.Name = "once_again";
            this.once_again.Size = new System.Drawing.Size(75, 23);
            this.once_again.TabIndex = 9;
            this.once_again.Text = "もう一回";
            this.once_again.UseVisualStyleBackColor = true;
            this.once_again.Click += new System.EventHandler(this.once_again_Click);
            // 
            // end
            // 
            this.end.Location = new System.Drawing.Point(407, 223);
            this.end.Name = "end";
            this.end.Size = new System.Drawing.Size(75, 23);
            this.end.TabIndex = 10;
            this.end.Text = "終了";
            this.end.UseVisualStyleBackColor = true;
            this.end.Click += new System.EventHandler(this.end_Click);
            // 
            // gu
            // 
            this.gu.Location = new System.Drawing.Point(40, 236);
            this.gu.Name = "gu";
            this.gu.Size = new System.Drawing.Size(40, 23);
            this.gu.TabIndex = 11;
            this.gu.Text = "グー";
            this.gu.UseVisualStyleBackColor = true;
            this.gu.Click += new System.EventHandler(this.gu_Click);
            // 
            // tyoki
            // 
            this.tyoki.Location = new System.Drawing.Point(86, 236);
            this.tyoki.Name = "tyoki";
            this.tyoki.Size = new System.Drawing.Size(40, 23);
            this.tyoki.TabIndex = 12;
            this.tyoki.Text = "チョキ";
            this.tyoki.UseVisualStyleBackColor = true;
            this.tyoki.Click += new System.EventHandler(this.tyoki_Click);
            // 
            // par
            // 
            this.par.Location = new System.Drawing.Point(132, 236);
            this.par.Name = "par";
            this.par.Size = new System.Drawing.Size(40, 23);
            this.par.TabIndex = 13;
            this.par.Text = "パー";
            this.par.UseVisualStyleBackColor = true;
            this.par.Click += new System.EventHandler(this.par_Click);
            // 
            // game
            // 
            this.game.Location = new System.Drawing.Point(58, 386);
            this.game.Name = "game";
            this.game.Size = new System.Drawing.Size(75, 23);
            this.game.TabIndex = 14;
            this.game.Text = "勝負";
            this.game.UseVisualStyleBackColor = true;
            this.game.Click += new System.EventHandler(this.game_Click);
            // 
            // player
            // 
            this.player.Location = new System.Drawing.Point(58, 130);
            this.player.Multiline = true;
            this.player.Name = "player";
            this.player.Size = new System.Drawing.Size(100, 100);
            this.player.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.player);
            this.Controls.Add(this.game);
            this.Controls.Add(this.par);
            this.Controls.Add(this.tyoki);
            this.Controls.Add(this.gu);
            this.Controls.Add(this.end);
            this.Controls.Add(this.once_again);
            this.Controls.Add(this.start);
            this.Controls.Add(this.record);
            this.Controls.Add(this.judge);
            this.Controls.Add(this.computer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox computer;
        private System.Windows.Forms.TextBox judge;
        private System.Windows.Forms.TextBox record;
        private System.Windows.Forms.Button start;
        private System.Windows.Forms.Button once_again;
        private System.Windows.Forms.Button end;
        private System.Windows.Forms.Button gu;
        private System.Windows.Forms.Button tyoki;
        private System.Windows.Forms.Button par;
        private System.Windows.Forms.Button game;
        private System.Windows.Forms.TextBox player;
    }
}

