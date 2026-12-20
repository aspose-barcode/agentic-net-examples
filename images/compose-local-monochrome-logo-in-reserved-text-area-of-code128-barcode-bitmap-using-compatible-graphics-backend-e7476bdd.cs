// Title: Compose Monochrome Logo in Code128 Barcode and Save as GIF
// Description: Demonstrates how to generate a Code128 barcode, create a simple monochrome logo, embed it into the barcode's reserved text area, and save the result as a GIF image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, Bitmap, and Graphics classes to produce custom barcode images. Typical scenarios include adding branding or identifiers directly onto barcodes. Developers often need to combine barcode creation with GDI‑compatible drawing operations to meet visual design requirements.
// Prompt: Compose a local monochrome logo in the reserved text area of a Code128 barcode bitmap using a compatible graphics backend and save it as GIF.
// Tags: code128, logo, gif, generation, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Code128 barcode, draws a monochrome logo onto it, and saves the result as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, composes the logo, merges them, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output file path (temporary folder) and a placeholder logo path.
        string outputPath = Path.Combine(Path.GetTempPath(), "BarcodeWithLogo.gif");
        string logoPath = Path.Combine(Path.GetTempPath(), "logo.bmp"); // optional, not used for loading

        // Initialize the barcode generator for Code128 with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a bitmap.
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Create a simple monochrome logo bitmap (black square on white background).
                int logoWidth = 50;
                int logoHeight = 50;
                using (Bitmap logoBmp = new Bitmap(logoWidth, logoHeight, PixelFormat.Format32bppArgb))
                {
                    // Obtain a graphics object for the logo bitmap.
                    using (Graphics gLogo = Graphics.FromImage(logoBmp))
                    {
                        // Fill the entire logo background with white.
                        gLogo.Clear(Color.White);

                        // Draw a solid black rectangle that fills the logo area.
                        using (SolidBrush blackBrush = new SolidBrush(Color.Black))
                        {
                            gLogo.FillRectangle(blackBrush, new Rectangle(0, 0, logoWidth, logoHeight));
                        }
                    }

                    // Calculate the position to center the logo on the barcode image.
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // Draw the logo onto the barcode bitmap at the computed coordinates.
                    using (Graphics gBarcode = Graphics.FromImage(barcodeBmp))
                    {
                        gBarcode.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // Save the combined image as a GIF file.
                    barcodeBmp.Save(outputPath, ImageFormat.Gif);
                }
            }
        }

        // Inform the user where the resulting file was saved.
        Console.WriteLine($"Barcode with logo saved to: {outputPath}");
    }
}