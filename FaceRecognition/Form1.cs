using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        FaceDetector detector = new FaceDetector();
        FaceRecognizerService recognizer;
        bool detectorLoaded = false;

        VideoCapture capture;
        Mat frame = new Mat();
        Mat lastFace; // Son algılanan yüz (kaydetmek için)
        System.Windows.Forms.Timer cameraTimer = new System.Windows.Forms.Timer();

        PictureBox picImage = new PictureBox();
        Label lblStatus = new Label();
        Button btnStartCam = new Button();
        Button btnStopCam = new Button();
        Button btnSelectImage = new Button();
        Label lblName = new Label();
        TextBox txtName = new TextBox();
        Button btnSaveFace = new Button();
        Button btnTrain = new Button();
        Label lblInfo = new Label();
        Label lblResult = new Label();

        public Form1()
        {
            InitializeComponent();

            this.Text = "YMH219 - OpenCV Yüz Algılama ve Tanıma";
            this.ClientSize = new Size(900, 550);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            CreateControls();

            // Yüz algılama modelini yükle
            try
            {
                string cascadePath = Path.Combine(Application.StartupPath, "haarcascade_frontalface_default.xml");
                detectorLoaded = detector.Load(cascadePath);
                if (detectorLoaded == false)
                {
                    ShowError("Yüz algılama model dosyası bulunamadı:\n" + cascadePath);
                }
            }
            catch (Exception ex)
            {
                ShowError("OpenCV başlatılamadı:\n" + ex.Message);
            }

            recognizer = new FaceRecognizerService(Path.Combine(Application.StartupPath, "dataset"));

            cameraTimer.Interval = 33; // ~30 FPS
            cameraTimer.Tick += cameraTimer_Tick;

            this.FormClosing += Form1_FormClosing;

            UpdateStatus();
            UpdateInfo();
        }

        private void CreateControls()
        {
            picImage.Location = new Point(20, 20);
            picImage.Size = new Size(640, 480);
            picImage.SizeMode = PictureBoxSizeMode.Zoom;
            picImage.BackColor = Color.Black;
            this.Controls.Add(picImage);

            lblStatus.Location = new Point(680, 20);
            lblStatus.Size = new Size(200, 30);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(lblStatus);

            btnStartCam.Text = "Kamerayı Başlat";
            btnStartCam.Location = new Point(680, 60);
            btnStartCam.Size = new Size(200, 35);
            btnStartCam.Click += btnStartCam_Click;
            this.Controls.Add(btnStartCam);

            btnStopCam.Text = "Kamerayı Durdur";
            btnStopCam.Location = new Point(680, 100);
            btnStopCam.Size = new Size(200, 35);
            btnStopCam.Click += btnStopCam_Click;
            this.Controls.Add(btnStopCam);

            btnSelectImage.Text = "Görüntü Seç";
            btnSelectImage.Location = new Point(680, 140);
            btnSelectImage.Size = new Size(200, 35);
            btnSelectImage.Click += btnSelectImage_Click;
            this.Controls.Add(btnSelectImage);

            lblName.Text = "Kişi adı:";
            lblName.Location = new Point(680, 200);
            lblName.Size = new Size(200, 22);
            this.Controls.Add(lblName);

            txtName.Location = new Point(680, 225);
            txtName.Size = new Size(200, 25);
            this.Controls.Add(txtName);

            btnSaveFace.Text = "Yüzü Kaydet";
            btnSaveFace.Location = new Point(680, 260);
            btnSaveFace.Size = new Size(200, 35);
            btnSaveFace.Click += btnSaveFace_Click;
            this.Controls.Add(btnSaveFace);

            btnTrain.Text = "Modeli Eğit";
            btnTrain.Location = new Point(680, 300);
            btnTrain.Size = new Size(200, 35);
            btnTrain.Click += btnTrain_Click;
            this.Controls.Add(btnTrain);

            lblInfo.Location = new Point(680, 345);
            lblInfo.Size = new Size(200, 80);
            this.Controls.Add(lblInfo);

            lblResult.Location = new Point(20, 510);
            lblResult.Size = new Size(860, 30);
            lblResult.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblResult.Text = "Sonuç: -";
            this.Controls.Add(lblResult);
        }

        // ---------- Kamera ----------

        private void btnStartCam_Click(object sender, EventArgs e)
        {
            if (detectorLoaded == false)
            {
                ShowError("Yüz algılama modeli yüklenmediği için kamera başlatılamıyor.");
                return;
            }

            capture = new VideoCapture(0);
            if (capture.IsOpened() == false)
            {
                capture.Dispose();
                capture = null;
                ShowError("Kamera bulunamadı veya başka bir uygulama tarafından kullanılıyor.");
                return;
            }

            cameraTimer.Start();
            UpdateStatus();
        }

        private void btnStopCam_Click(object sender, EventArgs e)
        {
            StopCamera();
        }

        private void StopCamera()
        {
            cameraTimer.Stop();
            if (capture != null)
            {
                capture.Release();
                capture.Dispose();
                capture = null;
            }
            UpdateStatus();
        }

        // Her 33 ms'de kameradan bir kare okunur
        private void cameraTimer_Tick(object sender, EventArgs e)
        {
            if (capture == null)
            {
                return;
            }

            capture.Read(frame);
            if (frame.Empty())
            {
                return;
            }

            ProcessFrame(frame);
        }

        // ---------- Görüntü Seç ----------

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            if (detectorLoaded == false)
            {
                ShowError("Yüz algılama modeli yüklenemedi.");
                return;
            }

            StopCamera();

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Mat image = Cv2.ImDecode(File.ReadAllBytes(dialog.FileName), ImreadModes.Color);
                    if (image.Empty())
                    {
                        ShowError("Resim açılamadı.");
                        return;
                    }
                    ProcessFrame(image);
                    image.Dispose();
                }
                catch (Exception ex)
                {
                    ShowError("Resim açılamadı:\n" + ex.Message);
                }
            }
        }

        // ---------- Yüz Algılama ve Tanıma ----------

        private void ProcessFrame(Mat image)
        {
            // Algılama gri görüntü üzerinde yapılır
            Mat gray = new Mat();
            Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            Rect[] faces = detector.DetectFaces(gray);

            if (lastFace != null)
            {
                lastFace.Dispose();
                lastFace = null;
            }

            string resultText = "Algılanan yüz sayısı: " + faces.Length;

            for (int i = 0; i < faces.Length; i++)
            {
                Rect r = faces[i];
                Cv2.Rectangle(image, r, Scalar.LimeGreen, 2);

                // Yüz bölgesini kes ve 100x100 boyutuna getir
                Mat faceRegion = new Mat(gray, r);
                Mat face = new Mat();
                Cv2.Resize(faceRegion, face, new OpenCvSharp.Size(100, 100));
                faceRegion.Dispose();

                if (i == 0)
                {
                    lastFace = face.Clone();
                }

                if (recognizer.IsTrained)
                {
                    double confidence;
                    string name = recognizer.Predict(face, out confidence);

                    string label = name + " (" + confidence.ToString("0") + ")";
                    Cv2.PutText(image, label, new OpenCvSharp.Point(r.X, r.Y - 10),
                        HersheyFonts.HersheySimplex, 0.8, Scalar.LimeGreen, 2);

                    if (i == 0)
                    {
                        resultText = "Tahmin: " + name + "     Güven skoru: " + confidence.ToString("0.0")
                            + "  (düşük = daha emin)     Yüz sayısı: " + faces.Length;
                    }
                }

                face.Dispose();
            }

            lblResult.Text = resultText;
            gray.Dispose();
            ShowImage(image);
        }

        private void ShowImage(Mat image)
        {
            Bitmap bmp = BitmapConverter.ToBitmap(image);
            Image oldImage = picImage.Image;
            picImage.Image = bmp;
            if (oldImage != null)
            {
                oldImage.Dispose(); // Bellek dolmasın diye eski resim silinir
            }
        }

        // ---------- Kayıt ve Eğitim ----------

        private void btnSaveFace_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name == "")
            {
                ShowError("Lütfen önce bir kişi adı girin.");
                return;
            }

            if (lastFace == null)
            {
                ShowError("Görüntüde yüz algılanmadı. Kameraya bakın veya yüz içeren bir resim seçin.");
                return;
            }

            try
            {
                int count = recognizer.SaveFace(lastFace, name);
                lblInfo.Text = name + " için " + count + " fotoğraf kaydedildi.";
            }
            catch (Exception ex)
            {
                ShowError("Yüz kaydedilemedi:\n" + ex.Message);
            }
        }

        private void btnTrain_Click(object sender, EventArgs e)
        {
            if (recognizer.GetPersonCount() < 2)
            {
                MessageBox.Show("Tanıma için en az 2 farklı kişi/etiket kaydetmeniz önerilir.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                if (recognizer.Train())
                {
                    MessageBox.Show("Model eğitildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ShowError("Eğitim için kayıtlı yüz bulunamadı. Önce yüz kaydedin.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Model eğitilemedi:\n" + ex.Message);
            }

            UpdateInfo();
        }

        // ---------- Yardımcı Metotlar ----------

        private void UpdateStatus()
        {
            if (capture != null)
            {
                lblStatus.Text = "● Kamera Açık";
                lblStatus.BackColor = Color.LightGreen;
                btnStartCam.Enabled = false;
                btnStopCam.Enabled = true;
            }
            else
            {
                lblStatus.Text = "● Kamera Kapalı";
                lblStatus.BackColor = Color.LightCoral;
                btnStartCam.Enabled = true;
                btnStopCam.Enabled = false;
            }
        }

        private void UpdateInfo()
        {
            string modelState = "Eğitilmedi";
            if (recognizer.IsTrained)
            {
                modelState = "Eğitildi";
            }
            lblInfo.Text = "Kayıtlı kişi sayısı: " + recognizer.GetPersonCount() + "\nModel: " + modelState;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }
    }
}