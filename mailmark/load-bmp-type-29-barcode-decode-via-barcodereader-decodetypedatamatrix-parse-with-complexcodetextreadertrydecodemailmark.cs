// Title: Decode Mailmark Type_29 DataMatrix barcode and extract CustomerContent
// Description: Generates a Mailmark Type_29 DataMatrix barcode, reads and decodes it, extracts the CustomerContent field, and writes the value to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition of complex barcodes (Mailmark2D). It uses ComplexBarcodeGenerator to create a Mailmark2D barcode, BarCodeReader with DecodeType.DataMatrix to read the image, and ComplexCodetextReader to parse the codetext. This pattern is common for developers needing to embed and later retrieve custom data in Mailmark barcodes for logistics and tracking scenarios.
// Prompt: Load BMP Type_29 barcode, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: barcode, datamatrix, mailmark, complexbarcode, generation, recognition, extraction, txt, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark Type_29 DataMatrix barcode,
/// reads it back, extracts the CustomerContent field, and saves the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, decoding, and content extraction.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary folder for the demo files
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempFolder, "MailmarkType29.bmp");
        string outputPath = Path.Combine(tempFolder, "CustomerContent.txt");

        // --------------------------------------------------------------------
        // Create Mailmark2D codetext with Type_29 and custom customer data
        // --------------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            DataMatrixType = Mailmark2DType.Type_29,
            CustomerContent = "CUSTOM DATA"
        };

        // --------------------------------------------------------------------
        // Generate the barcode image and save it as BMP
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size for better readability
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // --------------------------------------------------------------------
        // Read the barcode image and decode the DataMatrix content
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the result as a Mailmark2D codetext
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                {
                    continue; // Not a Mailmark2D barcode; skip to next result
                }

                // Extract the CustomerContent field (or use empty string if null)
                string content = decoded.CustomerContent ?? string.Empty;

                // Write the extracted content to the output text file
                File.WriteAllText(outputPath, content);
                Console.WriteLine($"CustomerContent extracted and saved to: {outputPath}");
                break; // Stop after processing the first valid barcode
            }
        }

        // --------------------------------------------------------------------
        // Inform the user if no output file was created (i.e., decoding failed)
        // --------------------------------------------------------------------
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("No Mailmark2D barcode was decoded or CustomerContent was empty.");
        }
    }
}