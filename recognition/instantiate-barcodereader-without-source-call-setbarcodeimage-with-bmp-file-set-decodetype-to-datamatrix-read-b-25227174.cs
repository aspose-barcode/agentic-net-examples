// Title: Read DataMatrix barcode from BMP using BarCodeReader and export to XML
// Description: This example generates a DataMatrix barcode image, reads it with a BarCodeReader instantiated without an initial source, and saves the reader state as an XML file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflows, focusing on the BarcodeGenerator and BarCodeReader classes. Typical scenarios include creating barcode images, processing them without predefined streams, and exporting recognition results for further analysis or integration. Developers often need to set specific DecodeType values and serialize reader state, which this example illustrates.
// Prompt: Instantiate BarCodeReader without source, call SetBarCodeImage with BMP file, set DecodeType to DataMatrix, read barcodes, write XML.
// Tags: datamatrix, barcode, read, export, xml, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a DataMatrix barcode, reading it using BarCodeReader, and exporting the reader state to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it, and writes the reader state to an XML file.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the barcode image and the XML export
        string bmpPath = Path.Combine(tempDir, "datamatrix.bmp");
        string xmlPath = Path.Combine(tempDir, "reader_state.xml");

        // Generate a DataMatrix barcode image and save it as BMP
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample123"))
        {
            generator.Save(bmpPath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image was created successfully
        if (!File.Exists(bmpPath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize BarCodeReader without providing a source image
        using (var reader = new BarCodeReader())
        {
            // Load the generated BMP image into the reader
            reader.SetBarCodeImage(bmpPath);

            // Restrict decoding to DataMatrix symbology only
            reader.SetBarCodeReadType(DecodeType.DataMatrix);

            // Perform the barcode recognition
            var results = reader.ReadBarCodes();
            Console.WriteLine($"Barcodes found: {results.Length}");

            // Output each recognized barcode's type and text
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }

            // Export the complete reader state (including recognition results) to an XML file
            reader.ExportToXml(xmlPath);
            Console.WriteLine($"Reader state exported to: {xmlPath}");
        }

        // Optional cleanup of temporary files and directory
        try
        {
            File.Delete(bmpPath);
            File.Delete(xmlPath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Suppress any errors that occur during cleanup
        }
    }
}