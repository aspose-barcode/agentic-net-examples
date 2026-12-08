// Title: Export BarCodeReader configuration to XML with high quality settings
// Description: Demonstrates how to export the configuration of Aspose.BarCode's BarCodeReader using the HighQuality setting to an XML file. The example shows creating a reader, adjusting quality, and saving the settings without serializing images or results.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, illustrating how to work with BarCodeReader's QualitySettings and export its configuration via ExportToXml. Developers often need to persist reader settings for reuse across applications or environments, and this snippet shows the typical workflow using BarCodeReader, QualitySettings, and XML serialization. It is useful for scenarios such as batch processing setups, automated testing, or deployment pipelines where consistent reader behavior is required.
// Prompt: Export BarCodeReader configuration using QualitySettings.HighQuality to a local XML file using ExportToXml; source images, target symbologies and decoded results are not serialized.
// Tags: barcode, configuration, export, xml, qualitysettings, highquality, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that exports the BarCodeReader configuration to an XML file
/// using high‑quality settings. No source images, symbologies, or decoded results
/// are serialized; only the reader's configuration is saved.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarCodeReader, sets its QualitySettings
    /// to HighQuality, and exports the configuration to a local XML file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output XML file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "readerConfig.xml");

        // Initialize BarCodeReader within a using block to ensure proper disposal.
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Apply high‑quality settings to the reader.
            reader.QualitySettings = QualitySettings.HighQuality;

            // Export the reader's configuration (without images or results) to XML.
            reader.ExportToXml(outputPath);
        }

        // Inform the user that the export operation completed successfully.
        Console.WriteLine($"Exported BarCodeReader configuration to {outputPath}");
    }
}