// Title: Read, sort, and save multiple Code128 barcodes from a combined PNG image
// Description: The example generates several Code128 barcodes, combines them into a single PNG, reads each barcode, orders them by their horizontal position, and writes the ordered texts to a file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode generation and recognition category. It demonstrates using BarcodeGenerator to create barcodes, combining images with Aspose.Drawing, and employing BarCodeReader to detect and extract barcode data. Developers often need to batch‑process barcodes in a single image, sort them spatially, and persist the results, which this example illustrates.
// Prompt: Read multiple barcodes from a PNG, sort the results by X coordinate position, and save the ordered CodeText sequence to a file.
// Tags: code128, barcode, read, sort, png, file, aspose.barcode, generation, recognition, image-composition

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
/// Demonstrates generating multiple Code128 barcodes, combining them into a single image,
/// reading the barcodes back, sorting them by horizontal position, and saving the ordered
/// CodeText values to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the full workflow from barcode generation to
    /// ordered result persistence.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files.
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcode texts to be generated.
        List<string> codes = new List<string> { "ABC123", "XYZ789", "LMN456" };
        List<Bitmap> barcodeBitmaps = new List<Bitmap>();
        List<int> widths = new List<int>();
        int maxHeight = 0;

        // Generate individual barcode images and collect their dimensions.
        foreach (string txt in codes)
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, txt))
            {
                Bitmap bmp = generator.GenerateBarCodeImage();
                barcodeBitmaps.Add(bmp);
                widths.Add(bmp.Width);
                if (bmp.Height > maxHeight) maxHeight = bmp.Height;
            }
        }

        // Determine canvas size needed to place all barcodes side by side with spacing.
        int spacing = 20;
        int canvasWidth = widths.Sum() + spacing * (codes.Count - 1);
        int canvasHeight = maxHeight;

        // Create a blank canvas and draw each barcode bitmap onto it.
        using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
        {
            using (Graphics g = Graphics.FromImage(canvas))
            {
                g.Clear(Color.White);
                int offsetX = 0;
                for (int i = 0; i < barcodeBitmaps.Count; i++)
                {
                    Bitmap bmp = barcodeBitmaps[i];
                    g.DrawImage(bmp, offsetX, (canvasHeight - bmp.Height) / 2);
                    offsetX += bmp.Width + spacing;
                }
            }

            // Save the combined image to the temporary folder.
            string imagePath = Path.Combine(tempFolder, "CombinedBarcodes.png");
            canvas.Save(imagePath, ImageFormat.Png);

            // Verify that the image was successfully created.
            if (!File.Exists(imagePath))
            {
                Console.WriteLine("Failed to create the barcode image.");
                return;
            }

            // Read all Code128 barcodes from the combined image.
            List<BarCodeResult> results = new List<BarCodeResult>();
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    results.Add(result);
                }
            }

            // Sort the detected barcodes by their X coordinate (left‑most point) and extract the text.
            var ordered = results
                .OrderBy(r => r.Region.Quadrangle.LeftTop.X)
                .Select(r => r.CodeText)
                .ToList();

            // Write the ordered CodeText sequence to a text file.
            string outputPath = Path.Combine(tempFolder, "OrderedCodeTexts.txt");
            File.WriteAllLines(outputPath, ordered);

            Console.WriteLine("Ordered CodeText sequence saved to:");
            Console.WriteLine(outputPath);
        }

        // Dispose all generated barcode bitmaps to free unmanaged resources.
        foreach (var bmp in barcodeBitmaps)
        {
            bmp.Dispose();
        }
    }
}