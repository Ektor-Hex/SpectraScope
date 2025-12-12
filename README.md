# SpectraScope 🔍

**SpectraScope** es una herramienta avanzada de escritorio para Windows que permite identificar y analizar ventanas del sistema mediante un sistema de captura tipo "drag target" similar a Spy++.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![WPF](https://img.shields.io/badge/WPF-Windows-0078D4?logo=windows)
![License](https://img.shields.io/badge/license-MIT-green)

## ✨ Características

- 🎯 **Captura en tiempo real**: Identifica ventanas simplemente arrastrando el cursor sobre ellas
- 🖥️ **Información completa**: Obtén detalles del handle (HWND), clase de ventana y título
- 📊 **Datos del proceso**: Visualiza el PID y la ruta completa del ejecutable
- 💾 **Exportar reportes**: Guarda la información capturada en archivos de texto
- 🎨 **Interfaz moderna**: Diseño oscuro, elegante y profesional con animaciones suaves
- ⌨️ **Atajos de teclado**: Presiona ESC para detener la captura rápidamente

## 🎨 Diseño

SpectraScope cuenta con una interfaz moderna y oscura inspirada en herramientas profesionales:

- **Paleta de colores**: Tonos neutros oscuros (#0f0f0f - #262626) con acentos teal (#14b8a6)
- **Animaciones**: Transiciones suaves con efectos de escala y fade
- **Tipografía**: Segoe UI limpia y legible
- **Componentes**: Cards con blur, bordes redondeados y sombras profundas

## 🛠️ Tecnologías

- **.NET 8.0** - Framework moderno y de alto rendimiento
- **WPF** - Windows Presentation Foundation para interfaces ricas
- **MVVM** - Patrón arquitectónico Model-View-ViewModel
- **P/Invoke** - Interoperabilidad con Win32 API para acceso a funciones del sistema

## 📋 Requisitos

- Windows 10 o superior
- .NET 8.0 Runtime (se instala automáticamente con la aplicación)

## 🚀 Compilación

### Desde Visual Studio 2022

1. Abre la solución `SpectraScope.sln`
2. Selecciona la configuración **Release**
3. Presiona `F5` o ve a **Build > Build Solution**

### Desde línea de comandos

```powershell
# Compilar el proyecto
dotnet build SpectraScope.csproj --configuration Release

# Ejecutar la aplicación
dotnet run --project SpectraScope.csproj

# Publicar como ejecutable standalone
dotnet publish -c Release -r win-x64 --self-contained
```

## 📖 Uso

1. **Inicia la aplicación**: Ejecuta `SpectraScope.exe`

2. **Activa el modo de captura**: 
   - Haz clic en el botón circular con el ícono de mira (crosshair)
   - El botón se volverá teal cuando esté activo

3. **Captura información**:
   - Mueve el cursor sobre cualquier ventana
   - La información se actualizará automáticamente en tiempo real

4. **Detén la captura**:
   - Presiona la tecla **ESC**
   - O haz clic nuevamente en el botón de captura

5. **Guarda un reporte**:
   - Haz clic en **"Guardar reporte"**
   - El archivo se guardará en tu escritorio con la fecha y hora actual

6. **Limpia los datos**:
   - Haz clic en **"Limpiar"** para resetear todos los campos

## 🏗️ Estructura del Proyecto

```
SpectraScope/
├── Assets/                  # Recursos estáticos (iconos, imágenes)
├── Converters/              # Convertidores de valores XAML
│   └── BooleanToVisibilityConverter.cs
├── Services/                # Lógica de negocio y Win32 API
│   └── WindowInfoService.cs
├── Styles/                  # Estilos y temas XAML
│   └── GlobalStyles.xaml
├── ViewModels/              # ViewModels para MVVM
│   ├── MainViewModel.cs
│   ├── RelayCommand.cs
│   └── ViewModelBase.cs
├── Views/                   # Vistas XAML
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs
├── App.xaml                 # Configuración de la aplicación
├── App.xaml.cs
└── SpectraScope.csproj      # Archivo de proyecto
```

## 🔧 API de Windows Utilizadas

SpectraScope utiliza las siguientes funciones de Win32 API:

- `GetCursorPos` - Obtiene la posición actual del cursor
- `WindowFromPoint` - Encuentra la ventana en una posición específica
- `GetWindowThreadProcessId` - Obtiene el ID del proceso de una ventana
- `GetWindowText` - Extrae el título de la ventana
- `GetClassName` - Obtiene la clase de la ventana
- `OpenProcess` - Abre un handle al proceso
- `QueryFullProcessImageName` - Obtiene la ruta completa del ejecutable
- `CloseHandle` - Cierra handles de forma segura

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Haz fork del repositorio
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📝 Licencia

Este proyecto está bajo la Licencia MIT. Ver el archivo `LICENSE` para más detalles.

## 🎯 Roadmap

- [ ] Soporte para captura de múltiples ventanas simultáneas
- [ ] Exportación a formatos JSON y XML
- [ ] Modo siempre visible (always on top)
- [ ] Historial de ventanas capturadas
- [ ] Captura de screenshots de ventanas
- [ ] Soporte para temas claro/oscuro
- [ ] Integración con portapapeles

## 👨‍💻 Autor

Desarrollado con ❤️ usando .NET y WPF

## 🐛 Reportar Bugs

Si encuentras algún bug o tienes sugerencias, por favor crea un [issue](../../issues) en el repositorio.

---

**SpectraScope** - *Identifica ventanas con precisión espectral* ✨
