// Title: Export and Import Barcode Generator State via XML with Proper FileStream Disposal
// Description: Demonstrates exporting a BarcodeGenerator's configuration to an XML file and importing it back, ensuring the FileStream is correctly disposed to avoid file locks.
// Category-Description: This example belongs to the Aspose.BarCode generation and persistence category. It showcases the use of BarcodeGenerator, its Parameters, ExportToXml, and ImportFromXml methods to serialize and deserialize barcode settings. Typical use cases include saving barcode configurations for later reuse, batch processing, or sharing settings across applications. Developers often need to manage file streams safely to prevent file locks, especially in automated or CI environments.
// Prompt: Ensure proper disposal of FileStream objects after calling ExportToXml to prevent file locks.
// Tags: barcode symbology, export, import, xml, file handling, aspose.barcode, code128, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple demonstration of exporting a barcode generator's state to XML,
/// importing it back, and generating a barcode image while correctly handling file streams.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export, import, and image generation workflow.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary directory and file paths for XML and PNG output.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo");
        Directory.CreateDirectory(tempDir);
        string xmlPath = Path.Combine(tempDir, "generator.xml");
        string outputPath = Path.Combine(tempDir, "generated.png");

        // --------------------------------------------------------------------
        // Create a barcode generator with Code128 symbology and sample data.
        // Adjust the X-dimension to control barcode module size.
        // --------------------------------------------------------------------
        BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678");
        generator.Parameters.Barcode.XDimension.Pixels = 2f;

        // --------------------------------------------------------------------
        // Export the generator's configuration to an XML file.
        // The FileStream is wrapped in a using block to guarantee disposal,
        // which releases the file lock immediately after writing.
        // --------------------------------------------------------------------
        using (FileStream fs = new FileStream(xmlPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            generator.ExportToXml(fs);
        } // FileStream disposed here.

        // --------------------------------------------------------------------
        // Import the previously saved configuration from the XML file.
        // This creates a new BarcodeGenerator instance with identical settings.
        // --------------------------------------------------------------------
        BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath);

        // --------------------------------------------------------------------
        // Generate and save the barcode image to verify that the import succeeded.
        // --------------------------------------------------------------------
        importedGenerator.Save(outputPath, BarCodeImageFormat.Png);

        // --------------------------------------------------------------------
        // Output the locations of the generated files for reference.
        // --------------------------------------------------------------------
        Console.WriteLine($"Exported XML: {xmlPath}");
        Console.WriteLine($"Generated barcode image: {outputPath}");
    }
}