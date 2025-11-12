# Azure Vision & Document Intelligence Demo

## 🎉 Bryan's Summer Party

Este proyecto es una demostración práctica de las capacidades de **Azure AI Vision** y **Azure Document Intelligence** presentada en el evento **"Bryan's Summer Party"**.

## 📋 Descripción del Proyecto

Esta solución demuestra cómo integrar servicios cognitivos de Azure para automatizar la extracción de información de documentos utilizando inteligencia artificial. El proyecto está construido con **.NET 9** y **Blazor WebAssembly**, proporcionando una interfaz moderna e interactiva.

## 🎯 Objetivos de la Demo

- Demostrar el análisis de documentos con **Azure Document Intelligence**
- Mostrar la extracción automática de datos de formularios y credenciales
- Implementar captura de imágenes en tiempo real desde el navegador
- Automatizar el llenado de formularios mediante AI
- Ilustrar la integración de servicios Azure en aplicaciones .NET modernas

## 🏗️ Arquitectura del Proyecto

El proyecto está organizado en los siguientes componentes:

### 📦 Proyectos Principales

#### 1. **Azure.DocumentIntelligence**
Librería de servicios para interactuar con Azure Document Intelligence.

**Características:**
- Análisis de documentos con modelos preentrenados
- Extracción de pares clave-valor
- Consultas personalizadas con campos específicos
- Soporte para múltiples formatos (PDF, imágenes)

**Servicios principales:**
- `DocumentService`: Servicio principal para análisis de documentos

#### 2. **Azure.VisionServices**
Librería para servicios de Azure AI Vision.

**Características:**
- Análisis de imágenes
- Detección de características visuales
- Integración con Azure Cognitive Services

**Servicios principales:**
- `VisionAIService`: Cliente para análisis de imágenes

#### 3. **Blazor.Client**
Aplicación web interactiva construida con Blazor WebAssembly.

**Páginas de demostración:**

##### 🆔 **IneForm** (`/`)
- Carga de imágenes de credenciales INE
- Extracción automática de datos mediante Document Intelligence
- Visualización de pares clave-valor extraídos
- Procesamiento de archivos JPG, PNG y PDF

##### 📝 **StudentForm** (`/studentform`)
- Captura de credenciales estudiantiles en tiempo real
- Extracción de campos específicos:
  - Matrícula
  - Número de Seguro Social
  - Programa/Carrera
  - Nombre del estudiante
- Auto-completado de formulario con datos extraídos
- Interfaz de cámara integrada

#### 4. **Proyectos de Pruebas**
- `Azure.DocumentIntelligence.IntegrationTest`
- `Azure.VisionService.IntegrationTest`

## 🚀 Tecnologías Utilizadas

- **.NET 9**
- **Blazor WebAssembly**
- **Azure Document Intelligence**
- **Azure AI Vision**
- **BlazorBarcodeScanner.ZXing.JS** (captura de cámara)
- **Bootstrap 5** (UI)

## ⚙️ Configuración

### Prerequisitos

- .NET 9 SDK
- Cuenta de Azure
- Recursos de Azure creados:
  - Azure Document Intelligence
  - Azure AI Vision (Computer Vision)

### Configuración de Servicios Azure

Configura las credenciales en `appsettings.json` o user secrets:

```json
{
  "DocumentIntelligence": {
    "DocumentEndPoint": "https://your-resource.cognitiveservices.azure.com/",
    "DocumentKey": "your-document-intelligence-key"
  },
  "VisionServices": {
    "VisionEndPoint": "https://your-resource.cognitiveservices.azure.com/",
    "VisionKey": "your-vision-key"
  }
}
```

## 🎮 Uso de la Demo

### Demo 1: Análisis de Credencial INE

1. Navega a la página principal (`/`)
2. Selecciona una imagen de una credencial INE
3. El sistema automáticamente:
   - Analiza el documento
   - Extrae pares clave-valor
   - Muestra la información estructurada

### Demo 2: Formulario de Estudiante con Captura en Vivo

1. Navega a `/studentform`
2. Haz clic en "Tomar Foto del Documento"
3. Permite el acceso a la cámara
4. Captura la credencial estudiantil
5. El sistema:
   - Procesa la imagen con Document Intelligence
   - Extrae campos específicos (Matrícula, NSS, Carrera, Nombre)
   - Muestra los datos extraídos
6. Haz clic en "Aplicar al Formulario" para auto-completar


### Extracción Inteligente de Datos

**Método 1: Key-Value Pairs**
```csharp
var Result = await DocumentService.AnalyzeDocumenIntelligenceKeyValuePairs(
    "prebuilt-layout", 
    binaryData
);
```

**Método 2: Query Fields (Consultas Específicas)**
```csharp
var Result = await DocumentService.AnalyzeDocumenIntelligenceQueryFields(
    BinaryData, 
    "prebuilt-layout", 
    ["Nombre", "Programa", "Matricula", "Numero_Seguro_Social"]
);
```

## 📊 Casos de Uso Demostrados

1. **Digitalización de documentos gubernamentales** (INE)
2. **Automatización de registro estudiantil**
3. **Extracción de datos de credenciales**
4. **Auto-completado inteligente de formularios**
5. **Procesamiento de documentos en tiempo real**


## 📝 Notas Importantes

- Los modelos utilizados son **prebuilt** de Azure Document Intelligence
- Límite de carga: 10 MB por archivo
- Formatos soportados: JPG, JPEG, PNG, PDF
- Requiere conexión a internet para acceder a los servicios de Azure

## 🎓 Aprendizajes de la Demo

Esta demostración ilustra:
- Integración de servicios cognitivos de Azure en aplicaciones .NET
- Arquitectura limpia con separación de responsabilidades
- Uso de Blazor para aplicaciones web modernas
- Procesamiento de documentos con IA
- Captura de medios en aplicaciones web

## 👥 Evento

**Bryan's Summer Party**  

---
