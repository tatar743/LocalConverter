using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.IO;
using Converter;

namespace HomeControllers;


[Route("/")]
[Controller]
public class HomeController : Controller{
	
	[HttpGet]
	public async Task<IActionResult> HomeGivePage(){
		
		var HomeHTML = await System.IO.File.ReadAllTextAsync("wwwroot/index.html");
		
		return Content(HomeHTML, "text/html; charset=utf-8");
	}
	
}

[Route("/upload")]
[Controller]
public class UploadController : Controller{
	
	public static string filepath = "";
	public static string filename = "";
	public static string filepathendtype = "";
	
	[HttpGet]
	public async Task<IActionResult> GiveUploadPage(){
		
		var UploadHTML = await System.IO.File.ReadAllTextAsync("wwwroot/uploadfile.html");
		
		return Content(UploadHTML, "text/html; charset=utf-8");
	}
	
	
	[HttpPost]
	[RequestSizeLimit(524_288_000)]
	[RequestFormLimits(MultipartBodyLengthLimit = 524_288_000)]
	public async Task<IActionResult> ProcessFiles([FromForm] IFormFile file, [FromForm] string filefrom, [FromForm] string filein){
		
		filepath = @$"C:\Users\userdev\Desktop\Project\C#\LocalConverter\Loaded\{file.FileName}";
		
		using (var stream = new FileStream(filepath, FileMode.Create)){
			
			await file.CopyToAsync(stream);
		};
		
		filepathendtype = Path.ChangeExtension(filepath, filein);
		filename = @$"{Path.GetFileName(filepathendtype)}";
		

		await Converter.Converter.ConvertsAsync(filepath, filepathendtype);
		
		return Redirect("/upload");
	}
	
	[HttpGet("[action]")]
	public IActionResult File(){
		
		Console.WriteLine(filepath);
		Console.WriteLine(filename);
		
		return PhysicalFile(filepathendtype, "application/octet-stream", filename);
	}
}