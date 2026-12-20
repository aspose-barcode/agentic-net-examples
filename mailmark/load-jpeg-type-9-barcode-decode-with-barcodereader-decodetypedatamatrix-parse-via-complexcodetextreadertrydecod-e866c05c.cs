// Title: Decode Mailmark 2D Type 9 barcode and extract CustomerContent
// Description: This example generates a Mailmark 2D Type 9 barcode, reads it using BarCodeReader, parses the complex codetext, extracts the CustomerContent field, and saves it to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition of complex barcodes (Mailmark 2D). It showcases the use of ComplexBarcodeGenerator to create a barcode, BarCodeReader with DecodeType.DataMatrix to read it, and ComplexCodetextReader to parse the codetext. Typical for mail processing solutions where developers need to embed and retrieve custom data within Mailmark symbols.
// Prompt: Load JPEG Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark, datamatrix, barcode, generation, recognition, complexcodetext, customercontent, textfile, csharp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark 2D Type 9 barcode, reads it,
/// extracts the CustomerContent value, and writes the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, decoding, parsing,
    /// and file output for a Mailmark 2D Type 9 barcode.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define file system paths for the generated image and output text file
        // --------------------------------------------------------------------
        string basePath = Directory.GetCurrentDirectory();
        string imagePath = Path.Combine(basePath, "Mailmark2D_Type9.jpg");
        string outputPath = Path.Combine(basePath, "Mailmark2D_CustomerContent.txt");

        // ---------------------------------------------------------------
        // Generate a Mailmark 2D Type 9 barcode image with custom content
        // ---------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            DataMatrixType = Mailmark2DType.Type_9,
            CustomerContent = "CUSTOM DATA"
        };

        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the barcode as a JPEG image
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // -------------------------------------------------
        // Read and decode the barcode from the generated file
        // -------------------------------------------------
        string extractedContent = string.Empty;
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex codetext as a Mailmark 2D structure
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null && !string.IsNullOrEmpty(decoded.CustomerContent))
                {
                    // Capture the first non‑empty CustomerContent value found
                    extractedContent = decoded.CustomerContent;
                    break;
                }
            }
        }

        // --------------------------------------------------------------
        // Write the extracted CustomerContent value to a plain‑text file
        // --------------------------------------------------------------
        using (var writer = new StreamWriter(outputPath, false))
        {
            writer.WriteLine(extractedContent);
        }

        // Inform the user where the result was saved
        Console.WriteLine($"CustomerContent extracted and saved to: {outputPath}");
    }
}