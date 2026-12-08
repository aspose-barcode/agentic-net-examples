// Title: Export Barcode Generator State to XML and Regenerate PNG
// Description: Demonstrates exporting a BarcodeGenerator's configuration to an XML stream, resetting the stream, importing the configuration back, and creating a PNG barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to persist and restore generator settings using XML. It showcases key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which are commonly used for creating barcodes, saving them in various formats, and managing generator state across application sessions. Developers often need to serialize settings for reuse, configuration files, or remote processing, making this pattern essential for robust barcode solutions.
// Prompt: Export generator state to XML, reset stream, import back, and generate PNG barcode.
// Tags: qr, xml, export, import, png, barcode, generator, aspose.barcode, state-persistence

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that shows how to export a barcode generator's state to XML,
/// reload it, and generate a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR code, exports its configuration,
    /// reimports it, and saves the resulting barcode as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define output directory in the temporary folder and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image
        string pngPath = Path.Combine(outputDir, "barcode.png");

        // Create a barcode generator for QR code with sample text
        BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText");
        // Adjust the X dimension (module size) of the QR code
        generator.Parameters.Barcode.XDimension.Pixels = 4;

        // Export the generator's configuration to an in‑memory XML stream,
        // reset the stream position, import the configuration back,
        // and save the barcode as a PNG image
        using (MemoryStream ms = new MemoryStream())
        {
            generator.ExportToXml(ms);
            ms.Position = 0; // Reset stream to the beginning for reading

            BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(ms);
            importedGenerator.Save(pngPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode image saved to: {pngPath}");
    }
}