// Title: Suppress filler 'z' symbols in Australia Post CTable barcode reading
// Description: Demonstrates generating an Australia Post barcode in CTable mode and configuring the reader to ignore ending filling patterns, eliminating extra 'z' characters from the decoded result.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on Australia Post symbology. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and specific AustraliaPost settings such as EncodingTable and IgnoreEndingFillingPatternsForCTable. Developers working with postal barcode standards often need to customize encoding tables and handle filler symbols; this snippet provides a concise reference for those common tasks.
// Prompt: Enable AustraliaPostSettings.IgnoreEndingFillingPatternsForCTable to suppress filler "z" symbols in CTable mode.
// Tags: australia post, barcode, ctable, ignoreendingfillingpatterns, generation, recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates an Australia Post barcode in CTable mode, reads it while ignoring filler patterns,
/// and cleans up temporary files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary directory, generates a barcode,
    /// reads it with specific settings, outputs the decoded text, and removes temporary artifacts.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "AustraliaPostCTable.png");

        // ------------------------------------------------------------
        // Generate an Australia Post barcode using CTable encoding
        // ------------------------------------------------------------
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567END"))
        {
            // Set visual parameters
            gen.Parameters.Barcode.XDimension.Pixels = 4f;
            gen.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Configure the barcode to use CTable encoding
            gen.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the barcode image as PNG
            gen.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read the generated barcode while ignoring ending filler patterns
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Ensure the reader interprets the barcode using CTable
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Suppress filler "z" symbols at the end of the decoded text
            reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = true;

            // Iterate through all detected barcodes and output their text
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
            }
        }

        // ------------------------------------------------------------
        // Clean up temporary files and directories
        // ------------------------------------------------------------
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored: cleanup failures are non‑critical for the demo
        }
    }
}