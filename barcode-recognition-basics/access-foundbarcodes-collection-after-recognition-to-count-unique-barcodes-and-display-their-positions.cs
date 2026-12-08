// Title: Count unique barcodes and display their positions from a combined image
// Description: This example generates several barcodes on a single canvas, saves the combined image, then uses Aspose.BarCode to recognize all barcodes, count distinct values and output each barcode’s location.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition in one workflow. It showcases the BarcodeGenerator class for creating Code128, QR and DataMatrix symbols, the BarCodeReader class for detecting all supported types, and the FoundBarCodes collection for iterating over results. Typical use cases include batch scanning of composite images, inventory verification, and automated quality checks where developers need to extract multiple symbols from a single picture.
// Prompt: Access FoundBarCodes collection after recognition to count unique barcodes and display their positions.
// Tags: barcode, generation, recognition, unique-count, position, aspose.barcode, code128, qr, datamatrix

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate multiple barcodes on a single canvas,
/// read them back, count unique values and print each barcode’s position.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary image, draws barcodes, reads them,
    /// and outputs detection details to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Prepare a temporary folder for the generated image
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string combinedPath = Path.Combine(tempDir, "combined.png");

        // --------------------------------------------------------------------
        // 2. Define barcode specifications (type, text, and drawing coordinates)
        // --------------------------------------------------------------------
        var specs = new List<(BaseEncodeType type, string text, int x, int y)>
        {
            (EncodeTypes.Code128, "ABC123", 10, 10),
            (EncodeTypes.QR, "https://example.com", 250, 10),
            (EncodeTypes.DataMatrix, "DM12345", 10, 200)
        };

        // --------------------------------------------------------------------
        // 3. Create a blank canvas and draw each barcode onto it
        // --------------------------------------------------------------------
        int canvasWidth = 600;
        int canvasHeight = 400;
        using (var canvas = new Bitmap(canvasWidth, canvasHeight))
        {
            using (var graphics = Graphics.FromImage(canvas))
            {
                // Fill the background with white so barcodes are clearly visible
                graphics.Clear(Color.White);

                // Generate each barcode and render it at the specified location
                foreach (var spec in specs)
                {
                    using (var generator = new BarcodeGenerator(spec.type, spec.text))
                    {
                        using (var barcodeBmp = generator.GenerateBarCodeImage())
                        {
                            graphics.DrawImage(barcodeBmp, spec.x, spec.y);
                        }
                    }
                }
            }

            // Save the combined image to disk (PNG format)
            canvas.Save(combinedPath, ImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // 4. Verify that the image was created before attempting recognition
        // --------------------------------------------------------------------
        if (!File.Exists(combinedPath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // 5. Read all barcodes from the combined image
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(combinedPath, DecodeType.AllSupportedTypes))
        {
            // Perform the recognition pass
            reader.ReadBarCodes();

            // Output the total number of detected barcodes
            Console.WriteLine($"Total barcodes detected (FoundCount): {reader.FoundCount}");

            // Use a HashSet to collect distinct barcode texts
            var uniqueTexts = new HashSet<string>();

            // Iterate through each detected barcode result
            foreach (BarCodeResult result in reader.FoundBarCodes)
            {
                uniqueTexts.Add(result.CodeText);

                // Retrieve the bounding rectangle of the barcode region
                var rect = result.Region.Rectangle;

                // Display type, text and position details
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
                Console.WriteLine($"  Position -> X: {rect.X}, Y: {rect.Y}, Width: {rect.Width}, Height: {rect.Height}");
            }

            // Show how many unique barcode texts were found
            Console.WriteLine($"Unique barcode count: {uniqueTexts.Count}");
        }

        // --------------------------------------------------------------------
        // 6. Clean up temporary files and directories
        // --------------------------------------------------------------------
        try
        {
            File.Delete(combinedPath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program exit
        }
    }
}