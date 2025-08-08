using Azure.AI.DocumentIntelligence;
using Azure.DocumentIntelligence.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Blazor.Client.Pages;

public partial class IneForm
{
    private bool IsProcessing;
    private string ProcessingMessage;
    private string ErrorMessage;
    private Dictionary<string, string> ExtractedData;
    [Inject] DocumentService DocumentService { get; set; }

    protected override void OnInitialized()
    {
        ExtractedData = new();
    }

    private async void HandleFileSelected(InputFileChangeEventArgs e)
    {
        try
        {
            var File = e.File;
            if (File != null && File.Size > 0)
            {
                using var MemoryStream = new MemoryStream();
                await File.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024).CopyToAsync(MemoryStream); // 10 MB max size
                var ImageBytes = MemoryStream.ToArray();
                await ProcessCapturedImage(BinaryData.FromBytes(ImageBytes));
            }
            else
            {
                ErrorMessage = "No se pudo capturar la imagen";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al procesar el archivo: {ex.Message}";
        }
        finally
        {
            IsProcessing = false;
            StateHasChanged();
        }
    }

    private async Task ProcessCapturedImage(BinaryData binaryData)
     {

        IsProcessing = true;
        ProcessingMessage = "Analizando documento...";
        StateHasChanged();
        // Analizar el documento usando Azure Document Intelligence
        var Result = await DocumentService.AnalyzeDocumenIntelligenceKeyValuePairs("prebuilt-layout", binaryData);
        // Extraer datos del resultado
        ExtractDataFromAnalyzeResult(Result);
        ProcessingMessage = "¡Documento procesado exitosamente!";
    }


    private void ExtractDataFromAnalyzeResult(AnalyzeResult result)
    {
        ExtractedData.Clear();
        foreach (var kvp in result.KeyValuePairs)
        {
            if (kvp.Key?.Content != null && kvp.Value?.Content != null)
            {
                ExtractedData[kvp.Key.Content] = kvp.Value.Content;
            }
        }
    }
}
