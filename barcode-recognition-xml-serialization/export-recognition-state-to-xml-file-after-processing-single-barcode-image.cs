// Title: Export barcode recognition state to XML
// Description: Demonstrates generating a QR barcode, reading it, and exporting the recognition state to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode recognition and state management category. It shows how to use BarCodeGenerator to create a barcode, BarCodeReader to configure recognition settings, assign an image, and export the internal recognition state to an XML file via ExportToXml. Developers working with barcode scanning, debugging, or persisting recognition results often need to capture the reader's state for analysis or later processing.
/// Prompt: Export the recognition state to an XML file after processing a single barcode image.
/// Tags: qr, barcode, recognition, export, xml, aspose.barcode, generation, reader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR barcode, reading it, and exporting the recognition state to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary barcode image, reads it, and saves the reader state as XML.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the exported XML state
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string xmlPath = Path.Combine(tempFolder, "readerState.xml");

        // Generate a sample QR barcode and save it as a PNG image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f; // Set module size
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader, configure settings, assign the image, and export its state
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Example recognition settings
            reader.BarcodeSettings.StripFNC = true;               // Remove FNC characters during decoding
            reader.QualitySettings.XDimension = XDimensionMode.Small; // Optimize for small modules

            // Load the generated barcode image into the reader
            reader.SetBarCodeImage(barcodePath);

            // Export the internal recognition state to an XML file for later analysis
            reader.ExportToXml(xmlPath);
        }

        // Output the locations of the generated files
        Console.WriteLine($"Barcode image saved to: {barcodePath}");
        Console.WriteLine($"Recognition state exported to XML: {xmlPath}");
    }
}