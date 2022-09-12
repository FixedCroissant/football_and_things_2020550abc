using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballWebAPI.Models;
using FootballWebAPI.Services;

//Introduced in dotnet6
//Works when using a HTTP verb within the function.
//using System.Net.Http.Json;

//Serialize & Deserialize
using System.Text.Json;


namespace FootballWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArenasController : ControllerBase
    {
        private readonly ArenaService _arenaService;

        //POST data type.
        public class FavoriteArena 
        { 
            public int id { get; set; }
            public int UserID { get; set;}
            public string? Description { get; set; }
            public string? ArenaName { get; set; }
        
        }

        //Access from the service
        public ArenasController(ArenaService arenaService)
        {
            _arenaService = arenaService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            //Call service.
            //Currently is just limited to the first item in the Arena Type.
            //Now is looking for a parameter that is passed in and will find that item through Linq.
            //Note: This should populate Autzen Stadium.
            //Arena myArenas = _arenaService.All(30);

            //All should return ALL stadiums
            //ArenaService has been changed so that actually happens.
            //Arena myArenas = _arenaService.All();


            //Needs to be a list of Arenas.
            //Example
            //List<string> Food = new List<string>();

            var myArenas = _arenaService.All();

            return Ok(new { message = "Hit point all arenas" ,arenas=myArenas});
        }


        [HttpPost]
      //Get form data.
       public  IActionResult CreateArena([FromBody] JsonElement myJSONData)
            {
                            //My JSON object.
                            Console.WriteLine(myJSONData);

                            //Get specifics
                            FavoriteArena? usersFavoriteArena = JsonSerializer.Deserialize<FavoriteArena>(myJSONData);  

                            Console.WriteLine("Is it possible to get specifics? Lets see");

            //Check for null
            if (usersFavoriteArena != null)
            {
                Console.WriteLine(usersFavoriteArena.id);
                Console.WriteLine(usersFavoriteArena.ArenaName);

                //Create new arena model based on the JSON coming through.
                Arena myArena = new();
                //External Arena ID to point to.
                myArena.InitialArenaID = usersFavoriteArena.id;
                myArena.UserID = usersFavoriteArena.UserID;
                myArena.ArenaName = usersFavoriteArena.ArenaName;
              

                //Call context and save the fucker.
                _arenaService.Create(myArena);

            }
            else {

                throw new Exception("POST is null");
            }

            return Ok(new { message = "New Arena Item Created" });
            }

}
}