using Xabe.FFmpeg;
using Xabe.FFmpeg.Downloader;
using System.IO;
using Spire.Doc;
using Spire.Pdf;
using System.Threading.Tasks;

namespace Converter;

public static class Converter{
	
	
	public static async Task ConvertsAsync(string filefrom, string filein){
		
		string extension = Path.GetExtension(filein);
		
		if (extension == ".pdf"){
			using (Document doc = new()){
				
				doc.LoadFromFile(filefrom);
				doc.SaveToFile(filein, Spire.Doc.FileFormat.PDF);
			}
		}
		else if (extension == ".docx"){
			using (PdfDocument pdfdoc = new()){
				
				pdfdoc.LoadFromFile(filefrom);
				pdfdoc.SaveToFile(filein, Spire.Pdf.FileFormat.DOCX);
			}
		}
		
		else{
			//await FFmpegDownloader.GetLatestVersion(FFmpegVersion.Official); //загрузка если еще нету в проекте
		
			FFmpeg.SetExecutablesPath(Directory.GetCurrentDirectory());
		
			var fileConv = await FFmpeg.Conversions.FromSnippet.Convert(filefrom, filein); // данные из чего во что
			await fileConv.SetOverwriteOutput(true).Start(); // ванючка конвертейшен
			}
			
		if (filefrom != filein){
			File.Delete(filefrom);
		}
		// если ссесия человека закончилась то удалять файл
	}
}

//сделать сессию на устройство и если прошло 20 минут то ссесия умирает и создаеться новая при октрытие главной страницы