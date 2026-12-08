// Title: Read Multiple Barcodes, Sort by Text Length, and Save to File
// Description: Demonstrates generating two barcodes, combining them into a single PNG, reading all barcodes from the image, sorting the decoded texts by length in descending order, and writing the ordered list to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and processing category. It showcases the use of BarcodeGenerator for creating barcodes, Bitmap and Graphics for image composition, and BarCodeReader for decoding multiple symbologies from a single image. Typical use cases include batch scanning, data extraction, and post‑processing of combined barcode images. Developers often need to combine, read, sort, and export barcode data using these core API classes.
// Prompt: Read multiple barcodes from a PNG, sort the results by CodeText length descending, and save the ordered texts to a file.
// Tags: code128, qr, datamatrix, aztec, pdf417, microqr, planet, mailmark, read, sort, textfile, barcodegenerator, barcodereader, bitmap, graphics, png

using System;
using System.IO;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating, combining, reading, sorting, and exporting barcode data using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates two barcodes, merges them, reads all barcodes,
    /// sorts the decoded texts by length (descending), and writes the sorted list to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store intermediate files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the combined image and the output text file
        string combinedImagePath = Path.Combine(tempFolder, "combined.png");
        string outputTextPath = Path.Combine(tempFolder, "sorted.txt");

        // Generate the first barcode (Code128) and store it in a memory stream
        using (var generator1 = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            using (var ms1 = new MemoryStream())
            {
                generator1.Save(ms1, BarCodeImageFormat.Png);
                ms1.Position = 0;

                // Load the first barcode image from the memory stream
                using (var bitmap1 = Bitmap.FromStream(ms1))
                {
                    // Generate the second barcode (QR) and store it in a memory stream
                    using (var generator2 = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
                    {
                        using (var ms2 = new MemoryStream())
                        {
                            generator2.Save(ms2, BarCodeImageFormat.Png);
                            ms2.Position = 0;

                            // Load the second barcode image from the memory stream
                            using (var bitmap2 = Bitmap.FromStream(ms2))
                            {
                                // Determine canvas size to place both barcodes side by side
                                int canvasWidth = bitmap1.Width + bitmap2.Width;
                                int canvasHeight = Math.Max(bitmap1.Height, bitmap2.Height);

                                // Create a new bitmap that will serve as the canvas
                                using (var canvas = new Bitmap(canvasWidth, canvasHeight))
                                {
                                    // Draw both barcode images onto the canvas
                                    using (var graphics = Graphics.FromImage(canvas))
                                    {
                                        graphics.DrawImage(bitmap1, 0, 0);
                                        graphics.DrawImage(bitmap2, bitmap1.Width, 0);
                                    }

                                    // Save the combined image to disk as PNG
                                    using (var outStream = new FileStream(combinedImagePath, FileMode.Create, FileAccess.Write))
                                    {
                                        canvas.Save(outStream, ImageFormat.Png);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        // Verify that the combined image was successfully created
        if (!File.Exists(combinedImagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Initialize a BarCodeReader to decode multiple symbologies from the combined image
        using (var reader = new BarCodeReader(
            combinedImagePath,
            DecodeType.Code128,
            DecodeType.QR,
            DecodeType.DataMatrix,
            DecodeType.Aztec,
            DecodeType.Pdf417,
            DecodeType.MicroQR,
            DecodeType.Planet,
            DecodeType.Mailmark))
        {
            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Sort the decoded texts by length in descending order
            var sortedTexts = results
                .OrderByDescending(r => r.CodeText?.Length ?? 0)
                .Select(r => r.CodeText ?? string.Empty)
                .ToArray();

            // Write the sorted texts to the output file, one per line
            File.WriteAllLines(outputTextPath, sortedTexts);
        }

        // Inform the user where the sorted barcode texts have been saved
        Console.WriteLine($"Sorted barcode texts saved to: {outputTextPath}");
    }
}