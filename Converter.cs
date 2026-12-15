using Xabe.FFmpeg;
using Xabe.FFmpeg.Downloader;
using Spire.Doc;
using Spire.Doc.Documents;
using System.IO;


using System.Threading.Tasks;

namespace Converter;

public static class Converter{
	
	public static async Task ConvertsAsync(string filefrom, string filein){
		
		await FFmpegDownloader.GetLatestVersion(FFmpegVersion.Official); //загрузка если еще нету в проекте
		
		Console.WriteLine(filefrom);
		Console.WriteLine(filein);
		
		FFmpeg.SetExecutablesPath(Directory.GetCurrentDirectory());
		
		var fileConv = await FFmpeg.Conversions.FromSnippet.Convert(filefrom, filein); // данные из чего во что
		await fileConv.SetOverwriteOutput(true).Start(); // ванючка конвертейшен
		
		// если ссесия человека закончилась то удалять файл
		File.Delete(filefrom);
	}
}