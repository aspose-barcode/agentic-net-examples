// Title: Decode Mailmark Type C Barcode and Extract Format
// Description: Generates a Mailmark Type C barcode, reads it from a PNG file, decodes the Mailmark data, extracts the Format field, and saves the value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, demonstrating how to create complex barcodes (Mailmark) and read them using the BarCodeReader with a specific DecodeType. It showcases the use of ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader classes, which are commonly used for generating and decoding advanced barcode symbologies such as Mailmark, QR, and DataMatrix. Developers often need to generate barcodes for mailing services and then extract specific fields programmatically.
// Prompt: Load PNG Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode generation, barcode recognition, decode, complexbarcode, c#, aspose.barcode, png, text file

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark barcode, decoding it, extracting the Format field, and writing the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, reading, parsing, and output.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated image and output file
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the resulting text file
        string imagePath = Path.Combine(tempFolder, "mailmark.png");
        string outputPath = Path.Combine(tempFolder, "format.txt");

        // -------------------------------------------------
        // Generate a Mailmark 4-state barcode and save as PNG
        // -------------------------------------------------
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set barcode visual parameters (pixel size of X-dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode image to the specified path
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // -------------------------------------------------
        // Read and decode the Mailmark barcode from the PNG file
        // -------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Parse the raw codetext into a strongly‑typed MailmarkCodetext object
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // -------------------------------------------------
            // Extract the Format property and write it to a text file
            // -------------------------------------------------
            int format = decoded.Format;
            File.WriteAllText(outputPath, format.ToString());
            Console.WriteLine($"Format value ({format}) written to: {outputPath}");
        }
    }
}