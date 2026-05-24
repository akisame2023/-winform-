﻿namespace Calculator;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.txtDisplay = new System.Windows.Forms.TextBox();

        this.btnClear = new System.Windows.Forms.Button();
        this.btnLeftParen = new System.Windows.Forms.Button();
        this.btnRightParen = new System.Windows.Forms.Button();
        this.btnDivide = new System.Windows.Forms.Button();

        this.btn7 = new System.Windows.Forms.Button();
        this.btn8 = new System.Windows.Forms.Button();
        this.btn9 = new System.Windows.Forms.Button();
        this.btnMultiply = new System.Windows.Forms.Button();

        this.btn4 = new System.Windows.Forms.Button();
        this.btn5 = new System.Windows.Forms.Button();
        this.btn6 = new System.Windows.Forms.Button();
        this.btnSubtract = new System.Windows.Forms.Button();

        this.btn1 = new System.Windows.Forms.Button();
        this.btn2 = new System.Windows.Forms.Button();
        this.btn3 = new System.Windows.Forms.Button();
        this.btnAdd = new System.Windows.Forms.Button();

        this.btnNegate = new System.Windows.Forms.Button();
        this.btn0 = new System.Windows.Forms.Button();
        this.btnDecimal = new System.Windows.Forms.Button();
        this.btnEquals = new System.Windows.Forms.Button();

        this.btnPercent = new System.Windows.Forms.Button();
        this.btnBackspace = new System.Windows.Forms.Button();

        this.SuspendLayout();

        this.txtDisplay.Font = new System.Drawing.Font("Consolas", 20F, System.Drawing.FontStyle.Bold);
        this.txtDisplay.Location = new System.Drawing.Point(12, 12);
        this.txtDisplay.Name = "txtDisplay";
        this.txtDisplay.ReadOnly = true;
        this.txtDisplay.Size = new System.Drawing.Size(420, 38);
        this.txtDisplay.TabIndex = 0;
        this.txtDisplay.Text = "0";
        this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.txtDisplay.BackColor = System.Drawing.Color.White;

        int startY = 68;
        int btnWidth = 100;
        int btnHeight = 58;
        int gap = 5;
        int leftX = 12;

        this.btnClear.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnClear.Location = new System.Drawing.Point(leftX, startY);
        this.btnClear.Text = "C";
        this.btnClear.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnClear.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

        this.btnLeftParen.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnLeftParen.Location = new System.Drawing.Point(leftX + (btnWidth + gap), startY);
        this.btnLeftParen.Text = "(";
        this.btnLeftParen.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnLeftParen.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        this.btnLeftParen.Click += new System.EventHandler(this.BtnParen_Click);

        this.btnRightParen.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnRightParen.Location = new System.Drawing.Point(leftX + 2 * (btnWidth + gap), startY);
        this.btnRightParen.Text = ")";
        this.btnRightParen.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnRightParen.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        this.btnRightParen.Click += new System.EventHandler(this.BtnParen_Click);

        this.btnDivide.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnDivide.Location = new System.Drawing.Point(leftX + 3 * (btnWidth + gap), startY);
        this.btnDivide.Text = "÷";
        this.btnDivide.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnDivide.BackColor = System.Drawing.Color.FromArgb(255, 185, 60);
        this.btnDivide.Click += new System.EventHandler(this.BtnOperator_Click);

        int row2Y = startY + btnHeight + gap;
        SetupDigitButton(this.btn7, "7", leftX, row2Y, btnWidth, btnHeight);
        SetupDigitButton(this.btn8, "8", leftX + (btnWidth + gap), row2Y, btnWidth, btnHeight);
        SetupDigitButton(this.btn9, "9", leftX + 2 * (btnWidth + gap), row2Y, btnWidth, btnHeight);

        this.btnMultiply.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnMultiply.Location = new System.Drawing.Point(leftX + 3 * (btnWidth + gap), row2Y);
        this.btnMultiply.Text = "×";
        this.btnMultiply.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnMultiply.BackColor = System.Drawing.Color.FromArgb(255, 185, 60);
        this.btnMultiply.Click += new System.EventHandler(this.BtnOperator_Click);

        int row3Y = row2Y + btnHeight + gap;
        SetupDigitButton(this.btn4, "4", leftX, row3Y, btnWidth, btnHeight);
        SetupDigitButton(this.btn5, "5", leftX + (btnWidth + gap), row3Y, btnWidth, btnHeight);
        SetupDigitButton(this.btn6, "6", leftX + 2 * (btnWidth + gap), row3Y, btnWidth, btnHeight);

        this.btnSubtract.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnSubtract.Location = new System.Drawing.Point(leftX + 3 * (btnWidth + gap), row3Y);
        this.btnSubtract.Text = "−";
        this.btnSubtract.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnSubtract.BackColor = System.Drawing.Color.FromArgb(255, 185, 60);
        this.btnSubtract.Click += new System.EventHandler(this.BtnOperator_Click);

        int row4Y = row3Y + btnHeight + gap;
        SetupDigitButton(this.btn1, "1", leftX, row4Y, btnWidth, btnHeight);
        SetupDigitButton(this.btn2, "2", leftX + (btnWidth + gap), row4Y, btnWidth, btnHeight);
        SetupDigitButton(this.btn3, "3", leftX + 2 * (btnWidth + gap), row4Y, btnWidth, btnHeight);

        this.btnAdd.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnAdd.Location = new System.Drawing.Point(leftX + 3 * (btnWidth + gap), row4Y);
        this.btnAdd.Text = "+";
        this.btnAdd.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(255, 185, 60);
        this.btnAdd.Click += new System.EventHandler(this.BtnOperator_Click);

        int row5Y = row4Y + btnHeight + gap;

        this.btnNegate.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnNegate.Location = new System.Drawing.Point(leftX, row5Y);
        this.btnNegate.Text = "±";
        this.btnNegate.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnNegate.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        this.btnNegate.Click += new System.EventHandler(this.BtnNegate_Click);

        this.btn0.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btn0.Location = new System.Drawing.Point(leftX + (btnWidth + gap), row5Y);
        this.btn0.Text = "0";
        this.btn0.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btn0.BackColor = System.Drawing.Color.White;
        this.btn0.Click += new System.EventHandler(this.BtnDigit_Click);

        SetupDigitButton(this.btnDecimal, ".", leftX + 2 * (btnWidth + gap), row5Y, btnWidth, btnHeight);

        this.btnEquals.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnEquals.Location = new System.Drawing.Point(leftX + 3 * (btnWidth + gap), row5Y);
        this.btnEquals.Text = "=";
        this.btnEquals.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnEquals.BackColor = System.Drawing.Color.FromArgb(255, 185, 60);
        this.btnEquals.Click += new System.EventHandler(this.BtnEquals_Click);

        int row6Y = row5Y + btnHeight + gap;

        this.btnPercent.Size = new System.Drawing.Size(btnWidth, btnHeight);
        this.btnPercent.Location = new System.Drawing.Point(leftX, row6Y);
        this.btnPercent.Text = "%";
        this.btnPercent.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnPercent.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        this.btnPercent.Click += new System.EventHandler(this.BtnPercent_Click);

        this.btnBackspace.Size = new System.Drawing.Size(btnWidth * 3 + gap * 2, btnHeight);
        this.btnBackspace.Location = new System.Drawing.Point(leftX + (btnWidth + gap), row6Y);
        this.btnBackspace.Text = "⌫";
        this.btnBackspace.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        this.btnBackspace.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        this.btnBackspace.Click += new System.EventHandler(this.BtnBackspace_Click);

        this.ClientSize = new System.Drawing.Size(446, row6Y + btnHeight + 20);
        this.Text = "计算器";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.WhiteSmoke;

        this.Controls.Add(this.txtDisplay);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.btnLeftParen);
        this.Controls.Add(this.btnRightParen);
        this.Controls.Add(this.btnDivide);
        this.Controls.Add(this.btn7);
        this.Controls.Add(this.btn8);
        this.Controls.Add(this.btn9);
        this.Controls.Add(this.btnMultiply);
        this.Controls.Add(this.btn4);
        this.Controls.Add(this.btn5);
        this.Controls.Add(this.btn6);
        this.Controls.Add(this.btnSubtract);
        this.Controls.Add(this.btn1);
        this.Controls.Add(this.btn2);
        this.Controls.Add(this.btn3);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.btnNegate);
        this.Controls.Add(this.btn0);
        this.Controls.Add(this.btnDecimal);
        this.Controls.Add(this.btnEquals);
        this.Controls.Add(this.btnPercent);
        this.Controls.Add(this.btnBackspace);

        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void SetupDigitButton(System.Windows.Forms.Button btn, string text, int x, int y, int w, int h)
    {
        btn.Size = new System.Drawing.Size(w, h);
        btn.Location = new System.Drawing.Point(x, y);
        btn.Text = text;
        btn.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
        btn.BackColor = System.Drawing.Color.White;
        btn.Click += new System.EventHandler(this.BtnDigit_Click);
    }

    private System.Windows.Forms.TextBox txtDisplay;

    private System.Windows.Forms.Button btn0;
    private System.Windows.Forms.Button btn1;
    private System.Windows.Forms.Button btn2;
    private System.Windows.Forms.Button btn3;
    private System.Windows.Forms.Button btn4;
    private System.Windows.Forms.Button btn5;
    private System.Windows.Forms.Button btn6;
    private System.Windows.Forms.Button btn7;
    private System.Windows.Forms.Button btn8;
    private System.Windows.Forms.Button btn9;

    private System.Windows.Forms.Button btnDecimal;

    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnSubtract;
    private System.Windows.Forms.Button btnMultiply;
    private System.Windows.Forms.Button btnDivide;

    private System.Windows.Forms.Button btnEquals;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnNegate;
    private System.Windows.Forms.Button btnPercent;
    private System.Windows.Forms.Button btnLeftParen;
    private System.Windows.Forms.Button btnRightParen;
    private System.Windows.Forms.Button btnBackspace;
}
