// Title: Read Multiple Barcode Types from a Combined GIF Image
// Description: Demonstrates generating QR, Code128, and DataMatrix barcodes, merging them into a single GIF, and using BarCodeReader to decode specific symbologies, storing results in a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to work with multiple barcode symbologies in one image. It shows usage of BarcodeGenerator for creating barcodes, Bitmap and Graphics for image composition, and BarCodeReader with selected DecodeType values for targeted decoding. Developers often need to combine different barcodes and extract their data efficiently, making this pattern useful for inventory, ticketing, or packaging solutions.
// Prompt: Create BarCodeReader with GIF file, assign MultiDecodeType QR, Code128, DataMatrix, read barcodes, store text file.
// Tags: barcode, gif, multidecode, qr, code128, datamatrix, aspose.barcode, generation, recognition, text-output

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating multiple barcode types, combining them into a GIF,
/// reading them with a multi‑decode BarCodeReader, and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, creates a combined image,
    /// reads the barcodes using specific decode types, and writes the decoded data to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store intermediate files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for each generated barcode and the combined image
        string qrPath = Path.Combine(tempFolder, "qr.gif");
        string code128Path = Path.Combine(tempFolder, "code128.gif");
        string dataMatrixPath = Path.Combine(tempFolder, "datamatrix.gif");
        string combinedPath = Path.Combine(tempFolder, "combined.gif");
        string resultPath = Path.Combine(tempFolder, "results.txt");

        // Generate a QR code and save as GIF
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR"))
        {
            qrGenerator.Save(qrPath, BarCodeImageFormat.Gif);
        }

        // Generate a Code128 barcode and save as GIF
        using (var code128Generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123456"))
        {
            code128Generator.Save(code128Path, BarCodeImageFormat.Gif);
        }

        // Generate a DataMatrix barcode and save as GIF
        using (var dmGenerator = new BarcodeGenerator(EncodeTypes.DataMatrix, "DM123"))
        {
            dmGenerator.Save(dataMatrixPath, BarCodeImageFormat.Gif);
        }

        // Load the generated bitmaps and combine them side‑by‑side into a single image
        using (Bitmap qrBitmap = new Bitmap(qrPath))
        using (Bitmap code128Bitmap = new Bitmap(code128Path))
        using (Bitmap dmBitmap = new Bitmap(dataMatrixPath))
        {
            // Determine the dimensions of the combined image
            int combinedWidth = qrBitmap.Width + code128Bitmap.Width + dmBitmap.Width;
            int combinedHeight = Math.Max(qrBitmap.Height, Math.Max(code128Bitmap.Height, dmBitmap.Height));

            // Create a new bitmap to hold the combined image
            using (Bitmap combinedBitmap = new Bitmap(combinedWidth, combinedHeight))
            {
                using (Graphics g = Graphics.FromImage(combinedBitmap))
                {
                    // Fill background with white
                    g.Clear(Color.White);
                    int offsetX = 0;

                    // Draw each barcode image sequentially
                    g.DrawImage(qrBitmap, offsetX, 0, qrBitmap.Width, qrBitmap.Height);
                    offsetX += qrBitmap.Width;
                    g.DrawImage(code128Bitmap, offsetX, 0, code128Bitmap.Width, code128Bitmap.Height);
                    offsetX += code128Bitmap.Width;
                    g.DrawImage(dmBitmap, offsetX, 0, dmBitmap.Width, dmBitmap.Height);
                }

                // Save the combined bitmap as a GIF file
                combinedBitmap.Save(combinedPath, ImageFormat.Gif);
            }
        }

        // Verify that the combined GIF file was created successfully
        if (!File.Exists(combinedPath))
        {
            Console.WriteLine("Combined GIF file was not created.");
            return;
        }

        // Read barcodes from the combined GIF, specifying only the desired decode types
        using (BarCodeReader reader = new BarCodeReader(combinedPath, DecodeType.QR, DecodeType.Code128, DecodeType.DataMatrix))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the console and to a text file
            using (StreamWriter writer = new StreamWriter(resultPath))
            {
                foreach (BarCodeResult result in results)
                {
                    string line = $"{result.CodeTypeName}:{result.CodeText}";
                    Console.WriteLine(line);
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Total barcodes read: {results.Length}");
            Console.WriteLine($"Results written to: {resultPath}");
        }

        // Optional cleanup: delete the temporary folder and its contents
        // Directory.Delete(tempFolder, true);
    }
}