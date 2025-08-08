using Azure.AI.DocumentIntelligence;
using Azure.DocumentIntelligence.Services;
using Blazor.Client.Models;
using BlazorBarcodeScanner.ZXing.JS;
using Microsoft.AspNetCore.Components;

namespace Blazor.Client.Pages;

public partial class StudentForm
{
    private StudentFormModel StudentModel;
    private bool ShowCamera;
    private bool IsProcessing;
    private string ProcessingMessage;
    private string ErrorMessage;
    private Dictionary<string, string> ExtractedData;
    private BarcodeReader? BarcodeReader;
    [Inject] DocumentService DocumentService { get; set; }

    protected override void OnInitialized()
    {
        ExtractedData = new();
        StudentModel = new();
    }

    private async Task CapturePhoto()
    {
        try
        {
            IsProcessing = true;
            ProcessingMessage = "Capturando imagen...";
            StateHasChanged();
            var base64Image = await BarcodeReader.Capture();
            if (!string.IsNullOrEmpty(base64Image))
            {
                await ProcessCapturedImage(base64Image);
            }
            else
            {
                ErrorMessage = "No se pudo capturar la imagen";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al capturar la foto: {ex.Message}";
        }
        finally
        {
            ShowCamera = false;
            IsProcessing = false;
            StateHasChanged();
        }
    }

    private async Task ProcessCapturedImage(string base64Image)
    {
        ProcessingMessage = "Analizando documento...";
        StateHasChanged();
        var Base64Data = base64Image.Contains(",") ? base64Image.Split(',')[1] : base64Image;
        var ImageBytes = Convert.FromBase64String(Base64Data);
        var BinaryData = new BinaryData(ImageBytes);
        var Result = await DocumentService.AnalyzeDocumenIntelligenceQueryFields(BinaryData, "prebuilt-layout",
            ["Nombre", "Programa", "Matricula", "Numero_Seguro_Social"]);
        // Extraer datos del resultado
        ExtractDataFromAnalyzeResult(Result);
        ProcessingMessage = "¡Documento procesado exitosamente!";
    }


    private void ExtractDataFromAnalyzeResult(AnalyzeResult result)
    {
        ExtractedData.Clear();
        foreach (var Doc in result.Documents)
        {
            if (Doc.Fields != null)
            {
                foreach (var field in Doc.Fields)
                {
                    if (field.Value?.Content != null)
                    {
                        ExtractedData[field.Key] = field.Value.Content;
                    }
                }
            }
        }
    }

    private void ApplyExtractedData()
    {
        // Intentar mapear automáticamente los datos extraídos a los campos del formulario
        foreach (var Data in ExtractedData)
        {
            var Key = Data.Key.ToLower();
            var Value = Data.Value;
            if (Key.Contains("matricula"))
            {
                StudentModel.Enrollment = Value;
            }
            else if (Key.Contains("seguro"))
            {
                StudentModel.NoSS = Value;
            }
            else if (Key.Contains("programa"))
            {
                StudentModel.Career = Value;
            }
            else if (Key.Contains("nombre") || Key.Contains("alumno"))
            {
                StudentModel.StudentName = Value;
            }
        }
        StateHasChanged();
    }
}
