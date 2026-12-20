// Title: Generate and Decode Mailmark2D Type_9 Barcode with XDimension 4
// Description: Demonstrates creating a Mailmark2D Type_9 barcode image, decoding it, extracting the CustomerContent, and saving the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the ComplexBarcodeGenerator for creating complex barcodes, BarCodeReader for decoding DataMatrix symbols, and ComplexCodetextReader for parsing Mailmark2D codetext. Developers often need to generate custom Mailmark2D barcodes, read them from images, and process embedded data such as customer information.
// Prompt: Load PNG Type_9 barcode XDimension 4, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: datamatrix, mailmark2d, barcode generation, barcode reading, complexcodetext, text output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Mailmark2D Type_9 barcode, decodes it,
/// extracts the CustomerContent field, and writes the content to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, decoding, and file output.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Setup temporary working directory and file paths
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "Mailmark2DExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "Mailmark2D_Type9.png");
        string outputPath = Path.Combine(tempDir, "CustomerContent.txt");

        // --------------------------------------------------------------------
        // Create Mailmark2D codetext with Type_9 and custom customer data
        // --------------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            DataMatrixType = Mailmark2DType.Type_9,
            CustomerContent = "CUSTOM DATA"
        };

        // --------------------------------------------------------------------
        // Generate the barcode image with XDimension set to 4 pixels
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Read and decode the barcode from the generated PNG file
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the complex codetext to obtain Mailmark2D details
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    // Extract CustomerContent (or use empty string if null) and write to file
                    string content = decoded.CustomerContent ?? string.Empty;
                    File.WriteAllText(outputPath, content);
                }
            }
        }

        // --------------------------------------------------------------------
        // Indicate successful extraction
        // --------------------------------------------------------------------
        Console.WriteLine("CustomerContent extracted to: " + outputPath);
    }
}