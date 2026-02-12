namespace UINSwitchere;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
        textBox1 = new System.Windows.Forms.TextBox();
        textBox2 = new System.Windows.Forms.TextBox();
        button3 = new System.Windows.Forms.Button();
        textBox3 = new System.Windows.Forms.TextBox();
        button4 = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(12, 12);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(86, 23);
        button1.TabIndex = 0;
        button1.Text = "Мой склад*";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Location = new System.Drawing.Point(12, 82);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(86, 23);
        button2.TabIndex = 1;
        button2.Text = "1С*";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // contextMenuStrip1
        // 
        contextMenuStrip1.Name = "contextMenuStrip1";
        contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(12, 41);
        textBox1.Name = "textBox1";
        textBox1.ReadOnly = true;
        textBox1.Size = new System.Drawing.Size(389, 23);
        textBox1.TabIndex = 2;
        // 
        // textBox2
        // 
        textBox2.Location = new System.Drawing.Point(12, 111);
        textBox2.Name = "textBox2";
        textBox2.ReadOnly = true;
        textBox2.Size = new System.Drawing.Size(389, 23);
        textBox2.TabIndex = 3;
        // 
        // button3
        // 
        button3.Location = new System.Drawing.Point(12, 257);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(156, 23);
        button3.TabIndex = 4;
        button3.Text = "Обработать";
        button3.UseVisualStyleBackColor = true;
        button3.Click += button3_Click;
        // 
        // textBox3
        // 
        textBox3.Location = new System.Drawing.Point(12, 189);
        textBox3.Name = "textBox3";
        textBox3.ReadOnly = true;
        textBox3.Size = new System.Drawing.Size(389, 23);
        textBox3.TabIndex = 6;
        // 
        // button4
        // 
        button4.Location = new System.Drawing.Point(12, 160);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(86, 23);
        button4.TabIndex = 5;
        button4.Text = "Доп ссылки";
        button4.UseVisualStyleBackColor = true;
        button4.Click += button4_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(455, 292);
        Controls.Add(textBox3);
        Controls.Add(button4);
        Controls.Add(button3);
        Controls.Add(textBox2);
        Controls.Add(textBox1);
        Controls.Add(button2);
        Controls.Add(button1);
        Text = "Form1";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.TextBox textBox3;
    private System.Windows.Forms.Button button4;

    private System.Windows.Forms.Button button3;

    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.TextBox textBox2;

    private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;

    #endregion
}