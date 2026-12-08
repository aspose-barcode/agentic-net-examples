// Title: Compose a local logo in the reserved text area of a Code128 barcode and save as PNG
// Description: This example creates a simple red‑circle logo, draws it onto a Code128 barcode image, and saves the combined result as a PNG file.
// Category-Description: Demonstrates how to use Aspose.BarCode generation (BarcodeGenerator, EncodeTypes) together with Aspose.Drawing graphics to embed a custom logo into a barcode. Typical for applications that need branding within barcodes, such as product packaging or inventory labels. Developers often combine barcode generation with image manipulation to meet branding requirements.
// Prompt: Compose a local logo in the reserved text area of a Code128 barcode bitmap using a compatible graphics backend and save it as PNG.
// Tags: code128, logo, png, aspose.barcode, aspose.drawing, barcode generation, image manipulation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates embedding a custom logo into a Code128 barcode and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a logo, creates a barcode, merges them, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_with_logo.png");

        // Create a simple logo bitmap (red circle on a white background).
        int logoWidth = 80;
        int logoHeight = 80;
        using (Bitmap logoBmp = new Bitmap(logoWidth, logoHeight))
        {
            using (Graphics gLogo = Graphics.FromImage(logoBmp))
            {
                // Fill background with white.
                gLogo.Clear(Color.White);
                // Draw a red circle that fills the bitmap.
                using (SolidBrush brush = new SolidBrush(Color.Red))
                {
                    gLogo.FillEllipse(brush, 0, 0, logoWidth, logoHeight);
                }
            }

            // Initialize the Code128 barcode generator with the desired text.
            string codeText = "12345678";
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Generate the barcode image.
                using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
                {
                    // Calculate coordinates to center the logo on the barcode.
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // Draw the logo onto the barcode image.
                    using (Graphics gBarcode = Graphics.FromImage(barcodeBmp))
                    {
                        gBarcode.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // Save the combined image as a PNG file.
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        barcodeBmp.Save(fs, ImageFormat.Png);
                    }
                }
            }
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode with logo saved to: {outputPath}");
    }
}