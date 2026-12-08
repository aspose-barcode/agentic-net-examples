// Title: Han Xin Barcode Module Size Scaling Verification
// Description: Demonstrates how changing the XDimension (module size) of a Han Xin barcode affects its overall image dimensions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameters to control visual properties such as module size. Developers often need to adjust XDimension to meet size requirements for printing or display, and this snippet shows how to verify proportional scaling of the generated image.
// Prompt: Write unit test confirming that changing module size alters overall Han Xin barcode dimensions proportionally.
// Tags: hanxin,barcode,module-size,scaling,unit-test,aspose.barcode,aspose.drawing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates Han Xin barcodes with different module sizes
/// and verifies that the image dimensions scale proportionally.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates two barcodes, one with the default
    /// module size and another with double the module size, then checks that the
    /// width and height have roughly doubled.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder for storing generated images
        string tempFolder = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "HanXinTest_" + Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(tempFolder);

        string codeText = "1234567890";

        // ------------------------------------------------------------
        // Generate the first barcode using the default module size
        // ------------------------------------------------------------
        int widthDefault, heightDefault;
        float defaultXDimension;
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Capture the default XDimension (module size) in points
            defaultXDimension = generator.Parameters.Barcode.XDimension.Point;

            // Render the barcode to a bitmap and record its dimensions
            using (var bitmap = generator.GenerateBarCodeImage())
            {
                widthDefault = bitmap.Width;
                heightDefault = bitmap.Height;

                // Save the default-size image for reference
                string path = System.IO.Path.Combine(tempFolder, "default.png");
                bitmap.Save(path, Aspose.Drawing.Imaging.ImageFormat.Png);
            }
        }

        // ------------------------------------------------------------
        // Generate the second barcode with a doubled module size
        // ------------------------------------------------------------
        int widthDoubled, heightDoubled;
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Double the XDimension based on the previously captured default value
            float doubledX = defaultXDimension * 2f;
            generator.Parameters.Barcode.XDimension.Point = doubledX;

            // Render the barcode to a bitmap and record its dimensions
            using (var bitmap = generator.GenerateBarCodeImage())
            {
                widthDoubled = bitmap.Width;
                heightDoubled = bitmap.Height;

                // Save the doubled-size image for reference
                string path = System.IO.Path.Combine(tempFolder, "doubled.png");
                bitmap.Save(path, Aspose.Drawing.Imaging.ImageFormat.Png);
            }
        }

        // ------------------------------------------------------------
        // Verify that the dimensions scaled proportionally (approximately double)
        // ------------------------------------------------------------
        float ratio = (defaultXDimension == 0f) ? 0f : 2f;
        bool widthMatches = Math.Abs(widthDoubled - (int)Math.Round(widthDefault * ratio)) <= 1;
        bool heightMatches = Math.Abs(heightDoubled - (int)Math.Round(heightDefault * ratio)) <= 1;

        if (widthMatches && heightMatches)
        {
            Console.WriteLine("PASSED: Module size change scaled dimensions proportionally.");
        }
        else
        {
            Console.WriteLine("FAILED: Dimension scaling mismatch.");
            Console.WriteLine($"Default size: {widthDefault}x{heightDefault}");
            Console.WriteLine($"Doubled size: {widthDoubled}x{heightDoubled}");
            Console.WriteLine($"Expected approx: {(int)Math.Round(widthDefault * ratio)}x{(int)Math.Round(heightDefault * ratio)}");
        }

        // ------------------------------------------------------------
        // Cleanup temporary files and folder
        // ------------------------------------------------------------
        try
        {
            foreach (var file in System.IO.Directory.GetFiles(tempFolder))
            {
                System.IO.File.Delete(file);
            }
            System.IO.Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any errors during cleanup
        }
    }
}