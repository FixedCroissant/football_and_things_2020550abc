namespace FootballWebAPI.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Arena
    {
        public int id { get; set; }
        public int InitialArenaID { get; set; }
        public int UserID { get; set; }        
    
        public string? ArenaName { get; set; }
    
}

