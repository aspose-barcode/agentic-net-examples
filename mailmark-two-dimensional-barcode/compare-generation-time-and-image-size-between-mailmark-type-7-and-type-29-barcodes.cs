// Title: Mailmark Type 7 vs Type 29 Generation Time and Image Size Comparison
// Description: Demonstrates how to generate Mailmark 2D barcodes of type 7 and type 29, measuring the time taken and resulting image file size.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex 2‑D barcodes such as Mailmark. It showcases the use of Mailmark2DCodetext, ComplexBarcodeGenerator, and related parameters to create PNG images, a common task for developers needing to compare performance and output size of different Mailmark types.
// Prompt: Compare generation time and image size between Mailmark type 7 and type 29 barcodes.
// Tags: mailmark, barcode, generation, performance, image size, c#, aspose.barcode, complexbarcode, png

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Generates Mailmark barcodes of two different types, measures generation time,
/// and reports the resulting image file sizes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary directory and runs the comparison for
    /// Mailmark type 7 and type 29.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the output images.
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkComparison_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Generate and compare type 7 barcode.
        CompareAndReport("Type7", Mailmark2DType.Type_7, tempDir);
        // Generate and compare type 29 barcode.
        CompareAndReport("Type29", Mailmark2DType.Type_29, tempDir);
    }

    /// <summary>
    /// Generates a Mailmark barcode of the specified type, measures the time taken,
    /// saves the image, and writes the generation time and file size to the console.
    /// </summary>
    /// <param name="label">Label used for output file naming and console reporting.</param>
    /// <param name="type">The Mailmark 2D type (e.g., Type_7 or Type_29).</param>
    /// <param name="outputDir">Directory where the generated PNG will be saved.</param>
    static void CompareAndReport(string label, Mailmark2DType type, string outputDir)
    {
        // Configure the Mailmark data payload.
        var mailmark = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            CustomerContent = "CUST01",
            DataMatrixType = type
        };

        // Determine the full file path for the PNG image.
        string filePath = Path.Combine(outputDir, $"Mailmark_{label}.png");
        var stopwatch = new Stopwatch();

        // Start timing the barcode generation.
        stopwatch.Start();
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the X-dimension (module size) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode as a PNG file.
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
        // Stop timing after the image has been saved.
        stopwatch.Stop();

        // Retrieve the size of the generated file.
        long fileSize = new FileInfo(filePath).Length;
        // Output the results.
        Console.WriteLine($"{label}: Generation Time = {stopwatch.ElapsedMilliseconds} ms, Image Size = {fileSize} bytes");
    }
}