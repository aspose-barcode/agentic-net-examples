// Title: Decode Mailmark2D Type_7 Barcode and Extract Customer Content
// Description: Loads a JPEG image containing a Mailmark2D Type_7 barcode, decodes it using BarCodeReader, parses the complex codetext, and writes the extracted CustomerContent to a text file.
// Category-Description: This example demonstrates Aspose.BarCode complex barcode operations, specifically generating and reading a Mailmark2D Type_7 barcode. It uses ComplexBarcodeGenerator, BarCodeReader with DecodeType.DataMatrix, and ComplexCodetextReader to parse Mailmark2D codetext. Developers working with postal barcodes can learn how to create, decode, and extract custom data fields such as CustomerContent, a common requirement in mail processing systems.
// Prompt: Load JPEG Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark2d, datamatrix, barcode decoding, complex barcode, customercontent, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark2D Type_7 barcode (if missing), decoding it,
/// extracting the CustomerContent field, and writing the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image generation, barcode reading,
    /// codetext parsing, and file output.
    /// </summary>
    static void Main()
    {
        // Define paths for the source image and the output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2D_Type7.jpg");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomerContent.txt");

        // --------------------------------------------------------------------
        // Generate the barcode image if it does not already exist.
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            // Create a Mailmark2D codetext with Type_7 and a custom CustomerContent value.
            var mailmark2D = new Mailmark2DCodetext
            {
                DataMatrixType = Mailmark2DType.Type_7,
                CustomerContent = "CUSTOM"
            };

            // Use ComplexBarcodeGenerator to render the barcode as a JPEG image.
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Save(imagePath, BarCodeImageFormat.Jpeg);
            }
        }

        // --------------------------------------------------------------------
        // Read the barcode from the image, decode the complex codetext, and
        // write the extracted CustomerContent to the output file.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        using (var writer = new StreamWriter(outputPath, false))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the complex codetext specific to Mailmark2D.
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);

                // If decoding succeeded and CustomerContent is present, write it.
                if (decoded != null && !string.IsNullOrEmpty(decoded.CustomerContent))
                {
                    writer.WriteLine(decoded.CustomerContent);
                }
            }
        }
    }
}