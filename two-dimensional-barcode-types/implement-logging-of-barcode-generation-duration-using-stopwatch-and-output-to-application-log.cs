// Title: Generate Code128 barcode with duration logging
// Description: Creates a Code128 barcode image, measures generation time using Stopwatch, and logs details to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcode images. Typical use cases include creating barcodes for product labeling, inventory tracking, and point‑of‑sale systems, where developers often need to log generation performance for monitoring or debugging purposes.
// Prompt: Implement logging of barcode generation duration using Stopwatch and output to application log.
// Tags: barcode symbology, generation, performance, logging, code128, png, aspose.barcode, stopwatch

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation with performance logging using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a Code128 barcode, measures the generation time,
    /// writes a log entry to a file, and outputs the log message to the console.
    /// </summary>
    static void Main()
    {
        // Define and create a temporary output directory for the barcode image and log file.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build full file paths for the barcode image and the log file.
        string barcodePath = Path.Combine(outputDir, "barcode.png");
        string logPath = Path.Combine(outputDir, "log.txt");

        // Set the barcode content and symbology type.
        string codeText = "1234567890";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Initialize the barcode generator with the specified type and text.
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Adjust the X-dimension (module width) of the barcode.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Start timing the barcode generation.
            var stopwatch = Stopwatch.StartNew();

            // Save the generated barcode as a PNG image.
            generator.Save(barcodePath, BarCodeImageFormat.Png);

            // Stop the timer after the save operation completes.
            stopwatch.Stop();

            // Compose a log message containing details of the operation.
            string logMessage = $"Generated barcode '{codeText}' as {encodeType} in {stopwatch.ElapsedMilliseconds} ms. Saved to {barcodePath}";

            // Output the log message to the console.
            Console.WriteLine(logMessage);

            // Append the log message to the log file.
            File.AppendAllText(logPath, logMessage + Environment.NewLine);
        }
    }
}