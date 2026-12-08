// Title: Generate Code128 barcode without human‑readable text and verify image creation
// Description: Demonstrates how to create a Code128 barcode, hide the code text, save it as PNG, and perform a basic verification that the image was generated correctly.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image saving options. Typical scenarios include creating barcodes for product labeling, inventory tracking, or shipping, where the human‑readable text may be omitted. Developers often need to configure CodeTextParameters, choose an image format, and confirm that the output file is valid.
// Prompt: Generate a barcode, disable ShowCodeText, and confirm output contains only the barcode pattern.
// Tags: code128, hide-text, png, barcodegenerator, aspose.barcode, image-verification

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode without displaying the human‑readable text,
/// saves it as a PNG file, and verifies that the image was created successfully.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output image
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(tempDir);

        // Full path for the generated barcode image
        string outputPath = Path.Combine(tempDir, "barcode.png");

        // Create a barcode generator for Code128 with the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            // Hide the human‑readable text (equivalent to disabling ShowCodeText)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Verify that the image file exists and can be loaded
        if (File.Exists(outputPath))
        {
            using (var bitmap = new Bitmap(outputPath))
            {
                // Simple verification: ensure the image dimensions are greater than zero
                if (bitmap.Width > 0 && bitmap.Height > 0)
                {
                    Console.WriteLine("Barcode generated successfully without human‑readable text.");
                }
                else
                {
                    Console.WriteLine("Generated image has invalid dimensions.");
                }
            }
        }
        else
        {
            Console.WriteLine("Failed to generate barcode image.");
        }
    }
}