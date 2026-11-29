using System.IO;
using OpenCvSharp;

namespace FaceRecognition
{
    // Görüntüdeki yüzleri bulur (Haar Cascade)
    public class FaceDetector
    {
        private CascadeClassifier cascade;

        public bool Load(string cascadePath)
        {
            if (File.Exists(cascadePath) == false)
            {
                return false;
            }

            cascade = new CascadeClassifier(cascadePath);
            return cascade.Empty() == false;
        }

        // Gri görüntüdeki yüzlerin konumlarını döndürür
        public Rect[] DetectFaces(Mat grayImage)
        {
            return cascade.DetectMultiScale(grayImage, 1.1, 5,
                HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
        }
    }
}