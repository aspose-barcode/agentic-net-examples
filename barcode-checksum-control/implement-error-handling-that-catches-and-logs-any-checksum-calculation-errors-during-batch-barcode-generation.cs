// Title: Batch barcode generation with optional checksum handling
// Description: Demonstrates generating multiple barcodes in a temporary folder, optionally disabling checksum, and logging results.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use BarcodeGenerator, set barcode parameters such as checksum and colors, and save images. Typical use cases include batch creation of barcodes for inventory, shipping labels, or product catalogs where developers need to control checksum behavior and capture generation outcomes. The snippet illustrates error handling and logging for robust batch processing.
// Prompt: Implement error handling that catches and logs any checksum calculation errors during batch barcode generation.
// Tags: barcode generation, checksum, batch processing, error handling, aspose.barcode, png output, logging

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates batch generation of barcodes with optional checksum disabling and error logging.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary batch folder, generates barcodes, and logs successes or errors.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "BatchBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Define the path for the generation log file
        string logPath = Path.Combine(batchFolder, "generation_log.txt");

        // Define batch items: encode type, code text, and whether to disable checksum
        var batchItems = new List<(BaseEncodeType Encode, string Text, bool DisableChecksum)>
        {
            (EncodeTypes.Code39, "CODE39", false),
            (EncodeTypes.Code39, "CODE39", true),          // optional checksum disabled
            (EncodeTypes.Code128, "CODE128", false),
            (EncodeTypes.Code128, "CODE128", true),       // will cause checksum error
            (EncodeTypes.Codabar, "-12345-", false)
        };

        int index = 1;
        foreach (var item in batchItems)
        {
            // Build a unique file name for each barcode image
            string fileName = $"Barcode_{index}_{item.Encode.GetType().Name}_{item.Text}.png";
            string filePath = Path.Combine(batchFolder, fileName);

            try
            {
                // Initialize the barcode generator with the specified type and text
                using (var generator = new BarcodeGenerator(item.Encode, item.Text))
                {
                    // Disable checksum if requested for this item
                    if (item.DisableChecksum)
                    {
                        generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
                    }

                    // Set visual appearance: black bars on white background
                    generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                    generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                    // Save the generated barcode as a PNG image
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                // Output success message to console and log file
                Console.WriteLine($"Generated barcode: {filePath}");
                AppendLog(logPath, $"SUCCESS: {fileName}");
            }
            catch (Exception ex)
            {
                // Capture any errors (including checksum calculation errors), report, and log them
                string message = $"ERROR generating {fileName}: {ex.Message}";
                Console.WriteLine(message);
                AppendLog(logPath, message);
            }

            index++;
        }

        // Indicate completion and provide the location of the log file
        Console.WriteLine($"Batch processing completed. Log file: {logPath}");
    }

    /// <summary>
    /// Appends a timestamped message to the specified log file. If logging fails, writes a fallback message to the console.
    /// </summary>
    /// <param name="logFile">Full path to the log file.</param>
    /// <param name="message">Message to record.</param>
    static void AppendLog(string logFile, string message)
    {
        try
        {
            using (var writer = new StreamWriter(logFile, true))
            {
                writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            }
        }
        catch
        {
            // If logging fails, write to console only
            Console.WriteLine("Failed to write to log file.");
        }
    }
}