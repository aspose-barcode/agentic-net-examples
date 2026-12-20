// Title: Import BarCodeReader from XML, decode PDF417 BMP image, and write results to file
// Description: Demonstrates how to load BarCodeReader configuration from an XML file, assign a BMP image, set the read type to PDF417, decode the barcodes, and persist the decoded text.
// Category-Description: This example belongs to the Aspose.BarCode reading category, illustrating the use of BarCodeReader.ImportFromXml, SetBarCodeImage, and SetBarCodeReadType to process images. Typical scenarios include batch decoding of PDF417 symbols from scanned documents where configuration is stored externally. Developers often need to import settings, switch source images, and export decoded data for further processing.
// Prompt: Import BarCodeReader XML, assign a BMP image, set BarCodeReadType to DecodeType.Pdf417, and read barcodes Reassign the source image and BarCodeReadType after import; save decoded text to a local file.
// Tags: barcode, pdf417, decode, bmp, aspose.barcode, reader, xml, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates importing BarCodeReader settings from XML, decoding PDF417 barcodes in a BMP image,
/// and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the import, decoding, and file output operations.
    /// </summary>
    static void Main()
    {
        // Define file paths (adjust if necessary)
        string xmlPath = Path.Combine(Environment.CurrentDirectory, "readerPdf417.xml");
        string imagePath = Path.Combine(Environment.CurrentDirectory, "many_pdf417.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "decoded.txt");

        // Verify that the XML configuration file exists
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Verify that the source BMP image exists
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Import BarCodeReader settings from the XML file
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the BMP image to the reader and specify PDF417 as the decode type
            reader.SetBarCodeImage(imagePath);
            reader.SetBarCodeReadType(DecodeType.Pdf417);

            // Perform barcode detection and decoding
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded text to the output file and also display it on the console
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }

            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
    }
}