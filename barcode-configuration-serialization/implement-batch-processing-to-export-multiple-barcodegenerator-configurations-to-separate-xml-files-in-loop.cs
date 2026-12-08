// Title: Batch Export Multiple Barcode Configurations to XML
// Description: Demonstrates how to generate several barcodes with different symbologies and export each generator's configuration to a separate XML file, optionally saving a PNG image for verification.
// Category-Description: This example belongs to the Aspose.BarCode generation and export category, showcasing the use of BarcodeGenerator, its Parameters, and ExportToXml method. Typical use cases include batch creation of barcode definitions for later reuse, integration with inventory systems, or automated documentation pipelines. Developers often need to programmatically configure multiple barcodes and persist their settings in XML for downstream processing.
// Prompt: Implement batch processing to export multiple BarcodeGenerator configurations to separate XML files in a loop.
// Tags: barcode symbology, batch processing, xml export, aspose.barcode, generation, image output

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of batch processing multiple barcode configurations,
/// exporting each configuration to an XML file and optionally generating a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, defines barcode configurations,
    /// iterates through them, and exports each configuration to XML and PNG files.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for the batch export
        string outputFolder = Path.Combine(Path.GetTempPath(), "BatchExport_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define a list of barcode configurations (symbology, code text, output file name)
        var configs = new List<(BaseEncodeType encodeType, string codeText, string fileName)>
        {
            (EncodeTypes.Code128, "ABC123456", "Code128.xml"),
            (EncodeTypes.QR, "https://example.com", "QR.xml"),
            (EncodeTypes.Pdf417, "Sample PDF417 Data", "Pdf417.xml"),
            (EncodeTypes.DataMatrix, "DM12345", "DataMatrix.xml"),
            (EncodeTypes.Aztec, "AztecSample", "Aztec.xml")
        };

        // Process each configuration in the list
        foreach (var (encodeType, codeText, fileName) in configs)
        {
            try
            {
                // Initialize BarcodeGenerator with the specified symbology and code text
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    // Set a common parameter (example: X-dimension in pixels)
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;

                    // Export the generation state to an XML file
                    string xmlPath = Path.Combine(outputFolder, fileName);
                    generator.ExportToXml(xmlPath);

                    // Optionally, generate a PNG image to verify the configuration
                    string imagePath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(fileName) + ".png");
                    generator.Save(imagePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Exported {fileName} and image successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to process {fileName}: {ex.Message}");
            }
        }

        Console.WriteLine($"Batch export completed. Files are located in: {outputFolder}");
    }
}