// Title: Serialize and Reload Barcode Generator Settings to XML
// Description: Demonstrates how to serialize barcode generation settings, including checksum enablement, to an XML file and later import those settings to recreate the barcode.
// Category-Description: This example belongs to the Aspose.BarCode settings management category, illustrating the use of BarcodeGenerator, its Parameters, and ExportToXml/ImportFromXml methods. Developers often need to persist barcode configuration for reuse across sessions or environments, such as saving checksum options, colors, and symbology. The snippet shows a typical workflow for exporting settings to XML and reloading them to generate identical barcodes.
// Prompt: Serialize barcode generation settings, including IsChecksumEnabled, to XML and reload them later.
// Tags: code39, checksum, xml, serialization, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates serialization of barcode generation settings to XML and reloading them.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode, saves its settings to XML, reloads them, and generates images.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare temporary directory and file paths for all outputs
        // ------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string originalImagePath = Path.Combine(tempDir, "barcode_original.png");
        string loadedImagePath = Path.Combine(tempDir, "barcode_loaded.png");
        string xmlPath = Path.Combine(tempDir, "generator_settings.xml");

        // ------------------------------------------------------------
        // Create a barcode generator, configure checksum, and save the image
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "12345"))
        {
            // Enable checksum explicitly (optional for Code39)
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Optional visual settings
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the original barcode image
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Export generation settings to XML for later reuse
            generator.ExportToXml(xmlPath);
        }

        // ------------------------------------------------------------
        // Import the settings from XML and generate a new barcode image
        // ------------------------------------------------------------
        using (var loadedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Verify that the checksum setting was restored
            EnableChecksum checksumSetting = loadedGenerator.Parameters.Barcode.IsChecksumEnabled;
            Console.WriteLine($"IsChecksumEnabled after import: {checksumSetting}");

            // Save the barcode generated from imported settings
            loadedGenerator.Save(loadedImagePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Output paths for reference
        // ------------------------------------------------------------
        Console.WriteLine($"Original image saved to: {originalImagePath}");
        Console.WriteLine($"Loaded image saved to: {loadedImagePath}");
        Console.WriteLine($"XML settings saved to: {xmlPath}");
    }
}