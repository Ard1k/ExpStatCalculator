using Microsoft.VisualBasic.Devices;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using Image = System.Drawing.Image;

namespace ExpStatCalculator
{
	public partial class MainWindow : Form
	{
		AppWorker _worker;
		float x1 = 0, y1 = 0, x2 = 0, y2 = 0;
		Bitmap _lastPreviewRaw = null;

		public MainWindow()
		{
			InitializeComponent();
			this.SetStyle(ControlStyles.ResizeRedraw, true); // this is to avoid visual artifacts
			_worker = new AppWorker(RefreshPreview);
		}

		private const int cGrip = 16;
		private const int cCaption = 32;
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 0x84)
			{
				Point pos = new Point(m.LParam.ToInt32());
				pos = this.PointToClient(pos);
				if (pos.Y < cCaption)
				{
					m.Result = (IntPtr)2;
					return;
				}

				if (pos.X >= this.ClientSize.Width - cGrip && pos.Y >= this.ClientSize.Height - cGrip)
				{
					m.Result = (IntPtr)17;
					return;
				}

				if (pos.X <= cGrip && pos.Y >= this.ClientSize.Height - cGrip)
				{
					m.Result = (IntPtr)16;
					return;
				}
			}
			base.WndProc(ref m);
		}

		private void MainWindow_Load(object sender, EventArgs e)
		{
			ScreenSelectCombo.DisplayMember = "Name";
			ScreenSelectCombo.ValueMember = "Id";

			int i = 0;
			do
			{
				var scr = Screen.AllScreens[i];
				ScreenSelectCombo.Items.Add(new ComboItem($"{scr.DeviceName} {(scr.Primary ? "Prim" : String.Empty)}", i));
				i++;
			} while (Screen.AllScreens.Length > i);
		}

		private void StartButton_Click(object sender, EventArgs e)
		{
			_worker.Start((ScreenSelectCombo.SelectedItem as ComboItem)?.Id ?? 0);
		}

		object _lock = new object();
		private void RefreshPreview(Bitmap bmp)
		{
			lock (_lock)
			{
				CapturePreview.Invoke(() =>
				{
					if (bmp == null && _lastPreviewRaw != null)
						bmp = _lastPreviewRaw;

					if (bmp == null)
						return;

					var bmp_copy = new Bitmap(bmp);
					if (_lastPreviewRaw != null)
						_lastPreviewRaw.Dispose();
					_lastPreviewRaw = new Bitmap(bmp_copy);

					Image prevImg = null;
					if (CapturePreview.Image != null)
						prevImg = CapturePreview.Image;

					var g = Graphics.FromImage(bmp_copy);
					var dim = ImageHelper.ComputeDimensions(bmp_copy, x1, y1, x2, y2);
					g.FillRectangle(new SolidBrush(Color.FromArgb(70, 0, 255, 0)), dim.X, dim.Y, dim.Width, dim.Height);
					CapturePreview.Image = bmp_copy;

					if (prevImg != null)
						prevImg.Dispose();
				});
			}
		}

		protected class ComboItem
		{
			public string Name { get; set; }
			public int Id { get; set; }


			public ComboItem(string name, int id)
			{
				Name = name;
				Id = id;
			}
		}

		private void ScreenSelectCombo_SelectedIndexChanged(object sender, EventArgs e)
		{
			_worker.UpdateDisplayIndex((ScreenSelectCombo.SelectedItem as ComboItem)?.Id ?? 0);
		}

		private void StopButton_Click(object sender, EventArgs e)
		{
			_worker.Stop();
		}

		private void CapturePreview_Click(object sender, EventArgs e)
		{
			if (e is MouseEventArgs mouse && sender is PictureBox picBox)
			{
				ProcessCaptureMouseClick(mouse.Button, (float)mouse.X / (float)picBox.Width, (float)mouse.Y / (float)picBox.Height);
			}
		}

		private void ProcessCaptureMouseClick(MouseButtons button, float percentX, float percentY)
		{
			if (button == MouseButtons.Left)
			{
				x1 = percentX;
				y1 = percentY;
			}
			else if (button == MouseButtons.Right)
			{
				x2 = percentX;
				y2 = percentY;
			}
			RefreshPreview(null);
			_worker.UpdateOcrBounds(x1, y1, x2, y2);
			//Debug.WriteLine($"X:{percentX} Y:{percentY}");
			//Debug.WriteLine($"X1:{x1} Y1:{y1} X2:{x2} Y2:{y2}");
		}

		const int _spacer = 9;

		private void MainWindow_Resize(object sender, EventArgs e)
		{
			CapturePreview.Width = this.Width - 24;
			CapturePreview.Height = this.Height - 120;

			StartButton.Width = this.Width / 6;
			StopButton.Width = this.Width / 6;
			ResetButton.Width = this.Width / 10;

			StartButton.Location = new Point(12, CapturePreview.Location.Y + CapturePreview.Height + _spacer);
			StopButton.Location = new Point(StartButton.Location.X + StartButton.Width + _spacer, StartButton.Location.Y);
			ResetButton.Location = new Point(StopButton.Location.X + StopButton.Width + _spacer, StopButton.Location.Y);
		}
	}
}
