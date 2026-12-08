// Title: Barcode Generation with Diagnostic Logging
// Description: Generates a Code128 barcode, saves it as a PNG image, and logs generation parameters, execution time, and any warnings.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes. Typical use cases include producing barcodes for product labeling, inventory tracking, and point‑of‑sale systems. Developers often need to configure visual parameters, handle errors, and log diagnostic information for troubleshooting and performance monitoring.
// Prompt: Create a diagnostic logger that records barcode generation time, parameters, and any warnings.
// Tags: barcode symbology, generation, png, logging, aspose.barcode, code128, diagnostics

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation with detailed diagnostic logging.
/// </summary>
class Program
{
    // Path to the diagnostic log file (temporary directory)
    static readonly string LogFilePath = Path.Combine(Path.GetTempPath(), "barcode_log.txt");

    /// <summary>
    /// Writes a log entry to both the console and the log file.
    /// </summary>
    /// <param name="message">The message to log.</param>
    static void Log(string message)
    {
        Console.WriteLine(message);
        try
        {
            File.AppendAllText(LogFilePath, $"{DateTime.Now:O} {message}{Environment.NewLine}");
        }
        catch
        {
            // Ignored – logging failure should not stop execution
        }
    }

    /// <summary>
    /// Main entry point. Generates a barcode, saves it, and records diagnostic information.
    /// </summary>
    static void Main()
    {
        // Ensure a fresh log file for each run
        try
        {
            if (File.Exists(LogFilePath))
                File.Delete(LogFilePath);
        }
        catch
        {
            // Ignored – failure to delete old log should not stop execution
        }

        Log("Barcode generation started.");

        // Start timing the barcode generation process
        Stopwatch sw = new Stopwatch();
        sw.Start();

        try
        {
            // Create a BarcodeGenerator for Code128 symbology with sample text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                // Configure visual and technical parameters
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.ImageWidth.Pixels = 300f;
                generator.Parameters.ImageHeight.Pixels = 150f;
                generator.Parameters.Resolution = 300f;
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                generator.Parameters.RotationAngle = 0f;

                // Log the configured parameters for diagnostics
                Log($"EncodeType: {generator.BarcodeType.TypeName}");
                Log($"CodeText: {generator.CodeText}");
                Log($"XDimension (pt): {generator.Parameters.Barcode.XDimension.Point}");
                Log($"ImageWidth (px): {generator.Parameters.ImageWidth.Pixels}");
                Log($"ImageHeight (px): {generator.Parameters.ImageHeight.Pixels}");
                Log($"Resolution (dpi): {generator.Parameters.Resolution}");
                Log($"BarColor: {generator.Parameters.Barcode.BarColor}");
                Log($"BackColor: {generator.Parameters.BackColor}");
                Log($"RotationAngle: {generator.Parameters.RotationAngle}");

                // Save the generated barcode image to a temporary PNG file
                string outputPath = Path.Combine(Path.GetTempPath(), "sample_barcode.png");
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Log($"Barcode saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Record any warnings or errors encountered during generation
            Log($"Warning: {ex.GetType().Name} - {ex.Message}");
        }
        finally
        {
            // Stop timing and log the elapsed time
            sw.Stop();
            Log($"Barcode generation time: {sw.ElapsedMilliseconds} ms");
            Log("Barcode generation completed.");
        }
    }
}