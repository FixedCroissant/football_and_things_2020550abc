namespace FootballWebAPI.Services;
using FootballWebAPI.Models;

public class ArenaService
{

    private readonly DataContext _context;

    public ArenaService(DataContext context)
    {
        _context = context;
    }


    //Show all FavoriteArenas in the System
    public IQueryable? All() {
        //Using Linq
        //Note The ToList method returns the collection result. If you want to list all the students with the same name then use ToList():
        //var allArenas = _context.Arenas.ToList();

        //For using a list.
        //var students = ctx.Students.OrderBy(s => s.StudentName).ToList();

        //Order by condition.
        //Order by Descending Order.
        //var allArenas = _context.Arenas.OrderByDescending(x=>x.ArenaName).ToList();

        //Search based on Arena Name
        //Look for Bobby Dodd Stadium.
        //Once you specify a field using a list doesnt work.
        //var myListAdjusted = (from s in _context.Arenas where s.ArenaName == "Bobby Dodd Stadium" select s).ToList();

        //Linq anonamous type.
        //Must query a QuerableType!
        //Provies me with the ID and the ArenaName
        //var myListAdjusted = _context.Arenas.Select(i => new { i.id, i.ArenaName});
        //If I want I can just pull the AreanaName.
        //This should sort it Ascending.
        var myListAdjusted = _context.Arenas.Select(i => new {i.ArenaName }).OrderBy(x=>x.ArenaName);

        //Adjusted list
        return myListAdjusted;
}


//Show a specific FavoriteArena in the System, based on parameter
//Allow the Arena result to be null.
public Arena? FindMyStadium(int arenaNeeded) {
//Lets try linq! Yay!

//var allArenas = new Arena();
//Find item one
//Find the item provided by the parameter.
var myList = _context.Arenas.Find(arenaNeeded);

return myList;

//Return our arena.
//return myList == null ? Arena : myList; 

}


//Create a new Arena.
//Using type of Arena Model.
public Arena Create(Arena mySubmittedArena)
{

Console.WriteLine("Initial Arena ID is:");
Console.WriteLine(mySubmittedArena.InitialArenaID);
Console.WriteLine(mySubmittedArena.ArenaName);

//Create new arena
Arena myArena = new Arena();
//Arena ID
myArena.InitialArenaID = mySubmittedArena.InitialArenaID;
myArena.UserID = mySubmittedArena.UserID;
myArena.ArenaName = mySubmittedArena.ArenaName;


//Save Arena Model
// save user
_context.Arenas.Add(myArena);
_context.SaveChanges();

//Need to turn an arean data type.
return myArena;

}
}