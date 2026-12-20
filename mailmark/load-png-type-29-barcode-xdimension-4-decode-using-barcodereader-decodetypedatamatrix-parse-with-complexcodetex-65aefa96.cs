// Title: Decode Mailmark 2D Type_29 Barcode and Extract Customer Content
// Description: This example loads (or generates) a PNG image containing a Mailmark 2D Type 29 barcode, decodes it using Aspose.BarCode's BarCodeReader, parses the complex codetext, extracts the CustomerContent field, and writes it to a text file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition. It showcases the use of ComplexBarcodeGenerator, Mailmark2DCodetext, BarCodeReader, and ComplexCodetextReader to create a Mailmark 2D barcode, read it, and retrieve embedded data. Typical for developers needing to embed or extract custom information in Mailmark 2D barcodes for logistics, mailing, or tracking solutions.
// Prompt: Load PNG Type_29 barcode XDimension 4, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: barcode, datamatrix, mailmark2d, complexbarcode, generation, recognition, extraction, csharp, aspose

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates (if needed), reads, and extracts the CustomerContent
/// from a Mailmark 2D Type_29 barcode using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Handles file paths, optional barcode generation, decoding,
    /// content extraction, and writing the result to a text file.
    /// </summary>
    static void Main()
    {
        // Determine temporary directory and construct file paths.
        string tempDir = Path.GetTempPath();
        string imagePath = Path.Combine(tempDir, "Mailmark2D_Type29.png");
        string outputPath = Path.Combine(tempDir, "Mailmark2D_CustomerContent.txt");

        // Generate a sample Mailmark 2D Type_29 barcode if it does not already exist.
        if (!File.Exists(imagePath))
        {
            var mailmark2D = new Mailmark2DCodetext
            {
                DataMatrixType = Mailmark2DType.Type_29,
                CustomerContent = "SampleContent"
            };

            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                // Set the XDimension (module size) to 4 pixels as required.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Decode the barcode image and extract the CustomerContent field.
        if (File.Exists(imagePath))
        {
            using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Parse the complex codetext specific to Mailmark 2D barcodes.
                    Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (decoded != null)
                    {
                        // Retrieve CustomerContent (or an empty string if null) and write it to a file.
                        string content = decoded.CustomerContent ?? string.Empty;
                        File.WriteAllText(outputPath, content);
                        Console.WriteLine($"CustomerContent written to: {outputPath}");
                    }
                }
            }
        }
        else
        {
            Console.WriteLine($"Image file not found: {imagePath}");
        }
    }
}