// Title: Decode Mailmark2D Type_9 barcode and extract CustomerContent
// Description: Demonstrates loading a PNG image with a Mailmark2D Type_9 DataMatrix barcode, decoding it using BarCodeReader, parsing the complex codetext, and writing the extracted CustomerContent to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode processing category. It showcases the use of ComplexBarcodeGenerator for creating Mailmark2D barcodes, BarCodeReader with DecodeType.DataMatrix for recognition, and ComplexCodetextReader for parsing Mailmark2D codetext. Developers working with 2‑D postal barcodes often need to generate sample images, read them, and extract specific fields such as CustomerContent for downstream processing.
// Prompt: Load PNG Type_9 barcode XDimension 4, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: datamatrix, mailmark2d, complexbarcode, decode, extract, fileoutput, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating (if needed), reading, and extracting CustomerContent from a Mailmark2D Type_9 barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample barcode image if missing, reads it, extracts CustomerContent, and saves it to a text file.
    /// </summary>
    static void Main()
    {
        // Paths for the input barcode image and the output text file
        string imagePath = "Mailmark2DType9.png";
        string outputPath = "CustomerContent.txt";

        // If the barcode image does not exist, generate a sample Mailmark2D Type_9 barcode
        if (!File.Exists(imagePath))
        {
            var mailmark2D = new Mailmark2DCodetext
            {
                DataMatrixType = Mailmark2DType.Type_9,
                CustomerContent = "SampleCustomer"
            };

            // Use ComplexBarcodeGenerator to create the barcode with XDimension = 4 pixels
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath);
            }
        }

        // Initialize BarCodeReader to decode DataMatrix barcodes from the image
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes (expecting only one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the complex codetext to obtain Mailmark2D specific data
                Mailmark2DCodetext mailmarkResult = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmarkResult == null)
                {
                    // Skip if the codetext is not a valid Mailmark2D format
                    continue;
                }

                // Extract the CustomerContent field (or use empty string if null)
                string content = mailmarkResult.CustomerContent ?? string.Empty;

                // Write the extracted content to the output text file
                File.WriteAllText(outputPath, content);
                Console.WriteLine($"CustomerContent written to '{outputPath}'.");
                break; // Stop after processing the first valid barcode
            }
        }
    }
}