// Title: Disable checksum for obligatory-checksum barcode and log exception
// Description: Demonstrates attempting to disable checksum on a barcode symbology that requires it, catching the resulting exception, and writing the error details to a log file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on checksum handling and error logging. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes, manipulate checksum settings, and handle exceptions. Developers working with barcode generation often need to manage checksum requirements and log issues for diagnostics, making this pattern useful for robust barcode processing pipelines.
// Prompt: Implement a feature that logs the exception message when disabling checksum for an obligatory‑checksum barcode to a file.
// Tags: barcode, checksum, exception-logging, png, aspose.barcode, generation, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates disabling checksum for a barcode that requires it and logging any exception.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define paths for the generated barcode image and the log file in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "ObligatoryChecksumDemo.png");
        string logPath = Path.Combine(Path.GetTempPath(), "checksum_log.txt");

        try
        {
            // Create a barcode generator for Code128 with sample data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Attempt to disable checksum for a symbology that mandates it.
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

                // Save the barcode image; this will throw because the checksum is obligatory.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }
        catch (Exception ex)
        {
            // Build a log entry with timestamp and exception details.
            string logMessage = $"{DateTime.Now:u} - Exception disabling checksum: {ex.Message}{Environment.NewLine}";

            // Append the log entry to the designated log file.
            File.AppendAllText(logPath, logMessage);

            // Inform the user where the exception was logged.
            Console.WriteLine("Exception logged to: " + logPath);
        }

        // Indicate that the program has completed its execution.
        Console.WriteLine("Program finished.");
    }
}