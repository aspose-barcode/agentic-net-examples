// Title: Barcode Generation with MaxiCode Fallback to DataMatrix
// Description: Demonstrates generating a MaxiCode barcode and automatically falling back to a DataMatrix barcode when the data exceeds MaxiCode capacity.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with different EncodeTypes. It illustrates a common scenario where developers need to handle data size limitations of a specific symbology (MaxiCode) and provide an alternative (DataMatrix) without interrupting workflow. Typical use cases include logistics, inventory, and packaging systems that require robust barcode generation with graceful degradation.
// Prompt: Implement fallback mechanism that switches to DataMatrix when MaxiCode generation fails due to data size.
// Tags: barcode symbology, fallback, maxicode, datamatrix, generation, aspose.barcode, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a MaxiCode barcode and falling back to DataMatrix when the data size exceeds MaxiCode limits.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates an output folder, attempts MaxiCode generation, and falls back to DataMatrix if needed.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output folder for the generated images
        string outputFolder = Path.Combine(Path.GetTempPath(), "FallbackDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Sample data that exceeds MaxiCode capacity (approximately 60 bytes max)
        string data = new string('A', 100);

        // Attempt to generate a MaxiCode barcode
        string maxiCodePath = Path.Combine(outputFolder, "MaxiCode.png");
        bool maxiCodeGenerated = false;

        try
        {
            using (BarcodeGenerator maxiGen = new BarcodeGenerator(EncodeTypes.MaxiCode, data))
            {
                // Optional: increase module size for better visibility
                maxiGen.Parameters.Barcode.XDimension.Pixels = 10f;
                maxiGen.Save(maxiCodePath, BarCodeImageFormat.Png);
                maxiCodeGenerated = true;
                Console.WriteLine($"MaxiCode generated: {maxiCodePath}");
            }
        }
        catch (Exception ex)
        {
            // Log the failure; the fallback will be triggered below
            Console.WriteLine($"MaxiCode generation failed: {ex.Message}");
        }

        // If MaxiCode generation failed, fall back to generating a DataMatrix barcode
        if (!maxiCodeGenerated)
        {
            string dataMatrixPath = Path.Combine(outputFolder, "DataMatrix.png");
            try
            {
                using (BarcodeGenerator dmGen = new BarcodeGenerator(EncodeTypes.DataMatrix, data))
                {
                    // Let the library choose an appropriate version; set a smaller module size
                    dmGen.Parameters.Barcode.XDimension.Pixels = 5f;
                    dmGen.Save(dataMatrixPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"DataMatrix generated as fallback: {dataMatrixPath}");
                }
            }
            catch (Exception ex)
            {
                // Log any failure in the fallback path
                Console.WriteLine($"DataMatrix generation also failed: {ex.Message}");
            }
        }
    }
}