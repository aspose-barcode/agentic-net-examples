// Title: Import MacroPdf417 Generator State from XML and Save as PNG
// Description: Demonstrates how to export a MacroPdf417 barcode generator's state to XML, import it back, and save the resulting barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator for MacroPdf417 symbology, XML serialization via ExportToXml/ImportFromXml, and image output with BarCodeImageFormat. Developers working with barcode persistence, state transfer, or batch processing often need to serialize generator settings to XML and later recreate barcodes without reconfiguring parameters.
// Prompt: Import MacroPdf417 generator state from an XML MemoryStream and save the PNG barcode.
// Tags: macro pdf417, barcode generation, xml serialization, png output, aspose.barcode, exporttoxml, importfromxml

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that shows how to export a MacroPdf417 barcode generator's configuration to XML,
/// import the configuration from the XML stream, and save the resulting barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export/import workflow and writes the PNG file to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated PNG file
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting PNG image
        string outputPath = Path.Combine(outputDir, "MacroPdf417FromXml.png");

        // Create a MacroPdf417 barcode generator and configure its parameters
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Aspose.Barcode"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;               // Set module width
            generator.Parameters.Barcode.Pdf417.Columns = 4;                  // Define number of columns
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;  // Assign a file identifier for macro mode
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 12;    // Set the segment identifier
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 20; // Total number of segments

            // Export the current generator state to an in‑memory XML stream
            using (var ms = new MemoryStream())
            {
                generator.ExportToXml(ms);
                ms.Position = 0; // Reset stream position for reading

                // Import a new generator instance from the XML stream
                BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(ms);

                // Save the imported generator's barcode as a PNG image
                importedGenerator.Save(outputPath, BarCodeImageFormat.Png);
                importedGenerator.Dispose();
            }
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}