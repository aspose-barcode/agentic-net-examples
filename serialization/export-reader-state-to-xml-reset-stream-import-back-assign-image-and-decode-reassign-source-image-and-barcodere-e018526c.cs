// Title: Export BarCodeReader state to XML, import it, and decode barcode
// Description: This example shows how to export a BarCodeReader's configuration to an XML stream, reset the stream, import the settings back, reassign the source image and decode type, and finally decode a Code128 barcode and save the result to a file.
// Category-Description: Demonstrates Aspose.BarCode reading operations that involve persisting and restoring reader settings. It uses BarCodeReader, BarcodeGenerator, ExportToXml, ImportFromXml, and related quality and barcode settings. Typical use cases include saving reader configurations for later reuse, batch processing, or transferring settings between applications.
// Prompt: Export reader state to XML, reset stream, import back, assign image, and decode Reassign the source image and BarCodeReadType after import; save decoded text to a local file.
// Tags: barcode, export, import, xml, readerstate, code128, decode, fileoutput, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates exporting a BarCodeReader's configuration to XML, importing it back,
/// reassigning the source image and decode type, and saving decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, exports and imports reader settings,
    /// decodes the barcode, and writes the decoded text to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the barcode image and the decoded text output
        string tempDir = Path.GetTempPath();
        string barcodePath = Path.Combine(tempDir, "sample_barcode.png");
        string decodedTextPath = Path.Combine(tempDir, "decoded.txt");

        // Generate a simple Code128 barcode and save it as a PNG image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Create a BarCodeReader, configure its settings, and export the configuration to an XML stream
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true;
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            using (var xmlStream = new MemoryStream())
            {
                // Export current reader settings to XML
                reader.ExportToXml(xmlStream);
                // Reset stream position to the beginning for subsequent import
                xmlStream.Position = 0;

                // Import reader settings from the XML stream into a new reader instance
                using (var importedReader = BarCodeReader.ImportFromXml(xmlStream))
                {
                    // Create a final reader with the original image and decode type
                    using (var finalReader = new BarCodeReader(barcodePath, DecodeType.Code128))
                    {
                        // Apply the imported settings to the final reader
                        finalReader.BarcodeSettings.StripFNC = importedReader.BarcodeSettings.StripFNC;
                        finalReader.QualitySettings.XDimension = importedReader.QualitySettings.XDimension;

                        // Perform barcode decoding
                        var results = finalReader.ReadBarCodes();

                        // Write each decoded text value to the output file
                        using (var writer = new StreamWriter(decodedTextPath, false))
                        {
                            foreach (var result in results)
                            {
                                writer.WriteLine(result.CodeText);
                            }
                        }

                        Console.WriteLine($"Decoded text written to: {decodedTextPath}");
                    }
                }
            }
        }
    }
}