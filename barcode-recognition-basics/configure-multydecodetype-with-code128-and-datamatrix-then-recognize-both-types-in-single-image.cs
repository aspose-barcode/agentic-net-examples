// Title: Multi-Decode Barcode Recognition for Code128 and DataMatrix in a Single Image
// Description: Demonstrates how to generate Code128 and DataMatrix barcodes, combine them into one image, and configure MultiDecodeType to recognize both symbologies simultaneously.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, Bitmap handling with Aspose.Drawing, and BarCodeReader with MultiDecodeType for multi‑symbology detection. Developers often need to process images containing multiple barcode types, and this pattern illustrates the typical workflow of combining, saving, and decoding such images.
// Prompt: Configure MultyDecodeType with Code128 and DataMatrix, then recognize both types in a single image.
// Tags: barcode, multidecode, code128, datamatrix, generation, recognition, aspose.barcode, aspose.drawing, image processing

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates Code128 and DataMatrix barcodes, merges them into a single image,
/// and uses <see cref="MultiDecodeType"/> to recognize both barcode types in one pass.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, image composition, multi‑type decoding,
    /// and cleanup of temporary resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // -------------------- Generate Code128 barcode --------------------
        Bitmap code128Bmp;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "CODE128"))
        {
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0;
                code128Bmp = new Bitmap(ms);
            }
        }

        // -------------------- Generate DataMatrix barcode --------------------
        Bitmap dataMatrixBmp;
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "DMATRIX"))
        {
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0;
                dataMatrixBmp = new Bitmap(ms);
            }
        }

        // -------------------- Combine both barcodes into a single image --------------------
        int combinedWidth = code128Bmp.Width + dataMatrixBmp.Width;
        int combinedHeight = Math.Max(code128Bmp.Height, dataMatrixBmp.Height);
        string combinedPath = Path.Combine(tempFolder, "combined.png");
        using (var combined = new Bitmap(combinedWidth, combinedHeight))
        {
            using (var graphics = Graphics.FromImage(combined))
            {
                // Draw Code128 on the left
                graphics.DrawImage(code128Bmp, 0, 0);
                // Draw DataMatrix on the right
                graphics.DrawImage(dataMatrixBmp, code128Bmp.Width, 0);
            }
            combined.Save(combinedPath, ImageFormat.Png);
        }

        // Release individual barcode bitmaps
        code128Bmp.Dispose();
        dataMatrixBmp.Dispose();

        // -------------------- Configure MultiDecodeType for both symbologies --------------------
        var multiDecode = new MultiDecodeType(DecodeType.Code128, DecodeType.DataMatrix);

        // -------------------- Recognize both barcode types from the combined image --------------------
        using (var reader = new BarCodeReader(combinedPath, multiDecode))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
            }
        }

        // -------------------- Clean up temporary files and folder --------------------
        try
        {
            File.Delete(combinedPath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored: cleanup failures are non‑critical for this demo
        }
    }
}