// Title: Generate Code128 barcode with custom font
// Description: Demonstrates creating a Code128 barcode containing mixed alphanumeric text using a manually registered TrueType font and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to work with custom fonts via FontMode.Manual. It covers registering a TrueType font from a file or stream, configuring barcode text font properties, and saving the result. Developers often need these steps when the default barcode font does not meet branding or design requirements.
// Prompt: Generate a Code128 barcode with mixed alphanumeric text "A1B2C3D4" using the custom font and save as "code128_mix.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, custom font, png, aspose.barcode, fontmode.manual

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

/// <summary>
/// Example program that generates a Code128 barcode with mixed alphanumeric text using a custom TrueType font.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Registers the custom font if available, configures barcode generation parameters, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated barcode image
        string outputPath = "code128_mix.png";

        // Path to the custom TrueType font file
        string fontPath = "customfont.ttf";

        // Register the custom font if the file exists; otherwise fall back to the default font
        if (File.Exists(fontPath))
        {
            RegisterFontFromFile(fontPath);
        }
        else
        {
            Console.WriteLine($"Font file '{fontPath}' not found. Using default font.");
        }

        // Create a barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "A1B2C3D4"))
        {
            // Use manual font mode to apply the custom font
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Set the custom font family name (must match the registered font)
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "CustomFont";

            // Define the font size
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

            // Adjust the X-dimension (module width) of the barcode
            generator.Parameters.Barcode.XDimension.Point = 0.5f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to {outputPath}");
    }

    /// <summary>
    /// Registers a TrueType font from a file by loading it into a stream.
    /// </summary>
    /// <param name="fontFile">Path to the font file.</param>
    static void RegisterFontFromFile(string fontFile)
    {
        // Open the font file as a read‑only stream
        using (Stream fontStream = new FileStream(fontFile, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            RegisterFontFromStream(fontStream);
        }
    }

    /// <summary>
    /// Registers a TrueType font from a stream into the Aspose.Drawing font collections.
    /// </summary>
    /// <param name="fontStream">Stream containing the font data.</param>
    static void RegisterFontFromStream(Stream fontStream)
    {
        // Create a private collection to hold the font temporarily
        PrivateFontCollection collection = new PrivateFontCollection();
        AddFontData(collection, fontStream);

        // Add the private collection's families to the installed collection so they become available globally
        InstalledFontCollection installed = new InstalledFontCollection();
        installed.AddFamilies(collection.Families);
    }

    /// <summary>
    /// Reads font data from a stream and adds it to a private font collection.
    /// </summary>
    /// <param name="privateCollection">The private font collection to populate.</param>
    /// <param name="fontStream">Stream containing the font bytes.</param>
    static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
    {
        // Read the entire font file into a byte array
        byte[] fontData = new byte[fontStream.Length];
        fontStream.Position = 0;
        fontStream.Read(fontData, 0, fontData.Length);

        // Allocate unmanaged memory and copy the font data there
        IntPtr dataPointer = System.Runtime.InteropServices.Marshal.AllocHGlobal(fontData.Length);
        try
        {
            System.Runtime.InteropServices.Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
            // Register the font from the unmanaged memory block
            privateCollection.AddMemoryFont(dataPointer, fontData.Length);
        }
        finally
        {
            // Free the unmanaged memory to avoid leaks
            System.Runtime.InteropServices.Marshal.FreeHGlobal(dataPointer);
        }
    }
}