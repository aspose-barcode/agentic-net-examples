// Title: Export BarCodeReader configuration to XML with high performance settings
// Description: Demonstrates how to export the configuration of a BarCodeReader set to high‑performance mode to an XML file. The example shows creating a temporary file path, applying QualitySettings, and saving the configuration without serializing source images or decoded results.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, illustrating how to persist BarCodeReader settings using the ExportToXml method. It highlights key API classes such as BarCodeReader and QualitySettings, useful for developers who need to store or transfer barcode reader configurations across environments or sessions, while excluding image data and decoding results.
// Prompt: Export BarCodeReader configuration using QualitySettings.HighPerformance to a local XML file using ExportToXml; source images, target symbologies and decoded results are not serialized.
// Tags: barcode, configuration, export, xml, qualitysettings, highperformance, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates exporting BarCodeReader configuration to an XML file using high‑performance quality settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a BarCodeReader, sets high‑performance quality, and exports its configuration to a temporary XML file.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the system's temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "BarCodeReaderConfig.xml");

        // Initialize BarCodeReader within a using block to ensure proper disposal
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Apply high‑performance quality settings to the reader
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Export the reader's configuration to an XML file (source images and results are not serialized)
            reader.ExportToXml(outputPath);
        }

        // Inform the user where the configuration file has been saved
        Console.WriteLine($"BarCodeReader configuration exported to: {outputPath}");
    }
}