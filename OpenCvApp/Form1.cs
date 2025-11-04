using System;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Dnn;
using System.IO;
using System.Linq;

namespace OpenCvApp
{
    public partial class Form1 : Form
    {
        private PictureBox pictureBox;
        private Button btnUpload;
        private Label lblResult;
        private Net net;
        private string[] classNames;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadModel();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Object Detection App";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // PictureBox for displaying image
            pictureBox = new PictureBox
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(740, 400),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            this.Controls.Add(pictureBox);

            // Upload button
            btnUpload = new Button
            {
                Location = new System.Drawing.Point(20, 440),
                Size = new System.Drawing.Size(150, 40),
                Text = "Upload Photo",
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnUpload.Click += BtnUpload_Click;
            this.Controls.Add(btnUpload);

            // Result label
            lblResult = new Label
            {
                Location = new System.Drawing.Point(20, 490),
                Size = new System.Drawing.Size(740, 60),
                Text = "Upload an image to detect objects",
                Font = new Font("Arial", 12, FontStyle.Regular),
                ForeColor = Color.DarkBlue
            };
            this.Controls.Add(lblResult);
        }

        private void LoadModel()
        {
            try
            {
                // Using MobileNet SSD model
                // You need to download these files:
                // 1. MobileNetSSD_deploy.prototxt
                // 2. MobileNetSSD_deploy.caffemodel

                string modelPath = Path.Combine(Application.StartupPath, "MobileNetSSD_deploy.caffemodel");
                string configPath = Path.Combine(Application.StartupPath, "MobileNetSSD_deploy.prototxt");

                if (File.Exists(modelPath) && File.Exists(configPath))
                {
                    net = CvDnn.ReadNetFromCaffe(configPath, modelPath);

                    // MobileNet SSD class names
                    classNames = new string[]
                    {
                        "background", "aeroplane", "bicycle", "bird", "boat",
                        "bottle", "bus", "car", "cat", "chair", "cow",
                        "diningtable", "dog", "horse", "motorbike", "person",
                        "pottedplant", "sheep", "sofa", "train", "tvmonitor"
                    };

                    lblResult.Text = "Model loaded successfully. Ready to detect objects!";
                    lblResult.ForeColor = Color.Green;
                }
                else
                {
                    lblResult.Text = "Model files not found. Please download:\n" +
                                   "1. MobileNetSSD_deploy.caffemodel\n" +
                                   "2. MobileNetSSD_deploy.prototxt\n" +
                                   "and place them in the application folder.";
                    lblResult.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblResult.Text = $"Error loading model: {ex.Message}";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Select an Image";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Display the image
                        pictureBox.Image = Image.FromFile(ofd.FileName);

                        // Detect objects
                        DetectObjects(ofd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DetectObjects(string imagePath)
        {
            if (net == null)
            {
                lblResult.Text = "Model not loaded. Cannot detect objects.";
                lblResult.ForeColor = Color.Red;
                return;
            }

            try
            {
                // Load image with OpenCV
                using (Mat img = Cv2.ImRead(imagePath))
                {
                    if (img.Empty())
                    {
                        lblResult.Text = "Failed to load image.";
                        return;
                    }

                    // Prepare blob from image
                    using (Mat blob = CvDnn.BlobFromImage(img, 0.007843, new OpenCvSharp.Size(300, 300), new Scalar(127.5, 127.5, 127.5), false, false))
                    {
                        net.SetInput(blob);

                        // Forward pass
                        using (Mat detection = net.Forward())
                        {
                            // Process detections
                            var detections = ProcessDetections(detection, img.Width, img.Height);

                            if (detections.Count > 0)
                            {
                                var topDetection = detections.First();
                                lblResult.Text = $"Detected: {topDetection.Item1} (Confidence: {topDetection.Item2:P1})";
                                lblResult.ForeColor = Color.Green;

                                // Draw bounding box on image
                                DrawDetections(img, detections);

                                // Update picture box with annotated image
                                pictureBox.Image = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(img);
                            }
                            else
                            {
                                lblResult.Text = "No objects detected with sufficient confidence.";
                                lblResult.ForeColor = Color.Orange;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblResult.Text = $"Detection error: {ex.Message}";
                lblResult.ForeColor = Color.Red;
            }
        }

        private System.Collections.Generic.List<Tuple<string, float, Rect>> ProcessDetections(Mat detection, int imgWidth, int imgHeight)
        {
            var results = new System.Collections.Generic.List<Tuple<string, float, Rect>>();
            float confidenceThreshold = 0.5f;

            unsafe
            {
                float* data = (float*)detection.DataPointer;
                int detectionCount = detection.Size(2);

                for (int i = 0; i < detectionCount; i++)
                {
                    float confidence = data[i * 7 + 2];

                    if (confidence > confidenceThreshold)
                    {
                        int classId = (int)data[i * 7 + 1];

                        if (classId > 0 && classId < classNames.Length)
                        {
                            int left = (int)(data[i * 7 + 3] * imgWidth);
                            int top = (int)(data[i * 7 + 4] * imgHeight);
                            int right = (int)(data[i * 7 + 5] * imgWidth);
                            int bottom = (int)(data[i * 7 + 6] * imgHeight);

                            Rect box = new Rect(left, top, right - left, bottom - top);
                            results.Add(Tuple.Create(classNames[classId], confidence, box));
                        }
                    }
                }
            }

            return results.OrderByDescending(x => x.Item2).ToList();
        }

        private void DrawDetections(Mat img, System.Collections.Generic.List<Tuple<string, float, Rect>> detections)
        {
            foreach (var detection in detections)
            {
                string label = detection.Item1;
                float confidence = detection.Item2;
                Rect box = detection.Item3;

                // Draw rectangle
                Cv2.Rectangle(img, box, Scalar.Green, 2);

                // Draw label
                string text = $"{label}: {confidence:P0}";
                Cv2.PutText(img, text, new OpenCvSharp.Point(box.X, box.Y - 10),
                    HersheyFonts.HersheySimplex, 0.6, Scalar.Green, 2);
            }
        }
    }
}