// Title: Generate QR Code and Create JPEG Thumbnail Stored in Simulated Cloud Bucket
// Description: This example generates a QR Code barcode, saves it as a JPEG image, creates a 100x100 thumbnail, and stores the thumbnail in a local folder that simulates a cloud storage bucket.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and image processing using Aspose.Drawing. Shows how to create a QR Code, adjust its dimensions, save as JPEG, and generate a thumbnail for cloud storage scenarios. Useful for developers needing barcode creation, image resizing, and preparation for uploading to cloud storage services.
// Prompt: Generate QR Code barcode and store thumbnail in cloud storage bucket as JPEG.
// Tags: qr code, barcode generation, thumbnail, jpeg, aspose.barcode, aspose.drawing, image processing, cloud storage simulation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates QR Code generation, JPEG saving, thumbnail creation, and simulated cloud bucket storage using Aspose.BarCode and Aspose.Drawing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR Code, creates a thumbnail, and saves both locally.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Set up temporary directories for output and simulated cloud storage.
        // --------------------------------------------------------------------
        string baseDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        string outputDir = Path.Combine(baseDir, "Output");
        string cloudBucketDir = Path.Combine(baseDir, "CloudBucket"); // Simulated cloud bucket

        Directory.CreateDirectory(outputDir);
        Directory.CreateDirectory(cloudBucketDir);

        // --------------------------------------------------------------
        // Generate QR Code barcode and save the full-size image as JPEG.
        // --------------------------------------------------------------
        string qrText = "https://example.com";
        string fullImagePath = Path.Combine(outputDir, "qr_full.jpeg");

        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // Optional: adjust the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated QR Code as a JPEG file.
            generator.Save(fullImagePath, BarCodeImageFormat.Jpeg);
        }

        // --------------------------------------------------------------
        // Create a 100x100 pixel thumbnail from the full-size QR image.
        // --------------------------------------------------------------
        string thumbnailPath = Path.Combine(cloudBucketDir, "qr_thumbnail.jpeg");
        int thumbWidth = 100;
        int thumbHeight = 100;

        using (var original = new Bitmap(fullImagePath))
        {
            using (var thumbnail = new Bitmap(thumbWidth, thumbHeight))
            {
                using (var graphics = Graphics.FromImage(thumbnail))
                {
                    // Draw the original image scaled down to thumbnail dimensions.
                    graphics.DrawImage(original, 0, 0, thumbWidth, thumbHeight);
                }

                // Save the thumbnail as a JPEG file (simulating cloud upload).
                thumbnail.Save(thumbnailPath, ImageFormat.Jpeg);
            }
        }

        // --------------------------------------------------------------------
        // Output the locations of the generated files.
        // In a real scenario, the thumbnail would be uploaded to a cloud bucket.
        // --------------------------------------------------------------------
        Console.WriteLine("QR code generated and thumbnail saved:");
        Console.WriteLine($"Full image: {fullImagePath}");
        Console.WriteLine($"Thumbnail (simulated cloud bucket): {thumbnailPath}");
    }
}