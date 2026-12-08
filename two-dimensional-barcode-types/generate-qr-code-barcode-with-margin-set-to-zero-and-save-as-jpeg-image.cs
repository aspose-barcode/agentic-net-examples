// Title: Generate QR Code with Zero Margin and Save as JPEG
// Description: This example creates a QR Code barcode, removes all padding (margin), and saves the result as a JPEG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.QR. Typical scenarios include creating QR codes for URLs, contact information, or product data where precise image dimensions are required. Developers often need to control padding, image format, and output location, making this example a useful reference for QR code creation and image export.
// Prompt: Generate a QR Code barcode with margin set to zero and save as JPEG image.
// Tags: qr code, barcode generation, margin, jpeg, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a QR Code barcode with zero margins
/// and saves it as a JPEG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Main method that performs the barcode generation and file saving.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "qr_zero_margin.jpg");

        // Initialize the BarcodeGenerator for QR Code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Remove all padding (left, top, right, bottom) by setting pixels to zero.
            generator.Parameters.Barcode.Padding.Left.Pixels = 0f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 0f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 0f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 0f;

            // Save the generated barcode as a JPEG image to the specified file.
            generator.Save(outputFile, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the QR Code image has been saved.
        Console.WriteLine($"QR Code saved to: {outputFile}");
    }
}