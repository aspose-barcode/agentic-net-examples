// Title: Export BarCodeReader Default Configuration to XML
// Description: Demonstrates how to export the default settings of Aspose.BarCode's BarCodeReader to an XML file. The exported file contains only the reader configuration, not source images or decoded results.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category. It showcases the BarCodeReader class and its ExportToXml method, which developers use to persist reader settings for later reuse, configuration versioning, or deployment across environments. Typical scenarios include saving default or customized reader options without embedding image data or decoded results, enabling lightweight configuration files for CI pipelines or automated testing.
// Prompt: Export BarCodeReader configuration with default settings to a local XML file using ExportToXml; source images, target symbologies and decoded results are not serialized.
// Tags: barcode, configuration, export, xml, barcodereader

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a simple console application that exports the default configuration
/// of <see cref="BarCodeReader"/> to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary XML file containing
    /// the default BarCodeReader settings and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Build a temporary file path for the exported configuration.
        string outputPath = Path.Combine(Path.GetTempPath(), "BarCodeReaderConfig.xml");

        // Ensure the target directory exists before attempting to write the file.
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Instantiate BarCodeReader with default settings and export its configuration.
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Export only the reader configuration; images, symbologies, and results are omitted.
            reader.ExportToXml(outputPath);
        }

        // Inform the user where the configuration file has been saved.
        Console.WriteLine($"BarCodeReader configuration exported to: {outputPath}");
    }
}