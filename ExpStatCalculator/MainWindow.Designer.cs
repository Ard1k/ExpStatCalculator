using Color = System.Drawing.Color;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
//using SizeF = System.Drawing.SizeF;

namespace ExpStatCalculator
{
	partial class MainWindow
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
			StartButton = new Button();
			ScreenSelectCombo = new ComboBox();
			CapturePreview = new PictureBox();
			StopButton = new Button();
			ResetButton = new Button();
			DisplayLabel = new Label();
			PreviewLabel = new Label();
			((System.ComponentModel.ISupportInitialize)CapturePreview).BeginInit();
			SuspendLayout();
			// 
			// StartButton
			// 
			StartButton.Location = new Point(12, 407);
			StartButton.Name = "StartButton";
			StartButton.Size = new Size(75, 23);
			StartButton.TabIndex = 0;
			StartButton.Text = "Start";
			StartButton.UseVisualStyleBackColor = true;
			StartButton.Click += StartButton_Click;
			// 
			// ScreenSelectCombo
			// 
			ScreenSelectCombo.FormattingEnabled = true;
			ScreenSelectCombo.Location = new Point(12, 30);
			ScreenSelectCombo.Name = "ScreenSelectCombo";
			ScreenSelectCombo.Size = new Size(121, 23);
			ScreenSelectCombo.TabIndex = 1;
			ScreenSelectCombo.SelectedIndexChanged += ScreenSelectCombo_SelectedIndexChanged;
			// 
			// CapturePreview
			// 
			CapturePreview.BackgroundImageLayout = ImageLayout.Stretch;
			CapturePreview.BorderStyle = BorderStyle.FixedSingle;
			CapturePreview.Location = new Point(12, 74);
			CapturePreview.Name = "CapturePreview";
			CapturePreview.Size = new Size(706, 327);
			CapturePreview.SizeMode = PictureBoxSizeMode.StretchImage;
			CapturePreview.TabIndex = 2;
			CapturePreview.TabStop = false;
			CapturePreview.Click += CapturePreview_Click;
			// 
			// StopButton
			// 
			StopButton.Location = new Point(93, 407);
			StopButton.Name = "StopButton";
			StopButton.Size = new Size(75, 23);
			StopButton.TabIndex = 3;
			StopButton.Text = "Stop";
			StopButton.UseVisualStyleBackColor = true;
			StopButton.Click += StopButton_Click;
			// 
			// ResetButton
			// 
			ResetButton.Location = new Point(174, 407);
			ResetButton.Name = "ResetButton";
			ResetButton.Size = new Size(75, 23);
			ResetButton.TabIndex = 4;
			ResetButton.Text = "Reset";
			ResetButton.UseVisualStyleBackColor = true;
			// 
			// DisplayLabel
			// 
			DisplayLabel.AutoSize = true;
			DisplayLabel.Location = new Point(12, 12);
			DisplayLabel.Name = "DisplayLabel";
			DisplayLabel.Size = new Size(86, 15);
			DisplayLabel.TabIndex = 5;
			DisplayLabel.Text = "Source display:";
			// 
			// PreviewLabel
			// 
			PreviewLabel.AutoSize = true;
			PreviewLabel.Location = new Point(12, 56);
			PreviewLabel.Name = "PreviewLabel";
			PreviewLabel.Size = new Size(96, 15);
			PreviewLabel.TabIndex = 6;
			PreviewLabel.Text = "Capture preview:";
			// 
			// MainWindow
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(64, 64, 64);
			ClientSize = new Size(730, 442);
			Controls.Add(PreviewLabel);
			Controls.Add(DisplayLabel);
			Controls.Add(ResetButton);
			Controls.Add(StopButton);
			Controls.Add(CapturePreview);
			Controls.Add(ScreenSelectCombo);
			Controls.Add(StartButton);
			FormBorderStyle = FormBorderStyle.None;
			Name = "MainWindow";
			Text = "Exp Statistics Calculator";
			Load += MainWindow_Load;
			Resize += MainWindow_Resize;
			((System.ComponentModel.ISupportInitialize)CapturePreview).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button StartButton;
		private ComboBox ScreenSelectCombo;
		private PictureBox CapturePreview;
		private Button StopButton;
		private Button ResetButton;
		private Label DisplayLabel;
		private Label PreviewLabel;
	}
}
