// Title: Read, sort, and export multiple barcode values from a combined PNG
// Description: Demonstrates generating several barcodes, merging them into a single image, reading all barcodes, sorting by CodeType enum value, and writing the ordered CodeText strings to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category. It showcases key API classes such as BarcodeGenerator, BarCodeReader, BarCodeResult, and image handling with Aspose.Drawing. Typical use cases include batch barcode scanning, result ordering, and exporting data for downstream processing. Developers often need to combine generation, multi‑symbology decoding, and result manipulation in a single workflow.
// Prompt: Read multiple barcodes from a PNG, sort the results by CodeType enum numeric value ascending, and save the ordered CodeText list to a file.
// Tags: barcode, barcode generation, barcode recognition, multibarcodes, sorting, file output, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, combination, multi‑symbology reading, sorting, and exporting results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, combines them, reads and sorts results, then writes ordered texts to a file.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for all generated files.
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for individual barcode images.
        string qrPath = Path.Combine(tempDir, "qr.png");
        string code128Path = Path.Combine(tempDir, "code128.png");
        string dataMatrixPath = Path.Combine(tempDir, "datamatrix.png");

        // Generate sample barcodes of different symbologies.
        GenerateBarcode(qrPath, EncodeTypes.QR, "SampleQR");
        GenerateBarcode(code128Path, EncodeTypes.Code128, "Sample128");
        GenerateBarcode(dataMatrixPath, EncodeTypes.DataMatrix, "SampleDM");

        // Combine the three barcode images into a single PNG.
        string combinedPath = Path.Combine(tempDir, "combined.png");
        CombineImages(new[] { qrPath, code128Path, dataMatrixPath }, combinedPath);

        // Verify that the combined image was created successfully.
        if (!File.Exists(combinedPath))
        {
            Console.WriteLine("Combined image not found.");
            return;
        }

        // Read all barcodes from the combined image using a multi‑symbology reader.
        List<BarCodeResult> results = new List<BarCodeResult>();
        using (BarCodeReader reader = new BarCodeReader(combinedPath, DecodeType.QR, DecodeType.Code128, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                results.Add(result);
            }
        }

        // Sort the results by the numeric value of the CodeType enum (using its hash code as a proxy).
        var sorted = results.OrderBy(r => r.CodeType.GetHashCode()).ToList();

        // Write the ordered CodeText values to a text file.
        string outputPath = Path.Combine(tempDir, "OrderedCodeTexts.txt");
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            foreach (var res in sorted)
            {
                writer.WriteLine(res.CodeText);
            }
        }

        Console.WriteLine("Ordered CodeText list saved to: " + outputPath);
    }

    /// <summary>
    /// Generates a barcode image using the specified encoding type and text.
    /// </summary>
    /// <param name="filePath">Full path where the barcode image will be saved.</param>
    /// <param name="encodeType">Symbology to encode (e.g., QR, Code128, DataMatrix).</param>
    /// <param name="codeText">Text to encode into the barcode.</param>
    static void GenerateBarcode(string filePath, BaseEncodeType encodeType, string codeText)
    {
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set X-dimension for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }

    /// <summary>
    /// Combines multiple bitmap images horizontally into a single image.
    /// </summary>
    /// <param name="imagePaths">Array of file paths to the source images.</param>
    /// <param name="outputPath">Full path where the combined image will be saved.</param>
    static void CombineImages(string[] imagePaths, string outputPath)
    {
        // Load bitmaps and calculate the total width and maximum height.
        List<Bitmap> bitmaps = new List<Bitmap>();
        int totalWidth = 0;
        int maxHeight = 0;

        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
                continue;

            using (Bitmap bmp = new Bitmap(path))
            {
                // Clone the bitmap to keep it after disposing the original.
                bitmaps.Add(new Bitmap(bmp));
                totalWidth += bmp.Width;
                if (bmp.Height > maxHeight)
                    maxHeight = bmp.Height;
            }
        }

        // If no valid images were found, exit early.
        if (bitmaps.Count == 0)
            return;

        // Create a new bitmap with the combined dimensions.
        using (Bitmap combined = new Bitmap(totalWidth, maxHeight))
        {
            using (Graphics g = Graphics.FromImage(combined))
            {
                int offsetX = 0;
                foreach (Bitmap bmp in bitmaps)
                {
                    // Draw each bitmap side by side.
                    g.DrawImage(bmp, offsetX, 0);
                    offsetX += bmp.Width;
                    bmp.Dispose();
                }
            }
            // Save the combined image as PNG.
            combined.Save(outputPath, ImageFormat.Png);
        }
    }
}