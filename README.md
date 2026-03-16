# Ai-Beauty-Translator

AI-powered translation system optimized for beauty and cosmetics terminology. Supports 30+ languages with cultural adaptation and regional sensitivity filtering.

## Features

- **30+ Languages**: English to Traditional Chinese, Simplified Chinese, Japanese, Korean, Thai, Spanish, French, German, Italian, and more
- **Beauty Terminology Optimization**: Specialized handling of ingredients (retinol, niacinamide, barrier repair) and product names
- **Cultural Adaptation**: Removes regionally sensitive content and adapts messaging for local markets
- **Terminology Consistency**: Maintains consistent translation of brand and product names across all content
- **Batch Processing**: Translate multiple products or documents efficiently
- **Quality Scoring**: AI-powered translation quality assessment

## Tech Stack

- **Framework**: .NET 8, ASP.NET Core
- **Translation**: Azure Translator Text API
- **AI Enhancement**: Azure OpenAI / ChatGPT API
- **Storage**: Optional Azure Blob Storage for document translation
- **API**: RESTful APIs

## Quick Start

### Prerequisites

- .NET 8 SDK
- Azure subscription with:
  - Azure Translator Text resource
  - Azure OpenAI resource (optional, for enhanced translations)

### Configuration

```bash
cp appsettings.example.json appsettings.json
# Edit appsettings.json with your Azure credentials
```

### Run Locally

```bash
dotnet restore
dotnet run --project src/AiBeautyTranslator
```

### Docker

```bash
docker build -t ai-beauty-translator .
docker run -p 5000:80 -e AzureTranslator__ApiKey="..." -e AzureTranslator__Endpoint="..." ai-beauty-translator
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/v1/translate/text` | Translate text content |
| POST | `/api/v1/translate/batch` | Batch translate multiple texts |
| POST | `/api/v1/translate/product` | Translate product data (name, description, ingredients) |
| POST | `/api/v1/translate/document` | Translate document file |
| GET | `/api/v1/languages` | List supported languages |
| POST | `/api/v1/terminology` | Add custom terminology |
| GET | `/api/v1/terminology` | List custom terminology |

## Supported Languages

| Code | Language | Native Name |
|------|----------|-------------|
| zh-Hans | Chinese (Simplified) | 简体中文 |
| zh-Hant | Chinese (Traditional) | 繁體中文 |
| ja | Japanese | 日本語 |
| ko | Korean | 한국어 |
| th | Thai | ไทย |
| es | Spanish | Español |
| fr | French | Français |
| de | German | Deutsch |
| it | Italian | Italiano |
| pt | Portuguese | Português |
| ru | Russian | Русский |
| ar | Arabic | العربية |
| hi | Hindi | हिन्दी |
| id | Indonesian | Indonesia |
| vi | Vietnamese | Tiếng Việt |

## Beauty Terminology Examples

| English | Chinese (Simplified) | Japanese | Korean |
|---------|---------------------|----------|--------|
| Retinol | 视黄醇 | レチノール | 레티놀 |
| Niacinamide | 烟酰胺 | ナイアシンアミド | 나이아신아마이드 |
| Hyaluronic Acid | 透明质酸 | ヒアルロン酸 | 히알루론산 |
| Barrier Repair | 屏障修护 | バリア修復 | 장벽 수리 |
| Vitamin C | 维生素 C | ビタミン C | 비타민 C |

## Project Structure

```
Ai-Beauty-Translator/
├── src/
│   └── AiBeautyTranslator/
│       ├── Controllers/
│       ├── Services/
│       ├── Models/
│       ├── Configuration/
│       └── Terminology/
├── tests/
├── Dockerfile
└── README.md
```

## License

Proprietary - Internal Use Only
