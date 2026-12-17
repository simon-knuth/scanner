using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Media;
using Scanner.Extensions;
using Scanner.Models.Interfaces;
using Scanner.Models.Project;
using Scanner.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Devices.Scanners;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Streams;
using WinRT.Interop;
using static Scanner.Helpers.Helpers;

namespace Scanner.Models;

public partial class MultiFileProjectCreationData : IProjectCreationData
{
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // DECLARATIONS /////////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region Services
    private static readonly ILogService? LogService = Ioc.Default.GetService<ILogService>();
    #endregion

    public Guid? Id { get; }

    public List<PageCreationData> Pages { get; } = [];

    public TargetFormat Format { get; private set; }

    public ScanOptions CreationScanOptions { get; }

    public bool IsAlreadySaved { get; }


    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // CONSTRUCTORS / FACTORIES /////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public MultiFileProjectCreationData(Guid? id, List<(StorageFile SourceFile, string? TargetFileName, StorageFile? TargetFile)> pages, TargetFormat format, StorageFolder? targetFolder, ScanOptions creationScanOptions, bool isAlreadySaved)
    {
        Id = id;
        Format = format;
        CreationScanOptions = creationScanOptions;
        IsAlreadySaved = isAlreadySaved;

        foreach ((StorageFile SourceFile, string? TargetFileName, StorageFile? TargetFile) page in pages)
        {
            Pages.Add(new PageCreationData(page.SourceFile, page.TargetFileName, page.TargetFile, targetFolder, creationScanOptions.GetBaseFilter(), creationScanOptions.GetFilter(), creationScanOptions.Brightness, creationScanOptions.Contrast));
        }
    }

    public MultiFileProjectCreationData(Guid? id, Collection<IProjectPage> pages, TargetFormat format, string? targetFileName, ScanOptions creationScanOptions, bool isAlreadySaved, StorageFolder? targetFolder = null)
    {
        Id = id;
        Format = format;
        CreationScanOptions = creationScanOptions;
        IsAlreadySaved = isAlreadySaved;

        foreach (IProjectPage page in pages)
        {
            if (page is ImagePage imagePage)
            {
                // pages may come from a project of another format (conversion), so their names must carry this format's
                // extension, which also decides the encoder used when saving
                string? fileName = targetFileName ?? imagePage.FileNameInfo?.DesiredName;
                if (fileName != null)
                    fileName = Path.GetFileNameWithoutExtension(fileName) + TargetFormatToFileExtension(format);

                Pages.Add(new PageCreationData(imagePage.SourceFile, fileName, null, targetFolder ?? imagePage.TargetFolder,
                    imagePage.BaseFilter, imagePage.Filter, imagePage.Brightness, imagePage.Contrast));
            }
        }
    }


    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // METHODS //////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public async Task<ProjectBase> CreateProjectAsync(bool keepSourceFiles, DispatcherQueue uiDispatcherQueue)
    {
        return await MultiFileProject.CreateAsync(this, keepSourceFiles, IsAlreadySaved, uiDispatcherQueue);
    }
}
