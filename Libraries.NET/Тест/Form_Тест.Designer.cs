namespace
Libraries.NET
{
	partial class Form_Тест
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
			Button_Выполнить = new Button();
			SplitContainer_Главный = new SplitContainer();
			TextBox_Сообщения = new TextBox();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Главный).BeginInit();
			SplitContainer_Главный.Panel1.SuspendLayout();
			SplitContainer_Главный.Panel2.SuspendLayout();
			SplitContainer_Главный.SuspendLayout();
			SuspendLayout();
			// 
			// Button_Выполнить
			// 
			Button_Выполнить.Location = new Point(250, 12);
			Button_Выполнить.Name = "Button_Выполнить";
			Button_Выполнить.Size = new Size(167, 34);
			Button_Выполнить.TabIndex = 0;
			Button_Выполнить.Text = "Выполнить";
			Button_Выполнить.UseVisualStyleBackColor = true;
			Button_Выполнить.Click += Button_Выполнить_Click;
			// 
			// SplitContainer_Главный
			// 
			SplitContainer_Главный.Dock = DockStyle.Fill;
			SplitContainer_Главный.FixedPanel = FixedPanel.Panel1;
			SplitContainer_Главный.IsSplitterFixed = true;
			SplitContainer_Главный.Location = new Point(0, 0);
			SplitContainer_Главный.Name = "SplitContainer_Главный";
			SplitContainer_Главный.Orientation = Orientation.Horizontal;
			// 
			// SplitContainer_Главный.Panel1
			// 
			SplitContainer_Главный.Panel1.Controls.Add(Button_Выполнить);
			// 
			// SplitContainer_Главный.Panel2
			// 
			SplitContainer_Главный.Panel2.Controls.Add(TextBox_Сообщения);
			SplitContainer_Главный.Panel2.Padding = new Padding(5);
			SplitContainer_Главный.Size = new Size(663, 426);
			SplitContainer_Главный.SplitterDistance = 51;
			SplitContainer_Главный.TabIndex = 1;
			// 
			// TextBox_Сообщения
			// 
			TextBox_Сообщения.Dock = DockStyle.Fill;
			TextBox_Сообщения.Location = new Point(5, 5);
			TextBox_Сообщения.MaxLength = 3276700;
			TextBox_Сообщения.Multiline = true;
			TextBox_Сообщения.Name = "TextBox_Сообщения";
			TextBox_Сообщения.ReadOnly = true;
			TextBox_Сообщения.ScrollBars = ScrollBars.Vertical;
			TextBox_Сообщения.Size = new Size(653, 361);
			TextBox_Сообщения.TabIndex = 0;
			// 
			// Form_Тест
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(663, 426);
			Controls.Add(SplitContainer_Главный);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			Margin = new Padding(4, 3, 4, 3);
			Name = "Form_Тест";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Libraries.NET - Тест";
			SplitContainer_Главный.Panel1.ResumeLayout(false);
			SplitContainer_Главный.Panel2.ResumeLayout(false);
			SplitContainer_Главный.Panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Главный).EndInit();
			SplitContainer_Главный.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private Button Button_Выполнить;
		private SplitContainer SplitContainer_Главный;
		private TextBox TextBox_Сообщения;
	}
}