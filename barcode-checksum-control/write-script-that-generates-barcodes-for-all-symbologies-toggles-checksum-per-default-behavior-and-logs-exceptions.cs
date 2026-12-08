// Title: Generate Barcodes for All Symbologies with Checksum Toggle and Exception Logging
// Description: The example iterates through every supported barcode symbology, creates images with checksum enabled and disabled, and records any errors that occur.
// Category-Description: This sample belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator class together with EncodeTypes enumeration to produce barcode images. Developers often need to batch‑create barcodes across multiple symbologies, control checksum settings, and capture failures for diagnostics. The code shows typical usage of BarcodeGenerator, Parameters.Barcode.IsChecksumEnabled, and file handling for output and logging.
// Prompt: Write a script that generates barcodes for all symbologies, toggles checksum per default behavior, and logs exceptions.
// Tags: barcode, symbology, checksum, generation, logging, exception, aspose.barcode, barcodegenerator, png

using System;
using System.IO;
using System.Text;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of barcode images for every supported symbology,
/// toggling the checksum setting, and logging any exceptions that occur.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output directory, iterates over all
    /// symbologies, generates barcode images with checksum enabled and disabled,
    /// and writes a log file for any errors.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated barcodes and log file.
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string logPath = Path.Combine(outputDir, "log.txt");

        // Retrieve all public static fields of EncodeTypes (each represents a barcode symbology).
        FieldInfo[] fields = typeof(EncodeTypes).GetFields(BindingFlags.Public | BindingFlags.Static);
        foreach (FieldInfo field in fields)
        {
            // Skip fields that are not of type BaseEncodeType.
            if (field.FieldType != typeof(BaseEncodeType))
                continue;

            // Resolve the EncodeType instance and its friendly name.
            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
            string typeName = encodeType.TypeName;
            string codeText = "1234567890";

            // ---------- Generate barcode with checksum enabled (default behavior) ----------
            try
            {
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
                    string filePath = Path.Combine(outputDir, $"{typeName}_ChecksumOn.png");
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }
            }
            catch (Exception ex)
            {
                LogException(logPath, typeName, "Enable", ex);
            }

            // ---------- Generate barcode with checksum disabled ----------
            try
            {
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
                    string filePath = Path.Combine(outputDir, $"{typeName}_ChecksumOff.png");
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }
            }
            catch (Exception ex)
            {
                LogException(logPath, typeName, "Disable", ex);
            }
        }

        Console.WriteLine($"Barcode generation completed. Output folder: {outputDir}");
    }

    /// <summary>
    /// Writes exception details to both the console and a log file.
    /// </summary>
    /// <param name="logPath">Full path to the log file.</param>
    /// <param name="symbology">Name of the barcode symbology being processed.</param>
    /// <param name="action">Action attempted (e.g., "Enable" or "Disable").</param>
    /// <param name="ex">The caught exception.</param>
    static void LogException(string logPath, string symbology, string action, Exception ex)
    {
        string message = $"[{DateTime.Now}] Symbology: {symbology}, Action: {action}, Exception: {ex.Message}";
        Console.WriteLine(message);
        try
        {
            File.AppendAllText(logPath, message + Environment.NewLine);
        }
        catch
        {
            // Suppress any logging failures to avoid secondary errors.
        }
    }
}