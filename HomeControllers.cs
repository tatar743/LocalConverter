using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace HomeControllers;


[Route("/")]
[Controller]
public class Home : Controller{
	
	[HttpGet]
	public IResult HomeGivePage(){
		
		var HomeHTML = System.IO.File.ReadAllText("wwwroot/index.html");
		
		return Results.Content(HomeHTML, "text/html; charset=utf-8");
	}
}