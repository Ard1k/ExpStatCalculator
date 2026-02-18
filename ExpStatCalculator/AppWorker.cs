using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Linq;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Threading.Tasks;
using Tesseract;
//using Rectangle = System.Drawing.Rectangle;

namespace ExpStatCalculator
{
	internal class AppWorker
	{
		object _lock = new object();
		private CancellationTokenSource _tokenSource;
		private CancellationToken _token;
		private Action<Bitmap> _refreshPreview;
		private bool _isRunning = false;
		private int _displayIndex = 0;
		float x1 = 0, y1 = 0, x2 = 0, y2 = 0;

		public AppWorker(Action<Bitmap> refreshPreview)
		{
			_refreshPreview = refreshPreview;
		}

		#region public
		public void Start(int displayIndex)
		{
			lock (_lock)
			{
				if (_isRunning)
					return;

				_isRunning = true;
				_displayIndex = displayIndex;
				_tokenSource = new CancellationTokenSource();
				_token = _tokenSource.Token;

				TaskFactory factory = new TaskFactory(_token);
				factory.StartNew(() => { ManageLoop(_token); }, _token);
			}
		}

		public void Stop() 
		{
			lock (_lock)
			{
				if (!_isRunning)
					return;

				if (_token.CanBeCanceled && !_token.IsCancellationRequested)
				{
					_tokenSource.Cancel();
					_isRunning = false;
				}
			}
		}

		public void UpdateDisplayIndex(int index)
		{
			_displayIndex = index;
		}

		public void UpdateOcrBounds(float x1, float y1, float x2, float y2)
		{
			this.x1 = x1; 
			this.y1 = y1;
			this.x2 = x2; 
			this.y2 = y2;
		}
		#endregion

		#region private
		private void ManageLoop(CancellationToken cancellationToken)
		{
			var ct = cancellationToken;
			while (!ct.IsCancellationRequested)
			{
				ProcessLoop();
			}
		}

		private void ProcessLoop()
		{
			CaptureMyScreen();
			Thread.Sleep(5000);
		}

		private void ReadOcr(Bitmap screenCapture)
		{
			var ocrtext = string.Empty;
			var dim = ImageHelper.ComputeDimensions(screenCapture, x1, y1, x2, y2);
			using (var cropped = (dim.Width == 0 || dim.Height == 0) ? new Bitmap(screenCapture) : screenCapture.Clone(new Rectangle(dim.X, dim.Y, dim.Width, dim.Height), PixelFormat.DontCare))
			{
				using (var engine = new TesseractEngine(@"C:\GitFun\ExpStatCalculator\tessdata", "eng", EngineMode.TesseractAndLstm))
				{
					using (var img = PixConverter.ToPix(cropped))
					{
						using (var page = engine.Process(img))
						{
							ocrtext = page.GetText();
						}
					}
				}
			}

			Debug.WriteLine(ocrtext);
		}

		private void CaptureMyScreen()
		{
			try
			{
				var sw = Stopwatch.StartNew();

				Rectangle captureRectangle = Screen.AllScreens[_displayIndex].Bounds;
				using (Bitmap captureBitmap = new Bitmap(captureRectangle.Width, captureRectangle.Height, PixelFormat.Format24bppRgb))
				{
					using (Graphics captureGraphics = Graphics.FromImage(captureBitmap))
					{
						captureGraphics.CopyFromScreen(captureRectangle.Left, captureRectangle.Top, 0, 0, captureRectangle.Size);

						_refreshPreview(captureBitmap);
						ReadOcr(captureBitmap);
					}
				}

				sw.Stop();
				Debug.WriteLine($"Processed in {sw.Elapsed}");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
		#endregion
	}

	internal class SectionDimensions
	{
		public int X { get; set; }
		public int Y { get; set; }
		public int Width { get; set; }
		public int Height { get; set; }
	}
	internal class ImageHelper
	{
		public static SectionDimensions ComputeDimensions(Bitmap bmp, float x1, float y1, float x2, float y2)
		{
			return new SectionDimensions
			{
				X = (int)Math.Round((x1 < x2 ? x1 : x2) * bmp.Width),
				Y = (int)Math.Round((y1 < y2 ? y1 : y2) * bmp.Height),
				Width = (int)Math.Round(Math.Abs(x2 - x1) * bmp.Width),
				Height = (int)Math.Round(Math.Abs(y2 - y1) * bmp.Height)
			};
		}
	}
}
