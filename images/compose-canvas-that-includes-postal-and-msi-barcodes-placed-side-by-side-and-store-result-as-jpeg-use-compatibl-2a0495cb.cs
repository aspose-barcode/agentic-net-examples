// Title: Compose Postal and MSI Barcodes Side by Side and Save as JPEG
// Description: Demonstrates generating a Postnet (postal) barcode and an MSI barcode, placing them adjacent on a single canvas, and saving the composite image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode image composition category. It showcases the use of BarcodeGenerator (EncodeTypes) to create barcode images, Aspose.Drawing.Bitmap for canvas creation, and Graphics for drawing. Typical scenarios include generating combined barcode labels for shipping or inventory, where multiple symbologies must appear together. Developers often need to compose barcodes onto a single image for printing or digital distribution.
// Prompt: Compose a canvas that includes postal and MSI barcodes placed side by side and store the result as JPEG. Use a compatible local bitmap-composition backend.
// Tags: barcode symbology, composition, jpeg, aspose.barcode, aspose.drawing, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a composite image containing a Postnet and an MSI barcode side by side.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the two barcodes, composes them on a canvas, and saves the result as a JPEG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "postal_msi.jpg");

        // Initialize barcode generators for Postnet (postal) and MSI symbologies.
        using (var postalGenerator = new BarcodeGenerator(EncodeTypes.Postnet, "12345"))
        using (var msiGenerator = new BarcodeGenerator(EncodeTypes.MSI, "123456"))
        {
            // Generate bitmap images for each barcode.
            using (var postalBitmap = postalGenerator.GenerateBarCodeImage())
            using (var msiBitmap = msiGenerator.GenerateBarCodeImage())
            {
                int spacing = 10; // Space in pixels between the two barcodes.

                // Calculate canvas dimensions based on individual barcode sizes and spacing.
                int canvasWidth = postalBitmap.Width + spacing + msiBitmap.Width;
                int canvasHeight = Math.Max(postalBitmap.Height, msiBitmap.Height);

                // Create a blank canvas bitmap to hold the composite image.
                using (var canvas = new Bitmap(canvasWidth, canvasHeight))
                {
                    // Obtain a Graphics object for drawing onto the canvas.
                    using (var graphics = Graphics.FromImage(canvas))
                    {
                        // Fill the canvas background with white color.
                        graphics.Clear(Aspose.Drawing.Color.White);

                        // Draw the postal barcode on the left side of the canvas.
                        graphics.DrawImage(postalBitmap, 0, 0);

                        // Draw the MSI barcode on the right side, offset by the width of the postal barcode plus spacing.
                        graphics.DrawImage(msiBitmap, postalBitmap.Width + spacing, 0);
                    }

                    // Save the composed image as a JPEG file to the specified path.
                    canvas.Save(outputPath, ImageFormat.Jpeg);
                }
            }
        }

        // Inform the user where the composite image has been saved.
        Console.WriteLine($"Composite barcode image saved to: {outputPath}");
    }
}