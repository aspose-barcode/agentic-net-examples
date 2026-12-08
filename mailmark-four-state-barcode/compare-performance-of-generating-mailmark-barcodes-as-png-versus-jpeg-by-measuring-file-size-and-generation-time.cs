// Title: Performance comparison of Mailmark barcode generation in PNG vs JPEG
// Description: Demonstrates generating a Mailmark 2D barcode as PNG and JPEG, measuring file size and generation time.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator with Mailmark2DCodetext, illustrating typical scenarios where developers need to create high‑density Mailmark barcodes and evaluate output formats for storage or transmission efficiency. Key API classes include Mailmark2DCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat, commonly used for postal and logistics applications.
// Prompt: Compare performance of generating Mailmark barcodes as PNG versus JPEG by measuring file size and generation time.
// Tags: mailmark, barcode, performance, png, jpeg, file-size, generation-time, aspose.barcode, complexbarcode

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates measuring generation time and file size for Mailmark 2D barcodes saved as PNG and JPEG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary folder, generates PNG and JPEG Mailmark barcodes,
    /// and prints timing and size information to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the generated barcode images
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkPerf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Configure common Mailmark 2D codetext parameters
        Mailmark2DCodetext mailmark = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DataMatrixType = Mailmark2DType.Type_7,
            CustomerContent = "CUST01"
        };

        // ---------- PNG generation ----------
        string pngPath = Path.Combine(outputDir, "mailmark.png");
        Stopwatch swPng = Stopwatch.StartNew(); // Start timing PNG generation
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set barcode module size (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save barcode as PNG
            generator.Save(pngPath, BarCodeImageFormat.Png);
        }
        swPng.Stop(); // Stop timing PNG generation
        long pngSize = new FileInfo(pngPath).Length; // Get PNG file size in bytes

        // ---------- JPEG generation ----------
        string jpegPath = Path.Combine(outputDir, "mailmark.jpg");
        Stopwatch swJpeg = Stopwatch.StartNew(); // Start timing JPEG generation
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Reuse the same module size for JPEG
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save barcode as JPEG
            generator.Save(jpegPath, BarCodeImageFormat.Jpeg);
        }
        swJpeg.Stop(); // Stop timing JPEG generation
        long jpegSize = new FileInfo(jpegPath).Length; // Get JPEG file size in bytes

        // Output the measured times and file sizes
        Console.WriteLine($"PNG  - Time: {swPng.ElapsedMilliseconds} ms, Size: {pngSize} bytes");
        Console.WriteLine($"JPEG - Time: {swJpeg.ElapsedMilliseconds} ms, Size: {jpegSize} bytes");
        Console.WriteLine($"Generated files are located in: {outputDir}");
    }
}