// Title: Generate Code128 barcode with audit logging using Aspose.BarCode
// Description: This example creates a Code128 barcode image, saves it to disk, and records the generation parameters and verification results in an audit log file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition workflows. It utilizes BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and shows typical configuration of visual parameters, image format, and error handling. Developers working with barcode automation, inventory systems, or document processing often need to generate barcodes, validate them, and maintain audit trails of operations.
// Prompt: Implement logging of barcode generation parameters and outcomes using .NET built‑in logging framework for audit trails.
// Tags: barcode, code128, generation, recognition, png, aspose.barcode, logging, audit

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, saving, and audit logging using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a barcode, logs parameters, saves the image, and verifies it.
    /// </summary>
    static void Main()
    {
        // Define output directory and file paths
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        string imagePath = Path.Combine(outputDir, "barcode.png");
        string logPath = Path.Combine(outputDir, "audit_log.txt");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize the audit log with a header line
        File.WriteAllText(logPath, $"Audit Log - {DateTime.UtcNow:u}{Environment.NewLine}");

        // Barcode generation parameters
        string codeText = "Sample123";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Log the input parameters for audit purposes
        AppendLog(logPath, "Generating barcode:");
        AppendLog(logPath, $"  Encode Type : {encodeType.TypeName}");
        AppendLog(logPath, $"  Code Text   : {codeText}");
        AppendLog(logPath, $"  Output File : {imagePath}");

        try
        {
            // Create and configure the barcode generator
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Visual appearance settings
                generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                generator.Parameters.Resolution = 300f;
                generator.Parameters.ImageWidth.Pixels = 300f;
                generator.Parameters.ImageHeight.Pixels = 150f;
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Barcode.BarHeight.Point = 50f;
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                generator.Parameters.RotationAngle = 0f;

                // Save the generated barcode image to file
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            AppendLog(logPath, "Barcode image saved successfully.");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during generation
            AppendLog(logPath, $"Error during barcode generation: {ex.Message}");
            return;
        }

        // Verify the generated barcode by reading it back
        try
        {
            if (!File.Exists(imagePath))
            {
                AppendLog(logPath, "Generated image file not found for reading.");
                return;
            }

            using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                var results = reader.ReadBarCodes();
                if (results != null && results.Length > 0)
                {
                    var decodedText = results[0].CodeText;
                    AppendLog(logPath, $"Decoded CodeText: {decodedText}");
                    AppendLog(logPath, $"Decoding successful: {decodedText == codeText}");
                }
                else
                {
                    AppendLog(logPath, "No barcode detected in the generated image.");
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during reading/validation
            AppendLog(logPath, $"Error during barcode reading: {ex.Message}");
        }

        // Final entry indicating completion of the audit process
        AppendLog(logPath, $"Audit completed at {DateTime.UtcNow:u}");
    }

    /// <summary>
    /// Appends a timestamped message to the specified log file.
    /// </summary>
    /// <param name="logFile">Path to the log file.</param>
    /// <param name="message">Message to log.</param>
    static void AppendLog(string logFile, string message)
    {
        File.AppendAllText(logFile, $"{DateTime.UtcNow:u} - {message}{Environment.NewLine}");
    }
}