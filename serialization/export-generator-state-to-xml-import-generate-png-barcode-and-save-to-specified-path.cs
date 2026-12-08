// Title: Export and Import Barcode Generator State to XML and Generate PNG
// Description: Demonstrates exporting a BarcodeGenerator's configuration to an XML file, importing it back, and creating a PNG barcode image saved to a specified location.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It shows how to use the BarcodeGenerator class to configure a barcode, persist its settings with ExportToXml, restore them with ImportFromXml, and produce an image using Save. Developers working with barcode creation often need to store generator configurations for reuse or sharing across applications, making XML serialization a common practice.
// Prompt: Export generator state to XML, import, generate PNG barcode, and save to specified path.
// Tags: qr, export, import, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting a barcode generator's state to XML, importing it,
/// generating a PNG barcode image, and saving the image to a specified path.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the export, import, and image generation steps.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated files.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define file paths for the XML state file and the resulting PNG image.
        string xmlPath = Path.Combine(outputDir, "generator.xml");
        string pngPath = Path.Combine(outputDir, "barcode.png");

        // Create a barcode generator, configure its properties, and export its state to XML.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleCode"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.ExportToXml(xmlPath);
        }

        // Import the generator state from the XML file and generate the barcode image.
        BarcodeGenerator importedGenerator = null;
        try
        {
            importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath);
            importedGenerator.Save(pngPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode image saved to: {pngPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during import or generation: {ex.Message}");
        }
        finally
        {
            // Ensure the imported generator is properly disposed.
            if (importedGenerator != null)
                importedGenerator.Dispose();
        }
    }
}