// Title: Serialize BarcodeGenerator with Multi‑Line Text and Verify Preservation
// Description: Demonstrates how to generate a PDF417 barcode containing multi‑line text, export the generator state to XML, import it back, and confirm that line breaks are retained.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes, persist their configuration via ExportToXml, and restore it with ImportFromXml. Typical scenarios include saving barcode settings for later reuse, transferring configurations between services, or version‑controlling barcode definitions. Developers working with barcode persistence often need to ensure that text formatting, such as line breaks, survives the round‑trip.
// Prompt: Serialize a BarcodeGenerator with multi‑line text and verify line breaks are preserved after import.
// Tags: pdf417, barcode, serialization, xml, multiline, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates serialization and deserialization of a <see cref="BarcodeGenerator"/> with multi‑line text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, saves its XML representation, reloads it, and checks that line breaks are preserved.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for all output files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the original barcode image, the imported image, and the XML state file
        string originalImagePath = Path.Combine(tempDir, "original.png");
        string importedImagePath = Path.Combine(tempDir, "imported.png");
        string xmlPath = Path.Combine(tempDir, "generator.xml");

        // Multi‑line text to be encoded; uses Windows line endings (\r\n)
        string multiLineText = "First line\r\nSecond line\r\nThird line";

        // ------------------------------------------------------------
        // Create the original barcode and export its state to XML
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, multiLineText))
        {
            // Configure PDF417 specific parameters
            generator.Parameters.Barcode.Pdf417.Rows = 12;
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Ensure that line breaks are not removed during rendering
            generator.Parameters.Barcode.CodeTextParameters.NoWrap = false;

            // Save the barcode image as PNG
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Export the full generator configuration to an XML file
            generator.ExportToXml(xmlPath);
        }

        // ------------------------------------------------------------
        // Import the barcode generator from XML and verify code text
        // ------------------------------------------------------------
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Compare the imported CodeText with the original multi‑line string
            bool codeTextPreserved = importedGenerator.CodeText == multiLineText;

            // Save the re‑generated barcode image to verify visual consistency
            importedGenerator.Save(importedImagePath, BarCodeImageFormat.Png);

            // Output verification results
            Console.WriteLine($"CodeText preserved after import: {codeTextPreserved}");
            Console.WriteLine($"Original image saved to: {originalImagePath}");
            Console.WriteLine($"Imported image saved to: {importedImagePath}");
        }
    }
}