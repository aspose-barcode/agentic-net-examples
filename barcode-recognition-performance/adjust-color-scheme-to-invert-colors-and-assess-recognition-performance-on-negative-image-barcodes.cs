// Title: Invert barcode colors and evaluate recognition on negative images
// Description: Demonstrates generating a QR barcode, creating its negative (color‑inverted) image, and comparing recognition results with and without the InverseImage setting.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category. It shows how to use BarcodeGenerator to create barcodes, manipulate bitmap colors with Aspose.Drawing, and employ BarCodeReader with InverseImageMode to handle negative‑image barcodes. Developers often need to assess scanner performance on inverted colors, making this pattern useful for testing and preprocessing workflows.
// Prompt: Adjust color scheme to invert colors and assess recognition performance on negative‑image barcodes.
// Tags: qr, barcode, color inversion, negative image, recognition, inverseimage, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR barcode, creating an inverted (negative) image,
/// and evaluating recognition performance with different InverseImage settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates images, runs recognition, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeNegImageDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the original and inverted images
        string originalPath = Path.Combine(tempFolder, "original.png");
        string invertedPath = Path.Combine(tempFolder, "inverted.png");

        // -------------------------------------------------
        // Generate a QR barcode and save it as a PNG file
        // -------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "AsposeDemo"))
        {
            // Set foreground (barcode) to black and background to white
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated barcode image
            generator.Save(originalPath, BarCodeImageFormat.Png);
        }

        // Verify that the original image was created successfully
        if (!File.Exists(originalPath))
        {
            Console.WriteLine("Failed to create original barcode image.");
            return;
        }

        // -------------------------------------------------
        // Create a color‑inverted (negative) version of the image
        // -------------------------------------------------
        using (Bitmap originalBmp = new Bitmap(originalPath))
        {
            using (Bitmap invertedBmp = new Bitmap(originalBmp.Width, originalBmp.Height, originalBmp.PixelFormat))
            {
                for (int y = 0; y < originalBmp.Height; y++)
                {
                    for (int x = 0; x < originalBmp.Width; x++)
                    {
                        Color srcColor = originalBmp.GetPixel(x, y);
                        Color invColor = Color.FromArgb(
                            srcColor.A,
                            255 - srcColor.R,
                            255 - srcColor.G,
                            255 - srcColor.B);
                        invertedBmp.SetPixel(x, y, invColor);
                    }
                }

                // Save the inverted image to disk
                invertedBmp.Save(invertedPath, ImageFormat.Png);
            }
        }

        // Verify that the inverted image was created successfully
        if (!File.Exists(invertedPath))
        {
            Console.WriteLine("Failed to create inverted barcode image.");
            return;
        }

        // -------------------------------------------------
        // Local function to read a barcode image with a specific InverseImage mode
        // -------------------------------------------------
        void ReadAndReport(string imagePath, InverseImageMode mode, string label)
        {
            using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
            {
                // Apply the requested inverse image setting
                reader.QualitySettings.InverseImage = mode;

                // Perform barcode detection
                BarCodeResult[] results = reader.ReadBarCodes();

                // Output the results to the console
                Console.WriteLine($"{label} - InverseImage: {mode}");
                Console.WriteLine($"Barcodes read: {results.Length}");
                foreach (var result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
                Console.WriteLine();
            }
        }

        // -------------------------------------------------
        // Evaluate recognition on the original image
        // -------------------------------------------------
        ReadAndReport(originalPath, InverseImageMode.Disabled, "Original Image");
        ReadAndReport(originalPath, InverseImageMode.Enabled, "Original Image");

        // -------------------------------------------------
        // Evaluate recognition on the inverted (negative) image
        // -------------------------------------------------
        ReadAndReport(invertedPath, InverseImageMode.Disabled, "Inverted Image");
        ReadAndReport(invertedPath, InverseImageMode.Enabled, "Inverted Image");

        // -------------------------------------------------
        // Clean up temporary files and folder (optional)
        // -------------------------------------------------
        try { File.Delete(originalPath); } catch { }
        try { File.Delete(invertedPath); } catch { }
        try { Directory.Delete(tempFolder, true); } catch { }
    }
}