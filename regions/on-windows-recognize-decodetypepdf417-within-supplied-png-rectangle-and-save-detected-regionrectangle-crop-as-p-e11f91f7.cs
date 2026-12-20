// Title: Detect and Crop PDF417 Barcode from a PNG Image
// Description: Demonstrates how to locate a PDF417 barcode within a specified rectangle of a PNG file on Windows and save the detected barcode region as a separate PNG image.
// Category-Description: This example belongs to the Aspose.BarCode image processing and barcode recognition category. It showcases the use of BarCodeReader with DecodeType.Pdf417, region‑based scanning, and System.Drawing (Aspose.Drawing) for image manipulation. Typical scenarios include extracting barcodes from scanned documents, receipts, or forms where only a portion of the image needs to be analyzed.
// Prompt: On Windows, recognize DecodeType.Pdf417 within a supplied PNG rectangle and save the detected Region.Rectangle crop as PNG using System.Drawing.
// Tags: pdf417, barcode recognition, image cropping, png, aspose.barcode, aspose.drawing, windows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Program that reads a PNG image, searches for PDF417 barcodes within a user‑defined rectangle,
/// and saves each detected barcode region as a separate PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts command‑line arguments for input file and optional rectangle coordinates,
    /// performs barcode detection, and writes cropped barcode images to disk.
    /// </summary>
    /// <param name="args">
    /// args[0] – input PNG path (optional, defaults to "input.png").
    /// args[1‑4] – rectangle X, Y, Width, Height (optional, defaults to 0,0,500,500).
    /// </param>
    static void Main(string[] args)
    {
        // Resolve input PNG file path (first argument or default)
        string inputPath = args.Length > 0 ? args[0] : "input.png";

        // Verify that the file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Parse optional rectangle coordinates (x, y, width, height) from arguments
        int rectX = args.Length > 1 && int.TryParse(args[1], out var tmpX) ? tmpX : 0;
        int rectY = args.Length > 2 && int.TryParse(args[2], out var tmpY) ? tmpY : 0;
        int rectWidth = args.Length > 3 && int.TryParse(args[3], out var tmpW) ? tmpW : 500;
        int rectHeight = args.Length > 4 && int.TryParse(args[4], out var tmpH) ? tmpH : 500;

        // Define the region of the image to be scanned for barcodes
        var targetRect = new Rectangle(rectX, rectY, rectWidth, rectHeight);

        // Load the source bitmap and create a barcode reader limited to the target rectangle
        using (var bitmap = new Bitmap(inputPath))
        using (var reader = new BarCodeReader(bitmap, targetRect, DecodeType.Pdf417))
        {
            // Perform the recognition operation
            var results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No PDF417 barcode detected in the specified region.");
                return;
            }

            // Process each detected barcode
            foreach (var result in results)
            {
                // Retrieve the exact rectangle of the detected barcode (as floating‑point values)
                var region = result.Region.Rectangle; // RectangleF
                int x = (int)region.X;
                int y = (int)region.Y;
                int w = (int)region.Width;
                int h = (int)region.Height;

                // Clamp the rectangle to ensure it stays within the source image bounds
                x = Math.Max(0, Math.Min(x, bitmap.Width - 1));
                y = Math.Max(0, Math.Min(y, bitmap.Height - 1));
                w = Math.Min(w, bitmap.Width - x);
                h = Math.Min(h, bitmap.Height - y);

                var cropRect = new Rectangle(x, y, w, h);

                // Crop the barcode region and save it as a new PNG file
                using (var cropped = bitmap.Clone(cropRect, bitmap.PixelFormat))
                {
                    string outputPath = $"Cropped_{result.CodeTypeName}_{Guid.NewGuid():N}.png";
                    cropped.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Cropped barcode saved to: {outputPath}");
                }
            }
        }
    }
}