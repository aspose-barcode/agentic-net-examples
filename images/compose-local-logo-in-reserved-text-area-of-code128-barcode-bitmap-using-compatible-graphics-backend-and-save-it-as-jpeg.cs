// Title: Compose a Code128 barcode with an embedded logo and save as JPEG
// Description: Demonstrates generating a Code128 barcode, drawing a custom logo onto the barcode image, and saving the combined result as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation and image manipulation category. It showcases the use of BarcodeGenerator (Aspose.BarCode.Generation) to create barcodes, Aspose.Drawing for graphics operations, and common scenarios such as branding barcodes with logos before exporting them to image formats like JPEG. Developers often need to combine barcode data with custom graphics for marketing, product labeling, or security purposes.
// Prompt: Compose a local logo in the reserved text area of a Code128 barcode bitmap using a compatible graphics backend and save it as JPEG.
// Tags: code128, barcode, logo, image, jpeg, aspose.barcode, aspose.drawing, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Code128 barcode, embeds a simple logo into the barcode image,
/// and saves the final composition as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, draws the logo, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_with_logo.jpg");

        // Initialize a Code128 barcode generator with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Generate the barcode image as a bitmap.
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Create a bitmap that will serve as the logo (100x50 pixels, ARGB format).
                using (Bitmap logoBmp = new Bitmap(100, 50, PixelFormat.Format32bppArgb))
                {
                    // Draw the logo graphics onto the logo bitmap.
                    using (Graphics gLogo = Graphics.FromImage(logoBmp))
                    {
                        // Fill the background with blue.
                        gLogo.Clear(Color.Blue);
                        // Draw the text "LOGO" in white using Arial 12pt.
                        using (Font font = new Font("Arial", 12f))
                        {
                            gLogo.DrawString("LOGO", font, new SolidBrush(Color.White), 10f, 15f);
                        }
                    }

                    // Calculate the position to center the logo on the barcode image.
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // Render the logo onto the barcode bitmap at the computed position.
                    using (Graphics gBarcode = Graphics.FromImage(barcodeBmp))
                    {
                        gBarcode.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // Save the combined barcode and logo image as a JPEG file.
                    using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        barcodeBmp.Save(outStream, ImageFormat.Jpeg);
                    }
                }
            }
        }

        // Inform the user where the output file was saved.
        Console.WriteLine($"Barcode with logo saved to: {outputPath}");
    }
}