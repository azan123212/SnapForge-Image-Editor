using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace FSEE
{

    public partial class Form2 : Form
    {
        private string imagePath; // Store image path for later use
        private bool isSelecting = false;
        private Point startPoint;
        private Rectangle selectionRect;
        private Bitmap originalImage;

        public Form2(string filePath) // Constructor to accept filePath
        {
            InitializeComponent();
            imagePath = filePath; // Store file path for later use
            if (pictureBox1.Image != null)
            {
                originalImage = new Bitmap(pictureBox1.Image);
            }
        }

        public Form2()
        {
            InitializeComponent();
        }

        //---------------------------------------------------------------------------
        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image == null) return;

            isSelecting = true;
            startPoint = e.Location;
            selectionRect = new Rectangle(e.Location, new Size(0, 0));
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isSelecting) return;

            int width = e.X - startPoint.X;
            int height = e.Y - startPoint.Y;
            selectionRect = new Rectangle(startPoint.X, startPoint.Y, width, height);
            pictureBox1.Invalidate(); // Redraw to show selection rectangle
        }

        private void PictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isSelecting = false;

            if (selectionRect.Width > 0 && selectionRect.Height > 0)
            {
                CropImage();
            }
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (isSelecting)
            {
                using (Pen pen = new Pen(Color.Red, 2))
                {
                    e.Graphics.DrawRectangle(pen, selectionRect);
                }
            }
        }
        //---------------------------------------------------------------------------

        private void LoadImage(string filePath)
        {
            try
            {
                if (pictureBox1 != null) // Ensure pictureBox1 is initialized
                {
                    pictureBox1.Image = Image.FromFile(filePath);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    originalImage = new Bitmap(pictureBox1.Image);
                }
                else
                {
                    MessageBox.Show("Error: pictureBox1 is not initialized.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(imagePath))
            {
                LoadImage(imagePath);
            }
        }

        private Bitmap ApplyGrayscaleEffect(Bitmap original)
        {
            Bitmap grayscaleBitmap = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color originalColor = original.GetPixel(x, y);

                    // Convert to grayscale using luminosity method
                    int grayValue = (int)(originalColor.R * 0.3 + originalColor.G * 0.59 + originalColor.B * 0.11);
                    Color grayColor = Color.FromArgb(grayValue, grayValue, grayValue);

                    grayscaleBitmap.SetPixel(x, y, grayColor);
                }
            }

            return grayscaleBitmap;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap originalBitmap = new Bitmap(pictureBox1.Image);
                pictureBox1.Image = ApplyGrayscaleEffect(originalBitmap);
            }
            else
            {
                MessageBox.Show("No image loaded to apply grayscale effect.");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap originalBitmap = new Bitmap(pictureBox1.Image);
                pictureBox1.Image = ApplyInvertEffect(originalBitmap);
                
            }
            else
            {
                MessageBox.Show("No image loaded to apply invert effect.");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }//----------------------------------------------------------

        private void button5_Click(object sender, EventArgs e)
        {
            SaveImageExample.SaveImage(pictureBox1);
        }



        private void CropImage()
        {
            if (pictureBox1.Image == null || selectionRect.Width <= 0 || selectionRect.Height <= 0)
                return;

            Bitmap original = new Bitmap(pictureBox1.Image);

            // Calculate scaling factors for width and height
            float xRatio = (float)original.Width / pictureBox1.Width;
            float yRatio = (float)original.Height / pictureBox1.Height;

            // Convert PictureBox selection coordinates to original image coordinates
            Rectangle adjustedRect = new Rectangle(
                (int)(selectionRect.X * xRatio),
                (int)(selectionRect.Y * yRatio),
                (int)(selectionRect.Width * xRatio),
                (int)(selectionRect.Height * yRatio)
            );

            // Ensure crop area is within image bounds
            adjustedRect = Rectangle.Intersect(new Rectangle(0, 0, original.Width, original.Height), adjustedRect);

            // Perform the crop
            Bitmap croppedImage = original.Clone(adjustedRect, original.PixelFormat);

            // Dispose of the old image to prevent memory leaks
            pictureBox1.Image.Dispose();

            // Set the cropped image back to the PictureBox
            pictureBox1.Image = croppedImage;
        }

        private Bitmap ApplyInvertEffect(Bitmap original)
        {
            Bitmap invertedBitmap = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color originalColor = original.GetPixel(x, y);

                    // Invert colors
                    Color invertedColor = Color.FromArgb(255 - originalColor.R, 255 - originalColor.G, 255 - originalColor.B);

                    invertedBitmap.SetPixel(x, y, invertedColor);
                }
            }

            return invertedBitmap;
        }



        //private void CropImage()
        //{
        //    if (originalImage == null || selectionRect.Width <= 0 || selectionRect.Height <= 0)
        //        return;

        //    Bitmap croppedImage = new Bitmap(selectionRect.Width, selectionRect.Height);
        //    using (Graphics g = Graphics.FromImage(croppedImage))
        //    {
        //        g.DrawImage(originalImage, new Rectangle(0, 0, croppedImage.Width, croppedImage.Height),
        //                    selectionRect, GraphicsUnit.Pixel);
        //    }

        //    pictureBox1.Image = croppedImage;
        //    originalImage = croppedImage; // Update the original image reference
        //}
    }






    public class SaveImageExample
    {
        public static void SaveImage(PictureBox pictureBox1)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("There is no image to save!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Save Image";
                saveFileDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp|GIF Image|*.gif";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Determine the format based on the file extension
                    ImageFormat format = ImageFormat.Png; // Default format
                    switch (System.IO.Path.GetExtension(saveFileDialog.FileName).ToLower())
                    {
                        case ".jpg":
                        case ".jpeg":
                            format = ImageFormat.Jpeg;
                            break;
                        case ".bmp":
                            format = ImageFormat.Bmp;
                            break;
                        case ".gif":
                            format = ImageFormat.Gif;
                            break;
                    }

                    // Save the image
                    pictureBox1.Image.Save(saveFileDialog.FileName, format);
                    MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}