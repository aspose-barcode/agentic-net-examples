// Title: Export barcode region points from multiple image rectangles to a text file
// Description: Demonstrates loading a barcode image, defining multiple rectangular regions, reading each barcode with SetBarCodeImage, and writing the corner points of each detected region to a text file.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category, showcasing how to use BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and the SetBarCodeImage method to limit scanning to specific rectangles. Typical use cases include processing scanned documents where only certain areas contain barcodes, extracting positional data for further analysis, and automating batch processing of multi‑barcode images. Developers often need to combine generation, region‑based reading, and result export using classes like BarcodeGenerator, BarCodeReader, BarCodeResult, and Rectangle.
// Prompt: Load bitmap, define Rectangles, use SetBarCodeImage with array, export each region points list to points.txt.
// Tags: barcode, code128, region detection, points export, aspose.barcode, csharp, image processing

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it from defined image regions,
/// and writes the corner points of each detected barcode region to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder to store generated files.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a sample barcode image and save it as PNG.
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the generated bitmap and define two rectangular regions for scanning.
        using (var bmp = new Bitmap(barcodePath))
        {
            // First rectangle covers the top‑left half of the image.
            var rect1 = new Rectangle(0, 0, bmp.Width / 2, bmp.Height / 2);
            // Second rectangle covers the bottom‑right half of the image.
            var rect2 = new Rectangle(bmp.Width / 2, bmp.Height / 2, bmp.Width / 2, bmp.Height / 2);

            // Prepare the output text file that will contain the region points.
            string pointsFile = Path.Combine(tempFolder, "points.txt");
            using (var writer = new StreamWriter(pointsFile, false))
            {
                // Initialize the barcode reader and configure it to scan only the defined rectangles.
                using (var reader = new BarCodeReader())
                {
                    // Assign the bitmap and the array of rectangles to the reader.
                    reader.SetBarCodeImage(bmp, new Rectangle[] { rect1, rect2 });
                    // Restrict decoding to Code128 symbology.
                    reader.SetBarCodeReadType(DecodeType.Code128);

                    int barcodeIndex = 1;
                    // Iterate through all detected barcodes within the specified regions.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        writer.WriteLine($"Barcode {barcodeIndex}:");
                        var points = result.Region.Points;
                        // Write each corner point (X,Y) of the barcode region.
                        for (int i = 0; i < points.Length; i++)
                        {
                            writer.WriteLine($"  Point {i + 1}: X={points[i].X}, Y={points[i].Y}");
                        }
                        writer.WriteLine();
                        barcodeIndex++;
                    }
                }
            }

            Console.WriteLine($"Points exported to: {pointsFile}");
        }
    }
}