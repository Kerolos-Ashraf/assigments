using Demo_Session02_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System.Xml.Linq;

namespace Demo_Session02_MVC.Controllers
{
    public class MoviesController :Controller
    {
        public string Index(int? id , string name)
        {
            return $"Hello from index";
        }


        #region example 01

        //[HttpGet]
        //public ContentResult GetMovie(int? id, string name) 
        //{
        //    //ContentResult result = new ContentResult();
        //    //result.Content = $"Movie :: {id} </br> {name}";
        //    //result.ContentType = "Text/html";
        //    //return result ;

        //    return Content($"Movie :: {id} </br> {name}", "Text/html");

        //}       //get baseurl/movies/getmovies?id=10&name=filmname

        #endregion

        [HttpGet]
        public IActionResult GetMovie(int? id, string name) 
        {
            if (id == 0) return BadRequest();
            else if (id < 10) return NotFound();
            else return Content($"Movie with name : {name} ,, Id : {id}");

        }

        //get baseurl/movies/TestRedirectToAction
        [HttpGet]
        public IActionResult TestRedirectToAction()
        {
            return RedirectToRoute("Default", new {Controller = "Movies", Action = "GetMovie", id = 16,name = "test"} );
            return RedirectToAction("GetMovie");// in the same controller
            return RedirectToAction(nameof(GetMovie),"Movies", new {id=15, name = "test"}); // different controller
        }

        [HttpPost]
        public IActionResult TestModelBinding([FromRoute]int id ,[FromQuery] string name)
        {
            return Content($"Hello : {name} ,, your ID : {id}");
        }

        [HttpPost]
        public IActionResult AddMovie(string title, Movie movie, int id ,int[] arr)
        {
            if (movie == null) return BadRequest();
            else return Content($"Hello : {arr[0]} ,, your ID : {arr[1]}");
        }


    }
}
