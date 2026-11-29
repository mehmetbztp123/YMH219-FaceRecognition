using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    // Yüz örneklerini kaydeder, modeli eğitir ve tahmin yapar (LBPH)
    public class FaceRecognizerService
    {
        private LBPHFaceRecognizer recognizer;
        private List<string> names = new List<string>();
        private string datasetPath;

        public bool IsTrained { get; set; }
        public double Threshold { get; set; } // Bu değerden büyükse "Bilinmiyor"

        public FaceRecognizerService(string datasetPath)
        {
            this.datasetPath = datasetPath;
            Threshold = 80;
            Directory.CreateDirectory(datasetPath);
        }

        // Yüzü dataset/KişiAdı/ klasörüne kaydeder, o kişinin fotoğraf sayısını döndürür
        public int SaveFace(Mat face, string personName)
        {
            string folder = Path.Combine(datasetPath, personName);
            Directory.CreateDirectory(folder);

            string fileName = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            File.WriteAllBytes(Path.Combine(folder, fileName), face.ToBytes(".png"));

            return Directory.GetFiles(folder, "*.png").Length;
        }

        public int GetPersonCount()
        {
            return Directory.GetDirectories(datasetPath).Length;
        }

        public bool Train()
        {
            List<Mat> images = new List<Mat>();
            List<int> labels = new List<int>();
            names.Clear();

            string[] folders = Directory.GetDirectories(datasetPath);
            for (int i = 0; i < folders.Length; i++)
            {
                // Klasör adı = kişi adı, klasörün sırası = etiket numarası
                names.Add(Path.GetFileName(folders[i]));

                foreach (string file in Directory.GetFiles(folders[i], "*.png"))
                {
                    Mat img = Cv2.ImDecode(File.ReadAllBytes(file), ImreadModes.Grayscale);
                    if (img.Empty())
                    {
                        continue;
                    }
                    Cv2.Resize(img, img, new OpenCvSharp.Size(100, 100));
                    images.Add(img);
                    labels.Add(i);
                }
            }

            if (images.Count == 0)
            {
                return false;
            }

            recognizer = LBPHFaceRecognizer.Create();
            recognizer.Train(images, labels);

            foreach (Mat img in images)
            {
                img.Dispose();
            }

            IsTrained = true;
            return true;
        }

        // Yüzün kime ait olduğunu tahmin eder. Güven skoru düşükse daha emin demektir.
        public string Predict(Mat face, out double confidence)
        {
            int label;
            recognizer.Predict(face, out label, out confidence);

            if (label < 0 || label >= names.Count || confidence > Threshold)
            {
                return "Bilinmiyor";
            }
            return names[label];
        }
    }
}